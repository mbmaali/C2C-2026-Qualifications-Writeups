# Challenge Overview
The challenge provided two files:
- `bunaken` (Linux ELF executable compiled with Bun)
- `flag.txt.bunakencrypted` (encrypted flag output)

Goal: recover the original flag from the encrypted artifact.

# Initial Analysis
The first checks identified the binary type and runtime behavior:

```bash
ls
file bunaken
./bunaken
```

Observed behavior from `./bunaken`: it tries to open `flag.txt` and fails with `ENOENT`, which indicates the binary is an encryptor that expects plaintext input and produces encrypted output.

Static inspection showed embedded Bun bundle content and the obfuscated JS payload location:

```bash
strings -n 10 -t d bunaken | rg "bunfs/root/bunaken"
strings -n 20 -t d bunaken | rg "function w\\(\\)"
rg -a -b -- "---- Bun! ----" bunaken
```

Important offsets obtained:
- `/$bunfs/root/bunaken` at offset `100819536`
- Obfuscated JS (`function w(){...}`) at offset `100819565`
- Bun trailer marker `---- Bun! ----` appears at `3683446` and `100828751`

Embedded script extraction used the discovered offset and stopped at the first null byte:

```bash
python3 - <<'PY'
from pathlib import Path
bin_path = Path('bunaken')
out_path = Path('final_submission/extracted_bunaken.js')
start = 100819565
with bin_path.open('rb') as f:
    f.seek(start)
    blob = f.read(20000)
end = blob.find(b'\x00')
out_path.write_bytes(blob[:end])
print(f'wrote {out_path} ({end} bytes)')
PY
```

Deobfuscation was confirmed with Node by evaluating the helper functions from the extracted JS and resolving indexed strings:

```bash
node - <<'JS'
const fs = require('fs');
const code = fs.readFileSync('/tmp/bunaken.js','utf8');
const idx = code.indexOf('var h=');
const pre = idx !== -1 ? code.slice(0, idx) : code;
const vm = require('vm');
const ctx = {};
vm.createContext(ctx);
vm.runInContext(pre, ctx);
const { c } = ctx;
const pairs = [
  [400,'I2yl'],[402,'Fw]1'],[371,'kAmA'],[370,'CYgn'],[375,'dHTh'],
  [391,'9Dnx'],[377,'R69F'],[387,'f]pG'],[373,'rG]G'],[374,'CYgn'],
  [404,'(Y*]'],[376,'$lpa']
];
for (const [n,key] of pairs) console.log(n, key, c(n, key));
JS
```

Resolved values from this command included:
- `file`, `flag.txt`, `zstdCompre`, `ss`, `sulawesi`, `unakencryp`, `from`, `base64`, `digest`, `importKey`, `raw`, `AES-CBC`, `buffer`

# Vulnerability Identification
The protection is reversible because all cryptographic material and algorithm choices are embedded in the binary:
- Hardcoded secret material: `"sulawesi"`
- Key derivation: `SHA-256("sulawesi")`, truncated to first 16 bytes
- Cipher: `AES-CBC`
- Data flow: `zstdCompress(plaintext)` then `AES-CBC encrypt`, then prepend IV and Base64 encode

Why this works technically:
- IV is included in ciphertext (`iv || ciphertext`), so it is known.
- The key is deterministically derivable from a hardcoded constant.
- Compression is not keyed; after AES decryption and unpadding, Zstandard decompression restores plaintext.
- No unknown secret remains once the JS logic is recovered.

# Exploitation
The exploit is the exact inverse pipeline.

Manual one-shot recovery used in chat:

```bash
python3 - <<'PY'
import base64, hashlib
from Crypto.Cipher import AES
import zstandard as zstd
from pathlib import Path
path='flag.txt.bunakencrypted'
enc_b64=Path(path).read_text().strip()
enc=base64.b64decode(enc_b64)
iv=enc[:16]
ct=enc[16:]
key=hashlib.sha256(b'sulawesi').digest()[:16]
pt=AES.new(key, AES.MODE_CBC, iv).decrypt(ct)
pad_len=pt[-1]
data=pt[:-pad_len]
dec=zstd.ZstdDecompressor().decompress(data)
print(dec)
PY
```

Submission script execution (saved and rerun for proof):

```bash
python3 final_submission/solve.py -i flag.txt.bunakencrypted | tee final_submission/proof.txt
```

# Files Used
- `bunaken`
Purpose: challenge binary used for static analysis and reversing.
How used: inspected with `file`, `strings`, `rg`, and byte extraction.

- `flag.txt.bunakencrypted`
Purpose: encrypted target data containing the flag.
How used: input to decryption script.

- `final_submission/extracted_bunaken.js`
Purpose: extracted embedded obfuscated JS payload from `bunaken` for review/deobfuscation.
How used: produced via Python offset extraction command; analyzed with Node.

- `final_submission/solve.py`
Purpose: automated flag recovery script (Base64 decode -> AES-CBC decrypt -> PKCS#7 unpad -> Zstd decompress).
How used: executed with `python3 final_submission/solve.py -i flag.txt.bunakencrypted`.

- `final_submission/requirements.txt`
Purpose: Python dependency list.
How used: installed with `python3 -m pip install -r final_submission/requirements.txt`.

- `final_submission/proof.txt`
Purpose: saved proof output from solver execution.
How used: generated via `tee` during final solver run.

# How to Reproduce
1. Install dependencies.
```bash
cd /mnt/c/Users/mbmaa/OneDrive/Desktop/ctf/c2c/bunaken
python3 -m pip install -r final_submission/requirements.txt
```

2. (Optional reverse verification) confirm embedded JS offset and extract it.
```bash
strings -n 20 -t d bunaken | rg "function w\\(\\)"
python3 - <<'PY'
from pathlib import Path
bin_path = Path('bunaken')
out_path = Path('final_submission/extracted_bunaken.js')
start = 100819565
with bin_path.open('rb') as f:
    f.seek(start)
    blob = f.read(20000)
end = blob.find(b'\x00')
out_path.write_bytes(blob[:end])
print(end)
PY
```

3. Run the solver.
```bash
python3 final_submission/solve.py -i flag.txt.bunakencrypted | tee final_submission/proof.txt
```

4. Confirm result.
```bash
cat final_submission/proof.txt
```

Required payload/constant used by exploit logic: `sulawesi`.

# Flag
`C2C{BUN_AwKward_ENcryption_compression_obfuscation}`

# Proof of Exploit
Command used:

```bash
python3 final_submission/solve.py -i flag.txt.bunakencrypted | tee final_submission/proof.txt
```

Observed output stored in `final_submission/proof.txt`:

```text
C2C{BUN_AwKward_ENcryption_compression_obfuscation}
```

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → Outputs were manually validated by re-running the extracted logic, confirming decoded strings (`AES-CBC`, `digest`, `importKey`, `sulawesi`, `flag.txt`), executing decryption locally, and confirming the final flag output in `final_submission/proof.txt`.

# Lessons Learned
- Bun standalone binaries can embed recoverable JS logic and constants; `strings` plus offsets can be sufficient to extract them.
- Hardcoded key material makes cryptography reversible even if code is obfuscated.
- Prefixing IV to ciphertext is standard and safe only when key secrecy is maintained.
- Reproducibility improves when the final exploit path is scripted and proof output is captured.
