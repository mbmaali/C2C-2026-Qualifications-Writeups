# Challenge Overview
This challenge is an Android Unity IL2CPP reversing challenge (`ctf.apk`) with required flag format `C2C{...}`.  
The solved path in this chat was pure static analysis + asset parsing (no runtime instrumentation), then RC4 decryption using in-game token data.

# Initial Analysis
Exact reconnaissance commands used:

```bash
pwd && ls -la
rg --files
sed -n '746380,747360p' il2cpp_dump/dump.cs
sed -n '747360,748260p' il2cpp_dump/dump.cs
sed -n '1105960,1106175p' il2cpp_dump/script.json
```

Key findings from those files:

1. Unity gameplay classes were present in `il2cpp_dump/dump.cs`, including:
`Platformer.Mechanics.TokenInstance`, `Platformer.Mechanics.FlagInstance`, `Platformer.Gameplay.PlayerTokenCollision`, `Platformer.Gameplay.PlayerFlagCollision`.
2. Method RVAs were recovered from `il2cpp_dump/script.json`:
- `Platformer.Mechanics.TokenInstance$$OnPlayerEnter` at `0x1E207A8`
- `Platformer.Mechanics.FlagInstance$$OnPlayerEnter` at `0x1E1EC4C`
- `Platformer.Gameplay.PlayerTokenCollision$$Execute` at `0x1E21B04`
- `Platformer.Gameplay.PlayerFlagCollision$$Execute` at `0x1E2150C`

# Vulnerability Identification
Exact reversing commands used:

```bash
llvm-objdump-18 -d --start-address=0x1e20670 --stop-address=0x1e20940 extracted/lib/arm64-v8a/libil2cpp.so | sed -n '1,320p'
llvm-objdump-18 -d --start-address=0x1e1eb18 --stop-address=0x1e1ee90 extracted/lib/arm64-v8a/libil2cpp.so | sed -n '1,380p'
readelf -S extracted/lib/arm64-v8a/libil2cpp.so | sed -n '1,120p'
readelf -r extracted/lib/arm64-v8a/libil2cpp.so | rg '000003f05920|000003f05980|000003f05af8|000003f05b18|000003f05b30|000003f05b70|000003f05b78|000003f05b80|000003f05b88|000003f05c40|000003f05c78|000003f05cd0|000003f05ce0'
```

Address-to-file offset calculation used during pointer-table inspection:

- From section headers: `.got` VA = `0x3f058e0`, file offset = `0x3efd8e0`
- Formula used:  
`file_offset = target_va - 0x3f058e0 + 0x3efd8e0`

This was used to inspect GOT-backed metadata pointers for strings/typeinfo.

Important recovered metadata mappings (from `script.json` lookup):

- `0x3fe0ea8` -> `ScriptString`  
  `m37Dm7dtQAEAClys4xu/S5CFIFsQnBwppswkOCORJq5byXYrSNUNF8gFh5ldu2Fv9jhEH2NRnZ1nLfDrsQ==`
- `0x3fa54d8` -> `Platformer.Mechanics.FlagController_TypeInfo`

Technical root cause:

1. `TokenInstance::OnPlayerEnter` writes `keyValue` into global key buffer at `keyIndex` (`strb` store after loading fields at object offsets `0x40` and `0x44`).
2. `FlagInstance::OnPlayerEnter` path performs:
- Base64 decode (`System.Convert::FromBase64String`)
- RC4 decrypt (`RC4::Crypt`)
- UTF-8 conversion (`System.Text.Encoding::get_UTF8` + `GetString`)
- Output via `UnityEngine.Debug::Log`
3. Therefore, all key material + ciphertext is client-side and recoverable offline.

# Exploitation
Payload used (recovered encrypted string):

```text
m37Dm7dtQAEAClys4xu/S5CFIFsQnBwppswkOCORJq5byXYrSNUNF8gFh5ldu2Fv9jhEH2NRnZ1nLfDrsQ==
```

Exploit logic implemented in `submission_final_official/solve.py`:

1. Load `extracted/assets/bin/Data/data.unity3d` with `UnityPy`.
2. Resolve `MonoBehaviour` objects whose script is `Platformer.Mechanics.TokenInstance`.
3. Parse each raw object and read final 8 bytes as `<keyIndex:int32, keyValue:int32>`.
4. Reconstruct 100-byte RC4 key (`key[keyIndex] = keyValue & 0xff`).
5. Base64-decode payload and RC4 decrypt.
6. Print plaintext flag.

Why this works:

- The game itself reconstructs the same key by collecting tokens.
- The encrypted flag string is hardcoded and static.
- RC4 is symmetric; reproducing identical key schedule reproduces plaintext exactly.

# Files Used
1. `ctf.apk`  
Purpose: challenge package.  
Execution: static source artifact (not directly executed during final solve path).

2. `il2cpp_dump/dump.cs`  
Purpose: class/method inventory for gameplay logic.  
Execution: inspected with `sed`/`rg`.

3. `il2cpp_dump/script.json`  
Purpose: exact native method addresses and metadata/string mapping.  
Execution: inspected with `sed`/`rg` and Python JSON lookups.

4. `extracted/lib/arm64-v8a/libil2cpp.so`  
Purpose: native disassembly of IL2CPP methods.  
Execution: analyzed with `llvm-objdump-18`, `readelf`.

5. `extracted/assets/bin/Data/data.unity3d`  
Purpose: serialized `TokenInstance` objects containing key material.  
Execution: parsed by `UnityPy` in `solve.py`.

6. `submission_final_official/solve.py`  
Purpose: automated key extraction + RC4 decryption to recover flag.  
Execution: `.venv/bin/python submission_final_official/solve.py --data extracted/assets/bin/Data/data.unity3d`

7. `submission_final_official/requirements.txt`  
Purpose: Python dependency declaration.  
Execution: `.venv/bin/python -m pip install -r submission_final_official/requirements.txt`

8. `submission_final_official/proof.txt`  
Purpose: saved output proving successful exploit run.  
Execution: generated via `tee` while running `solve.py`.

# How to Reproduce
Dependencies:

- Python 3
- `UnityPy` Python package
- Existing challenge files used in this chat:
  - `extracted/assets/bin/Data/data.unity3d`
  - `il2cpp_dump/script.json`
  - `extracted/lib/arm64-v8a/libil2cpp.so`

Commands:

```bash
python3 -m venv .venv
.venv/bin/python -m pip install -r submission_final_official/requirements.txt
.venv/bin/python submission_final_official/solve.py --data extracted/assets/bin/Data/data.unity3d
```

Expected output:

```text
C2C{congratulation-on-solving-this-challenge-im-proud-of-you}
```

Verification command used in this chat:

```bash
.venv/bin/python submission_final_official/solve.py --data extracted/assets/bin/Data/data.unity3d | tee submission_final_official/proof.txt
```

# Flag
`C2C{congratulation-on-solving-this-challenge-im-proud-of-you}`

# Proof of Exploit
Proof file: `submission_final_official/proof.txt`  
Recorded output contains the final decrypted flag from `solve.py`.

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → Outputs were manually validated by rerunning commands, verifying addresses against `script.json`, confirming disassembly call targets, and re-executing the solver to reproduce the same flag.

# Lessons Learned
1. Client-side secrets are recoverable: storing ciphertext and key material inside game assets makes offline recovery straightforward.
2. Obfuscation-by-gameplay is not security: token collection only gates UI flow, not data confidentiality.
3. IL2CPP metadata + native disassembly is enough: combining `script.json`, `llvm-objdump`, and asset parsing fully reconstructs logic without runtime hooks.
4. Reproducibility matters: packaging a deterministic solver script avoids manual mistakes and makes verification immediate.
