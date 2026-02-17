# Challenge Overview
`big guy` is a crypto oracle challenge using AES-CTR. On each reset it prints:
- `big_guy` (16-byte IV list)
- `pants` (`big_guy` with high bits cleared)
- `flag1_ct` encrypted with counter `h(big_guy)`
- `flag2_ct` encrypted with counter `h(pants)`

where `h(x) = x XOR MAGIC_WORD` (unknown per reset).

Target service instances solved in this chat:
- `challenges.1pc.tf:23943`
- `challenges.1pc.tf:42669`

# Initial Analysis
Code was inspected directly with:
```bash
nl -ba chall.py
```

Key observations from `chall.py`:
- CTR counter is `int.from_bytes(iv, 'big')` (`chall.py:25`).
- `ct_big` is printed **before** pants plagiarism checks (`chall.py:61-67`).
- Plagiarism reject condition is only `>13` equal bytes (`chall.py:31`), so IVs differing in exactly 3 bytes still pass.
- Reset pre-populates used IV sets with `h(big_guy)` and `h(pants)` (`chall.py:90-91`).

# Vulnerability Identification
1. **Oracle leak ordering bug**
   - In `handle_request`, `ct_big` is printed before the second (pants) reject branch.
   - Even if the request later returns `nope`, we still get `ct_big`.

2. **Keystream reuse exposure for `FLAG2`**
   - `flag2_ct = AES-CTR(KEY, h(pants), FLAG2)`.
   - If we send encryption with IV=`pants`, `ct_big` is produced with the same CTR stream as `flag2_ct`.

3. **Weak near-duplicate filter**
   - Rejection is `count_equal_bytes > 13`, not `>= 13`.
   - Any IV that differs in exactly 3 bytes from blocked IV can bypass plagiarism checks.

# Exploitation
## Step 1: Recover `FLAG2`
From a reset output, parse `pants` and `flag2_ct`, then send:

```json
{"options":"encrypt","iv": <pants_as_list>, "plaintext":"AAAA..."}
```
with plaintext length exactly `len(flag2_ct)`.

Reason:
- `ct_big = KS(h(pants)) XOR 'A'*n`
- `flag2_ct = KS(h(pants)) XOR FLAG2`
- So `FLAG2 = flag2_ct XOR (ct_big XOR 'A'*n)`.

If plagiarism fails for that round (too similar to preloaded big IV), call reset and retry.

## Step 2: Recover `FLAG1`
Direct `iv = big_guy` is blocked, so use a nearby IV that differs in exactly 3 bytes:
- Flip LSB at indices `13, 14, 15`: `iv[i] ^= 1`.

Payload sent:
```json
{"options":"encrypt","iv": <modified_big_iv>, "plaintext":"AAAA..."}
```
with a large known-plaintext size.

### Offset calculation
CTR increment is block-wise in big-endian integer IV space.
Flipping byte `i` by `1` changes initial counter by:
- `2^(8*(15-i))` blocks.

For bytes `13,14,15` the magnitudes are:
- `2^(8*(15-13)) = 2^16 = 65536`
- `2^(8*(15-14)) = 2^8 = 256`
- `2^(8*(15-15)) = 2^0 = 1`

So:
- `delta = s13*65536 + s14*256 + s15*1`, each `s` in `{+1,-1}`.
- Signs are unknown because `h(iv)=iv XOR MAGIC_WORD` changes whether toggling the input LSB increases or decreases the post-XOR integer.
- Brute-force all 8 sign combinations.

Need enough ciphertext to cover worst negative shift:
- `max_j = 65536 + 256 + 1 = 65793` blocks.
- `blocks_needed = ceil(len(flag1_ct)/16)`.
- `nbytes = (max_j + blocks_needed) * 16`.

For each negative `delta`:
- `j = -delta`
- aligned segment: `ct_big[j*16 : j*16 + len(flag1_ct)]`
- derive keystream by XOR with `'A'`
- decrypt candidate `FLAG1` by XOR with `flag1_ct`.

Pick candidate matching printable bytes and `C2C{` prefix.

## Why this works technically
AES-CTR is a stream cipher mode. If two encryptions use the same key and same counter block sequence, they share keystream. The service leaks chosen-plaintext encryptions (`ct_big`) under controllable counters, allowing direct keystream recovery and then plaintext recovery from printed target ciphertexts.

# Files Used
- `chall.py`
  - Original challenge source used for static analysis.
  - Inspected with `nl -ba chall.py`.

- `solve.py`
  - Pwntools-based exploit script implementing both stages:
    - `FLAG2` keystream recovery via `iv=pants`.
    - `FLAG1` offset-alignment attack via 3-byte LSB flips and 8-sign brute-force.
  - Executed with:
    - `python3 solve.py --host challenges.1pc.tf --port 42669 --timeout 300`

- `requirements.txt`
  - Dependency list used for reproduction.

- `proof.txt`
  - Captured output from the final exploit run against the new instance.
  - Generated via:
    - `python3 solve.py --host challenges.1pc.tf --port 42669 --timeout 300 | tee submission_big_guy_pants_ok/proof.txt`

- `writeup.md`
  - Final official writeup (this file).

# How to Reproduce
## 1) Install dependencies
```bash
python3 -m pip install --user -r requirements.txt
```

## 2) Run exploit on the provided instance
```bash
python3 solve.py --host challenges.1pc.tf --port 42669 --timeout 300
```

## 3) Optional: capture proof output
```bash
python3 solve.py --host challenges.1pc.tf --port 42669 --timeout 300 | tee proof.txt
```

# Flag
`C2C{c57b9135-8304-4e28-9617-63c07e20e1f8a759c139f6d7}`

# Proof of Exploit
Exact command used in this chat:
```bash
python3 solve.py --host challenges.1pc.tf --port 42669 --timeout 300
```

Observed output:
```text
C2C{c57b9135-8304-4e28-9617-63c07e20e1f8a759c139f6d7}
```

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → Outputs were validated by running the exploit script against live instances, correcting parser/transport/timeouts during testing, and confirming the final flag from direct service output.

# Lessons Learned
- CTR misuse plus oracle leakage is enough for full plaintext recovery without recovering key material.
- Reject checks must happen before any sensitive output.
- Near-duplicate filters based on byte-equality counts are fragile and can be bypassed with minimal structured changes.
- When a hidden transform (XOR mask) affects IV arithmetic, brute-forcing sign/direction on a small offset basis is practical and reliable.
