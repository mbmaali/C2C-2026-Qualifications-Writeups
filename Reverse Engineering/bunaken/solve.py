#!/usr/bin/env python3
import argparse
import base64
import hashlib
from pathlib import Path

import zstandard as zstd
from Crypto.Cipher import AES


def pkcs7_unpad(data: bytes, block_size: int = 16) -> bytes:
    if not data:
        raise ValueError("decrypted data is empty")
    pad = data[-1]
    if pad < 1 or pad > block_size:
        raise ValueError(f"invalid PKCS#7 padding length: {pad}")
    if data[-pad:] != bytes([pad]) * pad:
        raise ValueError("invalid PKCS#7 padding bytes")
    return data[:-pad]


def recover_flag(input_file: Path) -> bytes:
    b64_data = input_file.read_text(encoding="utf-8").strip()
    encrypted = base64.b64decode(b64_data)
    if len(encrypted) <= 16:
        raise ValueError("ciphertext too short")

    iv = encrypted[:16]
    ciphertext = encrypted[16:]

    key = hashlib.sha256(b"sulawesi").digest()[:16]
    padded = AES.new(key, AES.MODE_CBC, iv).decrypt(ciphertext)
    compressed = pkcs7_unpad(padded)

    return zstd.ZstdDecompressor().decompress(compressed)


def main() -> None:
    parser = argparse.ArgumentParser(description="Recover Bunaken challenge flag")
    parser.add_argument("-i", "--input", default="flag.txt.bunakencrypted", help="input ciphertext path")
    parser.add_argument("-o", "--output", default="", help="optional output file path")
    args = parser.parse_args()

    flag_bytes = recover_flag(Path(args.input))
    flag_text = flag_bytes.decode("utf-8", errors="strict")
    print(flag_text)

    if args.output:
        Path(args.output).write_text(flag_text + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
