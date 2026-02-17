#!/usr/bin/env python3
import argparse
import base64
import hashlib
import io
import json
import re
import subprocess
import sys
from pathlib import Path

from Crypto.Cipher import AES
from PIL import Image


XOR_KEY = 210


def decode_xor_b64(value: str) -> bytes:
    raw = bytearray(base64.b64decode(value))
    for i in range(len(raw)):
        raw[i] ^= XOR_KEY
    return bytes(raw)


def pkcs7_unpad(data: bytes) -> bytes:
    if not data:
        raise ValueError("empty data")
    pad = data[-1]
    if pad < 1 or pad > 16:
        raise ValueError("invalid padding")
    if data[-pad:] != bytes([pad]) * pad:
        raise ValueError("invalid padding bytes")
    return data[:-pad]


def aes_cbc_decrypt(enc: bytes, key: bytes, iv: bytes) -> bytes:
    cipher = AES.new(key, AES.MODE_CBC, iv)
    return pkcs7_unpad(cipher.decrypt(enc))


def aes_cbc_decrypt_b64_to_text(enc_b64: str, key_text: str, iv_text: str) -> str:
    dec = aes_cbc_decrypt(base64.b64decode(enc_b64), key_text.encode(), iv_text.encode())
    return dec.decode("utf-8")


def extract_ps_b64(text: str, variable: str) -> str:
    m = re.search(rf"\${re.escape(variable)}\s*=\s*pGiRkCEMbGcyjLwJg\s+\"([^\"]+)\"", text)
    if not m:
        raise RuntimeError(f"Could not find variable ${variable}")
    return m.group(1)


def run_cmd(cmd, cwd=None):
    p = subprocess.run(cmd, cwd=cwd, check=True, text=True, capture_output=True)
    return p.stdout


def main() -> int:
    ap = argparse.ArgumentParser(description="Solve 1pc.tf attack-chain challenge from trusteddevice.info")
    ap.add_argument("-i", "--input", default="trusteddevice.info", help="Path to trusteddevice.info")
    ap.add_argument("-o", "--outdir", default="output", help="Output directory")
    args = ap.parse_args()

    input_path = Path(args.input).resolve()
    outdir = Path(args.outdir).resolve()
    outdir.mkdir(parents=True, exist_ok=True)

    text = input_path.read_text()

    answers = {}

    # Q1
    answers["Q1"] = input_path.name

    # Q2
    m_q2 = re.search(r"function\s+(\w+)\s*\{[\s\S]{0,5000}ShowWindow\(\$wrNdJueDvZgiogzij,\s*0\)", text)
    if not m_q2:
        raise RuntimeError("Failed to locate Q2 function")
    answers["Q2"] = m_q2.group(1)

    # Q3
    key_bytes = decode_xor_b64(extract_ps_b64(text, "WhVeiSKkCagTAXrEy"))
    iv_bytes = decode_xor_b64(extract_ps_b64(text, "UzVYIFNOEeKskZXDr"))
    answers["Q3"] = f"{key_bytes.hex()}_{iv_bytes.hex()}"

    # Stage1 decrypt (for Q4+)
    enc_stage1 = decode_xor_b64(extract_ps_b64(text, "OYBwgNyGIBxTBIKUL"))
    stage1_raw = AES.new(key_bytes, AES.MODE_CFB, iv=iv_bytes, segment_size=8).decrypt(enc_stage1)
    # ISO10126: unpad by final length byte
    stage1 = stage1_raw[:-stage1_raw[-1]]
    stage1_path = outdir / "trusteddevice_dec.bin"
    stage1_path.write_bytes(stage1)

    # Q4
    answers["Q4"] = hashlib.sha256(stage1).hexdigest()

    # Decompile stage1
    decomp_dir = outdir / "decomp"
    decomp_dir.mkdir(parents=True, exist_ok=True)
    run_cmd(["ilspycmd", str(stage1_path), "-o", str(decomp_dir)])
    decompiled_files = list(decomp_dir.glob("*.decompiled.cs"))
    if not decompiled_files:
        raise RuntimeError("Decompiled C# file not found")
    decomp_text = decompiled_files[0].read_text()

    # AES key/iv used inside stage1 string decryptor
    embedded_b64s = re.findall(r"Encoding\.UTF8\.GetString\(Convert\.FromBase64String\(\"([A-Za-z0-9+/=]+)\"\)\)", decomp_text)
    if len(embedded_b64s) < 2:
        raise RuntimeError("Could not parse embedded key/iv")
    embedded_key_text = base64.b64decode(embedded_b64s[0]).decode()
    embedded_iv_text = base64.b64decode(embedded_b64s[1]).decode()

    # Q5
    m_q5_enc = re.search(
        r"GetMethod\(.*?GmyBlvpJmXxAomnVcUmNKzLKRRTPaszLjJQnMGjPPJJRxElDHmZLPonhBNKuBAITxLqFwZi\(\"([A-Za-z0-9+/=]+)\"",
        decomp_text,
        re.S,
    )
    if not m_q5_enc:
        raise RuntimeError("Could not parse encrypted method name for Q5")
    answers["Q5"] = aes_cbc_decrypt_b64_to_text(m_q5_enc.group(1), embedded_key_text, embedded_iv_text)

    # Q6 and Q7
    m_q7_enc = re.search(
        r"SVaWxpZJokCOzKrqSeqfiujqSrnzufGEPSLkLgHgVJrRbwAluTrdopByLJegbAojDXZGZgEMwkkzcrpwQbeBNCqzrmybbAevu\s*=\s*.*?\(\"([A-Za-z0-9+/=]+)\"",
        decomp_text,
    )
    m_q6_enc = re.search(
        r"inexTlnoFHefcvtuIpavNvbGzoNHCKVfPeUelYXQRmiUmtpQeHtleZHMmxXFyFMUMYqXBpjJsjEBnhtgZWDVrKaPwhRNbrrlz\s*=\s*.*?\(\"([A-Za-z0-9+/=]+)\"",
        decomp_text,
    )
    if not m_q7_enc or not m_q6_enc:
        raise RuntimeError("Could not parse Q6/Q7 encrypted constants")
    answers["Q7"] = aes_cbc_decrypt_b64_to_text(m_q7_enc.group(1), embedded_key_text, embedded_iv_text)
    answers["Q6"] = aes_cbc_decrypt_b64_to_text(m_q6_enc.group(1), embedded_key_text, embedded_iv_text)

    # Q8: dump managed resource bytes using helper project
    helper_proj = Path(__file__).resolve().parent / "q8helper" / "q8helper.csproj"
    dumped_resource = outdir / "q8_resource.bin"
    run_cmd(
        [
            "dotnet",
            "run",
            "--project",
            str(helper_proj),
            "-v",
            "q",
            "--",
            str(stage1_path),
            answers["Q7"],
            str(dumped_resource),
        ]
    )

    res_raw = dumped_resource.read_bytes()
    res_dec = aes_cbc_decrypt(res_raw, embedded_key_text.encode(), embedded_iv_text.encode())

    img = Image.open(io.BytesIO(res_dec)).convert("RGB")
    w, h = img.size
    px = img.load()
    shell = bytearray(w * h)
    idx = 0
    for y in range(h):
        for x in range(w):
            shell[idx] = ((255 - px[x, y][0]) ^ 0x72) & 0xFF
            idx += 1
    answers["Q8"] = hashlib.sha256(shell).hexdigest()

    # Q9
    m_q9 = re.search(r"Path\.Combine\(Environment\.GetFolderPath\(Environment\.SpecialFolder\.Startup\),\s*\"([^\"]+)\"\)", decomp_text)
    if not m_q9:
        raise RuntimeError("Could not parse startup shortcut filename")
    answers["Q9"] = m_q9.group(1)

    # Q10
    m_temp_subdir = re.search(
        r"oAZBHiEWumylLHtEDVcrnqobaVcueQMydHRDWCRXcgrBDVLLrgldIXUYlYBMgkRDzZhdPQI\(\"([^\"]+)\"\)",
        decomp_text,
    )
    m_exe_name = re.search(r"new FileInfo\(Path\.Combine\(.*?,\s*\"([^\"]+)\"\)\);", decomp_text)
    if not m_temp_subdir or not m_exe_name:
        raise RuntimeError("Could not parse hidden execution path pieces")
    answers["Q10"] = f"C:\\Windows\\Temp\\{m_temp_subdir.group(1)}\\{m_exe_name.group(1)}"

    # Persist outputs
    (outdir / "answers.json").write_text(json.dumps(answers, indent=2))

    for i in range(1, 11):
        print(f"Q{i}: {answers[f'Q{i}']}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
