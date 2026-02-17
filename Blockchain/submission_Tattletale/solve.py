#!/usr/bin/env python3
import re
import struct
import subprocess
import sys
from pathlib import Path

EVENT_STRUCT_FMT = "QQHHi"
EVENT_SIZE = struct.calcsize(EVENT_STRUCT_FMT)


KEYMAP = {
    2: "1",
    3: "2",
    4: "3",
    5: "4",
    6: "5",
    7: "6",
    8: "7",
    9: "8",
    10: "9",
    11: "0",
    12: "-",
    13: "=",
    14: "<BS>",
    15: "\t",
    16: "q",
    17: "w",
    18: "e",
    19: "r",
    20: "t",
    21: "y",
    22: "u",
    23: "i",
    24: "o",
    25: "p",
    26: "[",
    27: "]",
    28: "\n",
    29: "<CTRL>",
    30: "a",
    31: "s",
    32: "d",
    33: "f",
    34: "g",
    35: "h",
    36: "j",
    37: "k",
    38: "l",
    39: ";",
    40: "'",
    41: "`",
    42: "<LSHIFT>",
    43: "\\",
    44: "z",
    45: "x",
    46: "c",
    47: "v",
    48: "b",
    49: "n",
    50: "m",
    51: ",",
    52: ".",
    53: "/",
    54: "<RSHIFT>",
    55: "*",
    56: "<ALT>",
    57: " ",
    58: "<CAPS>",
}

SHIFTED = {
    "1": "!",
    "2": "@",
    "3": "#",
    "4": "$",
    "5": "%",
    "6": "^",
    "7": "&",
    "8": "*",
    "9": "(",
    "0": ")",
    "-": "_",
    "=": "+",
    "[": "{",
    "]": "}",
    "\\": "|",
    ";": ":",
    "'": "\"",
    "`": "~",
    ",": "<",
    ".": ">",
    "/": "?",
}


def decode_keylog(path: Path) -> str:
    data = path.read_bytes()
    out = []
    shift = False
    caps = False

    for offset in range(0, len(data), EVENT_SIZE):
        chunk = data[offset : offset + EVENT_SIZE]
        if len(chunk) < EVENT_SIZE:
            break
        _, _, ev_type, code, value = struct.unpack(EVENT_STRUCT_FMT, chunk)

        if ev_type != 1:
            continue

        if code in (42, 54):
            if value == 1:
                shift = True
            elif value == 0:
                shift = False
            continue

        if code == 58 and value == 1:
            caps = not caps
            continue

        if value != 1:
            continue

        key = KEYMAP.get(code)
        if not key:
            continue
        if key == "<BS>":
            if out:
                out.pop()
            continue
        if key.startswith("<"):
            continue

        if key.isalpha():
            key = key.upper() if shift ^ caps else key
        elif shift and key in SHIFTED:
            key = SHIFTED[key]

        out.append(key)

    return "".join(out)


def extract_password(commands: str) -> str:
    m = re.search(r"-pass pass:([^\s]+)\s+-in whatisthis\.baboi", commands)
    if not m:
        raise RuntimeError("Could not recover openssl password from decoded keylog.")
    return m.group(1)


def decrypt_file(enc_path: Path, password: str, out_path: Path) -> None:
    subprocess.run(
        [
            "openssl",
            "enc",
            "-d",
            "-aes-256-cbc",
            "-salt",
            "-pass",
            f"pass:{password}",
            "-in",
            str(enc_path),
            "-out",
            str(out_path),
        ],
        check=True,
        capture_output=True,
        text=True,
    )


def rebuild_from_od_dump(path: Path) -> bytes:
    octal_numbers = []
    for line in path.read_text().splitlines():
        parts = line.strip().split()
        if len(parts) < 2:
            continue
        for word in parts[1:]:
            if re.fullmatch(r"[0-7]+", word):
                octal_numbers.append(int(word, 8))

    raw = bytearray()
    for n in octal_numbers:
        raw += struct.pack("<H", n & 0xFFFF)
    return bytes(raw)


def main() -> int:
    base = Path(".")
    keylog_path = base / "cron.aseng"
    enc_path = base / "whatisthis.enc"
    baboi_path = base / "whatisthis.baboi"
    recovered_env_path = base / "whatisthis.recovered"

    decoded = decode_keylog(keylog_path)
    password = extract_password(decoded)
    decrypt_file(enc_path, password, baboi_path)

    recovered = rebuild_from_od_dump(baboi_path)
    recovered_env_path.write_bytes(recovered)

    text = recovered.decode("utf-8", errors="ignore")
    flag_line = next((line for line in text.splitlines() if line.startswith("FLAG=")), None)
    if not flag_line:
        print("Decoded keylog commands:")
        print(decoded)
        raise RuntimeError("FLAG variable not found in reconstructed environment data.")

    print("Decoded commands from keylogger:")
    print(decoded)
    print()
    print(f"Recovered password: {password}")
    print(f"Recovered environment file: {recovered_env_path}")
    print(flag_line)
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as exc:
        print(f"[!] {exc}", file=sys.stderr)
        raise SystemExit(1)
