# Challenge Overview
Challenge type: Reverse Engineering + Forensics.

Given files:
- `serizawa` (ELF binary)
- `cron.aseng` (raw data)
- `whatisthis.enc` (OpenSSL encrypted file)

Goal: Determine malware behavior, correlate all files, and recover the flag.

# Initial Analysis
Exact commands used:

```bash
ls -la
file serizawa cron.aseng whatisthis.enc
strings -a -n 4 serizawa | rg -i "(cron|systemd|ssh|key|password|encrypt|openssl|/.+|http|curl|wget|flag|aseng|serizawa|tmp|home|proc|sys|bash|sh)" | head -n 200
xxd -g 1 -l 256 cron.aseng
```

Key results:
- `serizawa`: stripped 64-bit ELF.
- `whatisthis.enc`: `openssl enc'd data with salted password`.
- `strings` output showed PyInstaller loader artifacts.

PyInstaller extraction used:

```bash
curl -Ls -o /tmp/pyinstxtractor.py https://raw.githubusercontent.com/extremecoders-re/pyinstxtractor/master/pyinstxtractor.py
python3 /tmp/pyinstxtractor.py serizawa
ls -la serizawa_extracted
```

The extraction produced `serizawa_extracted/serizawa.pyc`.

Bytecode disassembly used:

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

Additional runtime tracing used:

```bash
strace -f -o /tmp/serizawa.strace -s 200 -yy ./serizawa
```

# Vulnerability Identification
Disassembly showed the malware logic:
- Opens `/dev/input/event0` for reading.
- Opens `/opt/cron.aseng` for append-write.
- Reads fixed-size records using `struct` format `QQHHi`.
- Appends each raw keyboard event record to the output file.

Technical detail:
- `QQHHi` means `8 + 8 + 2 + 2 + 4 = 24` bytes per event.
- In code, record size is computed as `evo = struct.calcsize("QQHHi")`.

Why this is exploitable:
- The malware is a keylogger.
- `cron.aseng` is a captured Linux input event stream.
- Recovering keystrokes reveals exact shell commands, including the OpenSSL passphrase used to create `whatisthis.enc`.
- Decrypting and reconstructing the encoded file reveals environment variables containing the flag.

# Exploitation
1. Decode `cron.aseng` as Linux `input_event` records and map key codes to characters.
2. Recover typed commands from the keylog.
3. Extract the OpenSSL password from recovered command text.
4. Decrypt `whatisthis.enc`.
5. Rebuild original bytes from `od` octal dump format.
6. Read reconstructed environment content and extract `FLAG=...`.

Recovered payload command from keylog:

```bash
openssl enc -aes-256-cbc -salt -pass pass:4_g00d_fr13nD_in_n33D -in whatisthis.baboi -out whatisthis.enc
```

Actual decryption command used:

```bash
openssl enc -d -aes-256-cbc -salt -pass pass:4_g00d_fr13nD_in_n33D -in whatisthis.enc -out /tmp/whatisthis.baboi
```

# Files Used
- `serizawa`
Purpose: Malware sample to reverse.
Execution: `./serizawa` and static extraction/disassembly.

- `cron.aseng`
Purpose: Captured keylogger output (raw Linux keyboard events).
Execution: Parsed by `official_submission/solve.py`.

- `whatisthis.enc`
Purpose: OpenSSL-encrypted artifact produced by victim commands.
Execution: Decrypted with OpenSSL from `solve.py` and manual command.

- `serizawa_extracted/serizawa.pyc`
Purpose: Extracted Python bytecode from PyInstaller package to inspect malware logic.
Execution: Disassembled with `xdis`.

- `/tmp/pyinstxtractor.py`
Purpose: PyInstaller extractor used to unpack `serizawa`.
Execution: `python3 /tmp/pyinstxtractor.py serizawa`.

- `official_submission/solve.py`
Purpose: End-to-end solver that decodes `cron.aseng`, extracts passphrase, decrypts `whatisthis.enc`, reconstructs environment data, and prints the flag.
Execution: `python3 official_submission/solve.py`.

# How to Reproduce
Dependencies:
- `python3`
- `openssl`
- `curl`
- `strace` (used during behavior confirmation)
- `xdis` (installed in a venv for `.pyc` disassembly)

Reproduction steps:

```bash
cd /mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/tattle/dist
```

```bash
file serizawa cron.aseng whatisthis.enc
```

```bash
curl -Ls -o /tmp/pyinstxtractor.py https://raw.githubusercontent.com/extremecoders-re/pyinstxtractor/master/pyinstxtractor.py
python3 /tmp/pyinstxtractor.py serizawa
```

```bash
python3 -m venv /tmp/venv && /tmp/venv/bin/pip -q install xdis
```

```bash
/tmp/venv/bin/python - <<'PY'
from xdis import load
ret = load.load_module('serizawa_extracted/serizawa.pyc')
code = ret[3]
print(code.co_names)
print([c for c in code.co_consts if isinstance(c, str)])
PY
```

```bash
python3 official_submission/solve.py
```

Manual decryption check:

```bash
openssl enc -d -aes-256-cbc -salt -pass pass:4_g00d_fr13nD_in_n33D -in whatisthis.enc -out /tmp/whatisthis.baboi
```

# Flag
`C2C{it_is_just_4_very_s1mpl3_l1nuX_k3ylogger_xixixi_haiyaaaaa_ez}`

# Proof of Exploit
Confirmed by rerunning solver:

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

This proves correlation of all three challenge files:
- `serizawa` creates keylogger data.
- `cron.aseng` contains the command sequence and passphrase.
- `whatisthis.enc` decrypts into data that contains the flag.

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification -> Every AI-suggested step was executed in terminal, outputs were checked (`file`, extraction/disassembly, decrypt output, reconstructed environment data), and the final method was rerun end-to-end using `official_submission/solve.py` to confirm the same flag.

# Lessons Learned
- PyInstaller malware can be triaged quickly by extracting and disassembling embedded `.pyc` files.
- Linux keylogger artifacts using `/dev/input/event*` often store raw `input_event` structs, so knowing record layout is critical.
- Captured operator commands can leak cryptographic secrets directly, making downstream encrypted artifacts recoverable.
- Forensic correlation across binary behavior, raw event logs, and encrypted output can fully reconstruct attacker workflow and recover target data.
