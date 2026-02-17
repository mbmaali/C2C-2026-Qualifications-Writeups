# Challenge Overview
This challenge provided a live questionnaire (`nc challenges.1pc.tf 32072`) asking for 10 forensic/malware-analysis answers from observed traffic and a malicious PowerShell chain.

The artifact used in this solve was:
- `trusteddevice.info` (downloaded from the ANY.RUN full report)

The objective was to recover the full attack chain and answer Q1-Q10 accurately.

# Initial Analysis
The first pass was done directly on `trusteddevice.info` to identify decryption logic and execution flow.

Exact commands used:
```bash
rg -n "OYBwgNyGIBxTBIKUL|Aes|CreateDecryptor|FromBase64String|CryptoStream|TransformFinalBlock" trusteddevice.info
nl -ba trusteddevice.info | sed -n '1,80p'
```

Key findings from this stage:
- PowerShell XOR-decodes Base64 blobs with key `210`.
- `$OYBwgNyGIBxTBIKUL` is decrypted with `AesManaged` in `CFB` mode and `ISO10126` padding.
- Key/IV variables are:
  - `$WhVeiSKkCagTAXrEy`
  - `$UzVYIFNOEeKskZXDr`

To confirm managed metadata/resource layout in the decrypted .NET payload, this command was used:
```bash
python3 - <<'PY'
import pefile,struct
from pathlib import Path
pe=pefile.PE('/tmp/trusteddevice_dec.bin')
cli=pe.OPTIONAL_HEADER.DATA_DIRECTORY[14]
print('cli rva/size',hex(cli.VirtualAddress),cli.Size)
coff=pe.get_offset_from_rva(cli.VirtualAddress)
b=Path('/tmp/trusteddevice_dec.bin').read_bytes()
cb,maj,min,md_rva,md_size,flags,entry=struct.unpack_from('<IHHII I I',b,coff)
res_rva,res_size=struct.unpack_from('<II',b,coff+24)
print('md',hex(md_rva),md_size,'res',hex(res_rva),res_size,'entry',hex(entry))
PY
```

# Vulnerability Identification
The malware chain abuses the following:
1. Social/terminal execution: victim runs a copied PowerShell command from traffic.
2. Stealth execution: console is hidden via `ShowWindow(..., 0)`.
3. Multi-stage payload protection:
- XOR + AES-protected stage-1 .NET payload.
- Runtime decryption + dynamic C# compilation (`CSharpCodeProvider`).
- Resource-stored encrypted shellcode decoded from image pixel data.
4. Persistence:
- Hidden drop directory in `C:\Windows\Temp\...`.
- Startup shortcut-like persistence via `App.url` in Startup folder.

Why it works:
- The script reconstructs executable stages fully in-memory and only drops a disguised copy/persistence path as needed.
- C# runtime compilation hides static API indicators until decrypted.
- Donut shellcode is concealed inside a resource image and transformed at runtime.

# Exploitation
The solve chain was automated in `solve.py` and follows the same steps executed manually during analysis.

1. Parse and decode PowerShell blobs:
- Base64 decode + XOR (`0xD2`) for key, IV, and encrypted stage.

2. Decrypt stage-1 payload:
- AES-CFB (segment size 8), then remove ISO10126 padding-length tail.
- Compute SHA256 of decrypted stage-1 buffer.

3. Decompile stage-1 .NET executable:
```bash
ilspycmd output/trusteddevice_dec.bin -o output/decomp
```

4. Recover dynamic C# compile/injection details:
- Extract embedded AES key/IV used by stage-1 string decryptor.
- Decrypt constants for:
- Injection function name (`AzeroFloid`)
- Target process (`C:\Windows\SysWOW64\explorer.exe`)
- Managed resource name (`65dbe5312fe14ca7b0ffeeb83ab519b6`)

5. Extract and decode resource payload (Donut shellcode):
- Dump resource bytes with helper (`q8helper/Program.cs`).
- AES-CBC decrypt resource blob.
- Parse PNG and decode bytes per pixel using:
- `decoded_byte = (255 - pixel.R) ^ 0x72`
- SHA256 the resulting shellcode buffer.

6. Recover persistence artifacts:
- Startup entry filename: `App.url`
- Executed hidden file path: `C:\Windows\Temp\Kvlk095\exp.exe`

Recovered answers (Q1-Q10):
1. `trusteddevice.info`
2. `ThsBFKNQuLtnyKgwB`
3. `f51cc3647d327a42d7f8d0a0c2b2a5118e220b79d4bb07ec5254482d23ad6984_83aa671706ae267d8f28b1dee7eb073e`
4. `8581a26954d19fe4e0305db6b3e60a70a2c0aff6b1c226d22d0750d8eb93ef72`
5. `AzeroFloid`
6. `C:\Windows\SysWOW64\explorer.exe`
7. `65dbe5312fe14ca7b0ffeeb83ab519b6`
8. `2ea6d67bfb58b50e3467e07a5e3461f6ade82ef4c960cc63369f8049f5775f62`
9. `App.url`
10. `C:\Windows\Temp\Kvlk095\exp.exe`

# Files Used
- `trusteddevice.info`
- Purpose: Original malicious PowerShell artifact.
- Execution/usage: Parsed directly by `solve.py`.

- `solve.py`
- Purpose: End-to-end solver for Q1-Q10 (decode, decrypt, decompile parsing, resource extraction, shellcode hashing).
- Execution: `python3 solve.py -i trusteddevice.info -o output`

- `q8helper/q8helper.csproj`
- Purpose: .NET build project for resource dump helper.
- Execution: Invoked automatically by `solve.py` via `dotnet run --project q8helper/q8helper.csproj ...`

- `q8helper/Program.cs`
- Purpose: Loads decrypted .NET assembly and dumps a named embedded resource to disk.
- Execution: Built/run through `dotnet run` from `solve.py`.

- `requirements.txt`
- Purpose: Python dependencies used by solver (`pycryptodome`, `pillow`, `pefile`).
- Execution: `python3 -m pip install -r requirements.txt`

- `output/proof_run.txt`
- Purpose: Captured solver output used as reproducibility proof.
- Generation: Produced by piping solver output with `tee`.

# How to Reproduce
Environment requirements:
- Python 3
- .NET SDK (6+)
- `ilspycmd` in `PATH`

Install dependencies and run:
```bash
cd /home/kali/1pc_tf_attack_chain_writeup
python3 -m pip install -r requirements.txt

dotnet tool install --global ilspycmd  # only if not already installed
export PATH="$PATH:$HOME/.dotnet/tools"

python3 solve.py -i trusteddevice.info -o output | tee output/proof_run.txt
```

Use recovered values in challenge service:
```bash
nc challenges.1pc.tf 32072
```

Then submit the Q1-Q10 answers printed by `solve.py`.

# Flag
This challenge returns validation per question (Q1-Q10) rather than a single static flag string.

Submission result is the full correct answer set for Q1-Q10 listed in this writeup.

# Proof of Exploit
Verified local run output (`output/proof_run.txt`):
```text
Q1: trusteddevice.info
Q2: ThsBFKNQuLtnyKgwB
Q3: f51cc3647d327a42d7f8d0a0c2b2a5118e220b79d4bb07ec5254482d23ad6984_83aa671706ae267d8f28b1dee7eb073e
Q4: 8581a26954d19fe4e0305db6b3e60a70a2c0aff6b1c226d22d0750d8eb93ef72
Q5: AzeroFloid
Q6: C:\Windows\SysWOW64\explorer.exe
Q7: 65dbe5312fe14ca7b0ffeeb83ab519b6
Q8: 2ea6d67bfb58b50e3467e07a5e3461f6ade82ef4c960cc63369f8049f5775f62
Q9: App.url
Q10: C:\Windows\Temp\Kvlk095\exp.exe
```

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → Outputs were manually validated by rerunning the solver (`solve.py`) end-to-end on `trusteddevice.info`, checking all extracted constants/hashes against the solved answers, and correcting discrepancies until the reproduced output matched Q1-Q10 exactly.

# Lessons Learned
1. Multi-stage PowerShell malware often mixes weak obfuscation (XOR/Base64) with strong cryptography (AES) to slow static analysis.
2. `CFB8 + ISO10126` is a common pitfall; wrong segment size or padding handling yields incorrect hashes/artifacts.
3. Dynamic CodeDOM compilation can hide injection routines until embedded strings are decrypted.
4. Managed resources can conceal shellcode in non-obvious formats (here: PNG pixel transform).
5. Building a deterministic solver script improves reproducibility and prevents transcription mistakes during timed CTF Q/A challenges.
