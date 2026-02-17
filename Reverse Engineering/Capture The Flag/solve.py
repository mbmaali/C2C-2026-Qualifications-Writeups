#!/usr/bin/env python3
import argparse
import base64
import struct
import sys

import UnityPy

DEFAULT_DATA_PATH = "extracted/assets/bin/Data/data.unity3d"
DEFAULT_CIPHERTEXT = (
    "m37Dm7dtQAEAClys4xu/S5CFIFsQnBwppswkOCORJq5byXYrSNUNF8gFh5ldu2Fv9jhEH2NRnZ1nLfDrsQ=="
)


def rc4_crypt(key_bytes, data):
    s = list(range(256))
    j = 0
    for i in range(256):
        j = (j + s[i] + key_bytes[i % len(key_bytes)]) & 0xFF
        s[i], s[j] = s[j], s[i]

    i = 0
    j = 0
    out = bytearray()
    for b in data:
        i = (i + 1) & 0xFF
        j = (j + s[i]) & 0xFF
        s[i], s[j] = s[j], s[i]
        out.append(b ^ s[(s[i] + s[j]) & 0xFF])
    return bytes(out)


def build_script_map(env):
    script_map = {}
    for obj in env.objects:
        if obj.type.name != "MonoScript":
            continue
        data = obj.read(check_read=False)
        namespace = getattr(data, "m_Namespace", "")
        class_name = getattr(data, "m_ClassName", "")
        full_name = f"{namespace}.{class_name}".strip(".")
        script_map[obj.path_id] = full_name
    return script_map


def extract_token_pairs(env, script_map):
    pairs = []
    for obj in env.objects:
        if obj.type.name != "MonoBehaviour":
            continue

        data = obj.read(check_read=False)
        script_ref = getattr(data, "m_Script", None)
        script_id = getattr(script_ref, "path_id", None)
        script_name = script_map.get(script_id, "")

        if script_name != "Platformer.Mechanics.TokenInstance":
            continue

        raw = obj.get_raw_data()
        key_index, key_value = struct.unpack_from("<ii", raw, len(raw) - 8)
        pairs.append((key_index, key_value & 0xFF, obj.path_id))

    return pairs


def main():
    parser = argparse.ArgumentParser(description="Solve C2C Unity token/RC4 challenge")
    parser.add_argument("--data", default=DEFAULT_DATA_PATH, help="Path to data.unity3d")
    parser.add_argument("--ciphertext", default=DEFAULT_CIPHERTEXT, help="Base64 ciphertext")
    args = parser.parse_args()

    env = UnityPy.load(args.data)
    script_map = build_script_map(env)
    pairs = extract_token_pairs(env, script_map)

    if len(pairs) != 100:
        print(f"[-] Expected 100 TokenInstance entries, got {len(pairs)}", file=sys.stderr)
        sys.exit(1)

    key = [0] * 100
    seen = set()
    for idx, val, path_id in pairs:
        if not (0 <= idx < 100):
            print(f"[-] Invalid keyIndex {idx} in object {path_id}", file=sys.stderr)
            sys.exit(1)
        if idx in seen:
            print(f"[-] Duplicate keyIndex {idx}", file=sys.stderr)
            sys.exit(1)
        seen.add(idx)
        key[idx] = val

    plaintext = rc4_crypt(key, base64.b64decode(args.ciphertext)).decode("utf-8")
    print(plaintext)


if __name__ == "__main__":
    main()
