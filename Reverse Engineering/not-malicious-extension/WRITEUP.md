# Challenge Overview
`not-malicious-extension` is a reverse-engineering challenge where a Python-based checker is protected by runtime code decryption and a native extension (`c2cext`).

Goal: recover the input that makes the checker print `Correct!`.

Final flag format: `C2C{...}`.

# Initial Analysis
1. Enumerated challenge files.

```bash
pwd && ls -la
rg --files
```

2. Identified important artifacts:
- `chall` (entry ELF)
- `extract2/chall_pkg.pyc` (protected Python logic)
- `extract2/c2cext.cpython-311-x86_64-linux-gnu.so` (native ops)
- `extract2/libpython3.11.so.1.0` (embedded runtime)
- `extract2/base_library.zip`, `extract2/python3.11/` (stdlib)

3. Parsed disassembly artifacts (`analysis_artifacts/dis311/*.txt`) and recovered high-level pipeline from `main`:
- `inp.encode()`
- `x = x111(inp, CONST)` (XOR with repeating constant, then bytes->int)
- `x = f1(x)`
- pad with `b'X'` until multiple of 12
- `x = x.hex().encode()`
- split into 12-byte chunks (chunk = candidate key)
- compute `f3(pt, chunk)` for each chunk
- compare against hardcoded ciphertext tuple `check_ct`

4. Used GDB automation (artifact included as `analysis_artifacts/dump.gdb`) to dump large Python byte buffers during runtime tracing:

```bash
printf 'A' > /tmp/inp.txt
gdb -q ./challenge_files/chall -x ./analysis_artifacts/dump.gdb
```

5. Built and used a local launcher linked against bundled Python 3.11 runtime (system only had Python 3.13):

```bash
gcc -O2 -o /tmp/py311_eval /tmp/py311_eval.c \
  -L/mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/not-malicious-extension/extract2 \
  -lpython3.11 \
  -Wl,-rpath,/mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/not-malicious-extension/extract2
```

and executed with:

```bash
PYTHONHOME=/mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/not-malicious-extension/extract2 \
PYTHONPATH=/tmp/py311mods:/mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/not-malicious-extension/extract2/base_library.zip:/mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/not-malicious-extension/extract2/python3.11:/mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/not-malicious-extension/extract2 \
/tmp/py311_eval "exec(open('/tmp/solve_ctf2.py').read())"
```

# Vulnerability Identification
This is not a memory corruption bug; the break is cryptographic/structural weakness.

1. **`f2` byte output depends on only 4 key bytes** (out of 12).
- From `analysis_artifacts/dis311/f2.txt`, key indexing bytecode:
  - `k0 = key[i]` (offsets around `0174..0188`)
  - `k1 = key[8 + (i & 3)]` (`0190..0216`)
  - `k2 = key[(i+1) & 7]` (`0218..0244`)
  - `k3 = key[8 + ((i+1) & 3)]` (`0246..0278`)

2. **Deterministic known-plaintext encryption in `f3`.**
- `pt` is fixed and recoverable from checker constants.
- `f3` processes 20 blocks (`160` bytes after pad to block size 8), giving enough equations per chunk.

3. **RSA layer in `f1` is invertible because factors are recoverable.**
- `x00OOO...()` and `x000O...()` return hidden values.
- `xOOO0O...()` maps them to `p` and `q`.
- Then compute `d = e^{-1} mod (p-1)(q-1)` with `e=65537` and invert.

Why this works:
- Per-byte separability reduces per-index search to `16^4 = 65536` candidates.
- Multi-block signatures eliminate collisions.
- Cross-index variable sharing (`A0..A7`, `B0..B3`) is solved by small backtracking.
- After chunk keys are recovered, RSA inversion and final XOR inversion directly yield original input.

# Exploitation
1. **Extract fixed `pt` and `check_ct` from runtime (`chall_pkg.main.__code__.co_consts`)** inside `scripts/solve_ctf2.py`.
2. **Precompute per-byte map** for each output index `i in [0..7]`:
- iterate all `(a,b,c,d)` over `0123456789abcdef`
- construct key bytes at dependency positions only
- evaluate `f2(block0,key)[i], f2(block1,key)[i], f2(block2,key)[i]`
- store signature -> candidate tuples

3. **Recover each 12-byte chunk key** (44 chunks total):
- query candidate tuples from `check_ct` signature
- verify collisions against remaining blocks
- solve consistency constraints with backtracking
- validate full chunk by checking `f3(pt, key) == ct_chunk`

Payloads used:
- Runtime input payload for tracing: `A` (written to `/tmp/inp.txt` for GDB script execution).
- Keyspace payload for recovery: ASCII hex alphabet `0123456789abcdef` (inside `scripts/solve_ctf2.py`).
- No separate external exploit payload file was required; challenge constants are read directly from `chall_pkg.main.__code__.co_consts`.

4. **Rebuild padded hex stream** from recovered 44 chunk keys.
5. **Invert `f1` (RSA)**:
- fetch hidden values from `c2cext`
- derive `p`, `q`, `n`, `phi`, `d`
- decrypt integer with `pow(y, d, n)`

6. **Invert `x111`**:
- XOR decrypted bytes with repeating constant `xIII11...`
- test valid `X`-padding removals; correct one was `pad=8`

7. **Recovered flag** appears as valid ASCII with required format.

# Files Used
- `challenge_files/chall`
  - Original challenge ELF.
  - Used as bundled challenge artifact.

- `challenge_files/extract2/chall_pkg.pyc`
  - Protected checker logic.
  - Imported by `scripts/solve_ctf2.py`.

- `challenge_files/extract2/c2cext.cpython-311-x86_64-linux-gnu.so`
  - Native arithmetic/crypto helper methods.
  - Imported by `scripts/solve_ctf2.py`.

- `challenge_files/extract2/libpython3.11.so.1.0`
  - Embedded Python runtime required for compatibility.
  - Linked by `scripts/py311_eval.c` via GCC.

- `challenge_files/extract2/base_library.zip`
  - Stdlib archive for embedded runtime.
  - Added in `PYTHONPATH`.

- `challenge_files/extract2/python3.11/`
  - Dynamic stdlib modules for embedded runtime.
  - Added in `PYTHONPATH`.

- `scripts/py311_eval.c`
  - Minimal launcher executing Python code through bundled `libpython3.11`.
  - Compiled and run by `scripts/run_solve.sh`.

- `scripts/py311mods/ast.py`
  - Minimal `ast.literal_eval` shim needed by challenge import path.
  - Loaded through `PYTHONPATH`.

- `scripts/solve_ctf2.py`
  - Main solving script (precompute + key recovery + RSA inversion + XOR inversion).
  - Executed through `scripts/py311_eval`.

- `scripts/run_solve.sh`
  - Repro wrapper: compiles launcher and runs solver with correct env vars.
  - Executed directly in reproduction steps.

- `analysis_artifacts/dis311/f2.txt`
  - Bytecode disassembly used for key-index dependency offsets.
  - Read during analysis (`sed -n`).

- `analysis_artifacts/dis311/main.txt`
  - Bytecode disassembly used to confirm validation pipeline and constants.
  - Read during analysis.

- `analysis_artifacts/dump.gdb`
  - GDB automation file present from this session’s reverse workflow.
  - Used with `gdb -q ./chall -x analysis_artifacts/dump.gdb` style invocation when collecting Python bytes.

- `proof/solve_output.log`
  - Full output of successful rerun from bundled scripts.

# How to Reproduce
Dependencies:
- `bash`
- `gcc`
- Linux userspace compatible with included `libpython3.11.so.1.0`
- No external pip dependencies required

From repo root:

```bash
cd official_submission_not-malicious-extension
time ./scripts/run_solve.sh | tee ./proof/solve_output.log
```

The exact command used in this session:

```bash
cd official_submission_not-malicious-extension && time ./scripts/run_solve.sh | tee ./proof/solve_output.log
```

Minimal run command:

```bash
cd official_submission_not-malicious-extension
./scripts/run_solve.sh | tee ./proof/solve_output.log
```

Verification commands:

```bash
grep '^FLAG ' ./proof/solve_output.log
tail -n 20 ./proof/solve_output.log
```

Offset verification command (used for dependency extraction):

```bash
sed -n '1,220p' ./analysis_artifacts/dis311/f2.txt
```

Expected runtime in this environment: about 3 minutes.

# Flag
`C2C{D0n'7_r0ll_y0Ur_0wN_pr0t3c7t10n_d5714190225e53466c7f804798419716}`

# Proof of Exploit
From `proof/solve_output.log`:

```text
chunk 44 key 585858585858
hex stream len 528
x_padded len 264
pad 8 len 69 repr b"C2C{D0n'7_r0ll_y0Ur_0wN_pr0t3c7t"
FLAG C2C{D0n'7_r0ll_y0Ur_0wN_pr0t3c7t10n_d5714190225e53466c7f804798419716}
done in 176.02 s
```

This demonstrates full end-to-end key recovery and original input reconstruction.

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → All AI-produced logic was validated by running the actual solver against challenge binaries in this environment; incorrect intermediate assumptions were corrected by comparing against real `chall_pkg`/`c2cext` execution and final proof log output.

# Lessons Learned
- Custom crypto pipelines fail when key influence is locally separable and deterministic known-plaintext is available.
- Bytecode-level dependency extraction can collapse brute force from infeasible global search to tractable per-component search.
- Embedding runtime compatibility (here Python 3.11 via bundled `libpython`) is often the key to reliable RE automation.
- Using raw RSA-style transforms without secure padding and with recoverable factors makes inversion straightforward.
