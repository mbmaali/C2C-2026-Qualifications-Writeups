# Challenge Overview
This challenge combines reverse engineering and forensics.

Provided artifacts:
- `serizawa` (suspicious ELF binary)
- `cron.aseng` (unknown data)
- `whatisthis.enc` (OpenSSL-encrypted blob)

Objective: determine malware behavior, correlate all artifacts, and recover the flag.

# Initial Analysis
Exact commands used:

```bash
ls -la
file serizawa cron.aseng whatisthis.enc
strings -a -n 4 serizawa | rg -i "(cron|systemd|ssh|key|password|encrypt|openssl|/.+|http|curl|wget|flag|aseng|serizawa|tmp|home|proc|sys|bash|sh)" | head -n 200
xxd -g 1 -l 256 cron.aseng
```

Observed:
- `serizawa` is a stripped 64-bit Linux ELF.
- `whatisthis.enc` is OpenSSL encrypted data with salt.
- String evidence indicated PyInstaller packaging (`_MEI`, embedded Python runtime artifacts).

PyInstaller extraction and bytecode inspection (exact commands used):

```bash
curl -Ls -o /tmp/pyinstxtractor.py https://raw.githubusercontent.com/extremecoders-re/pyinstxtractor/master/pyinstxtractor.py
python3 /tmp/pyinstxtractor.py serizawa
ls -la serizawa_extracted
```

```bash
python3 -m venv /tmp/venv && /tmp/venv/bin/pip -q install xdis
/tmp/venv/bin/python - <<'PY'
from xdis import load, disasm
version, timestamp, magic_int, code, is_pypy, source_size, sip_hash = load.load_module('serizawa_extracted/serizawa.pyc')
disasm.disco(version, code, timestamp, is_pypy=is_pypy, magic_int=magic_int, source_size=source_size, sip_hash=sip_hash)
for c in code.co_consts:
    if hasattr(c, 'co_name'):
        disasm.disco(version, c, timestamp, is_pypy=is_pypy, magic_int=magic_int, source_size=source_size, sip_hash=sip_hash)
PY
```

Runtime behavior confirmation:

```bash
strace -f -o /tmp/serizawa.strace -s 200 -yy ./serizawa
```

# Vulnerability Identification
From disassembled Python bytecode in `serizawa_extracted/serizawa.pyc`, malware logic is:
- Open keyboard device `/dev/input/event0` in binary read mode.
- Open `/opt/cron.aseng` in append-binary mode.
- Repeatedly read fixed-size Linux input event records and append them.

Critical offset/size calculation:
- Struct format used by malware: `QQHHi`
- Size: `8 + 8 + 2 + 2 + 4 = 24` bytes (`struct.calcsize("QQHHi")`)
- This fixed 24-byte record size is required to parse `cron.aseng` correctly.

Why exploitation works:
- `cron.aseng` is not random data; it is keylogger output.
- Decoding raw input events reconstructs typed shell commands.
- Reconstructed commands leak the OpenSSL passphrase used to create `whatisthis.enc`.
- Decrypting and reconstructing the dumped file reveals environment variables, including the flag.

# Exploitation
Automated exploitation was done with `solve.py` (included in submission folder).

`solve.py` performs:
- Parse `cron.aseng` as 24-byte `QQHHi` records.
- Translate Linux key codes to characters (including shift/caps/backspace behavior).
- Rebuild command transcript.
- Extract password from this recovered payload command:

```bash
openssl enc -aes-256-cbc -salt -pass pass:4_g00d_fr13nD_in_n33D -in whatisthis.baboi -out whatisthis.enc
```

- Decrypt `whatisthis.enc`.
- Rebuild original file bytes from octal dump words (little-endian 16-bit packing).
- Extract `FLAG=...` from recovered environment content.

Exact decryption command used:

```bash
openssl enc -d -aes-256-cbc -salt -pass pass:4_g00d_fr13nD_in_n33D -in whatisthis.enc -out /tmp/whatisthis.baboi
```

# Files Used
- `serizawa`
Purpose: malware binary analyzed with `file`, `strings`, `strace`, and PyInstaller extraction flow.
Execution: `./serizawa` (for runtime trace), static extraction input.

- `cron.aseng`
Purpose: captured keylogger event stream.
Execution: parsed by `solve.py` using struct layout `QQHHi`.

- `whatisthis.enc`
Purpose: encrypted forensic artifact.
Execution: decrypted by OpenSSL (manually and inside `solve.py`).

- `serizawa_extracted/serizawa.pyc`
Purpose: extracted bytecode used to identify malware behavior.
Execution: loaded/disassembled with `xdis`.

- `pyinstxtractor.py`
Purpose: extract PyInstaller archive from `serizawa`.
Execution: `python3 pyinstxtractor.py serizawa` (or `/tmp/pyinstxtractor.py` as used during solving).

- `solve.py`
Purpose: end-to-end reproducible solver for this challenge.
Execution: `python3 solve.py` from the submission folder.

- `FINAL_WRITEUP.md`
Purpose: official submission documentation.
Execution: not executed; submission document.

# How to Reproduce
Required dependencies:
- `python3`
- `openssl`
- `curl`
- `strace`
- `xdis` (installed in virtualenv for bytecode disassembly)

Reproduce from this folder:

```bash
cd FINAL_OFFICIAL_SUBMISSION
python3 solve.py
```

Expected outcome: solver prints recovered commands, recovered passphrase, and final `FLAG=...`.

Manual validation commands used:

```bash
cd /mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/tattle/dist
openssl enc -d -aes-256-cbc -salt -pass pass:4_g00d_fr13nD_in_n33D -in whatisthis.enc -out /tmp/whatisthis.baboi
head -n 40 /tmp/whatisthis.baboi
```

Reverse-engineering validation commands used:

```bash
curl -Ls -o /tmp/pyinstxtractor.py https://raw.githubusercontent.com/extremecoders-re/pyinstxtractor/master/pyinstxtractor.py
python3 /tmp/pyinstxtractor.py serizawa
python3 -m venv /tmp/venv && /tmp/venv/bin/pip -q install xdis
/tmp/venv/bin/python - <<'PY'
from xdis import load
ret = load.load_module('serizawa_extracted/serizawa.pyc')
code = ret[3]
print(code.co_names)
print([c for c in code.co_consts if isinstance(c, str)])
PY
```

# Flag
`C2C{it_is_just_4_very_s1mpl3_l1nuX_k3ylogger_xixixi_haiyaaaaa_ez}`

# Proof of Exploit
Exact solver output from rerun:

```text
Decoded commands from keylogger:
ls
whoami
echo "Yey you finally decrypt me :)"
echo "Just a little more steps ok?"
env > whatisthis
od whatisthis > whatisthis.baboi
openssl enc -aes-256-cbc -salt -pass pass:4_g00d_fr13nD_in_n33D -in whatisthis.baboi -out whatisthis.enc
echo "Ok go for it! The flag is in env btw"
c

Recovered password: 4_g00d_fr13nD_in_n33D
Recovered environment file: whatisthis.recovered
FLAG=C2C{it_is_just_4_very_s1mpl3_l1nuX_k3ylogger_xixixi_haiyaaaaa_ez}
```

Correlation proof:
- `serizawa` logs keyboard events.
- `cron.aseng` stores those events.
- Decoded commands provide password.
- Password decrypts `whatisthis.enc`.
- Reconstructed environment dump contains the flag.

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → Outputs were manually validated by executing the exact commands, rerunning the solver end-to-end, confirming recovered password and decrypted content, and matching final flag output.

# Lessons Learned
- PyInstaller-packed malware can be rapidly triaged by extracting and disassembling embedded `.pyc` files.
- Linux keyboard keylogging commonly stores raw `input_event` records; correct struct size and keymap handling are essential.
- Captured operator commands can expose encryption secrets, enabling full forensic recovery of downstream artifacts.
- Combining static reversing with artifact reconstruction gives strong, reproducible exploitation proof.
