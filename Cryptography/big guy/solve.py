#!/usr/bin/env python3
import argparse
import ast
import itertools
import json
import math
import re
import string
import sys

from pwn import context, process, remote


SPONGE_RE = re.compile(r"^spongebob (\[.*\]) (b.*) ok$")
HEX_LINE_RE = re.compile(r"^flag([12])_ct\.hex\(\) = '([0-9a-f]+)'$")
context.log_level = "error"


class LocalConn:
    def __init__(self, chall_path: str, timeout: float):
        self.tube = process(["python3", chall_path])
        self.timeout = timeout

    def send_json(self, obj):
        self.tube.sendline(json.dumps(obj).encode())

    def readline(self) -> str:
        line = self.tube.recvline(timeout=self.timeout)
        if not line:
            raise TimeoutError("local recvline timeout or EOF")
        return line.decode(errors="ignore").rstrip("\n")

    def close(self):
        try:
            self.tube.close()
        except Exception:
            pass


class RemoteConn:
    def __init__(self, host: str, port: int, timeout: float):
        self.tube = remote(host, port)
        self.timeout = timeout

    def send_json(self, obj):
        self.tube.sendline(json.dumps(obj).encode())

    def readline(self) -> str:
        line = self.tube.recvline(timeout=self.timeout)
        if not line:
            raise TimeoutError("remote recvline timeout or EOF")
        return line.decode(errors="ignore").rstrip("\n")

    def close(self):
        try:
            self.tube.close()
        except Exception:
            pass


def parse_round(lines):
    sline = next((x for x in lines if x.startswith("spongebob ")), None)
    if sline is None:
        raise ValueError("missing spongebob line")
    m = SPONGE_RE.match(sline)
    if not m:
        raise ValueError(f"bad spongebob line: {sline}")
    big = ast.literal_eval(m.group(1))
    pants = ast.literal_eval(m.group(2))

    ct1 = None
    ct2 = None
    for line in lines:
        hm = HEX_LINE_RE.match(line)
        if not hm:
            continue
        idx = int(hm.group(1))
        data = bytes.fromhex(hm.group(2))
        if idx == 1:
            ct1 = data
        else:
            ct2 = data
    if ct1 is None or ct2 is None:
        raise ValueError("missing ciphertext lines")
    return big, pants, ct1, ct2


def read_round(conn):
    lines = []
    while True:
        line = conn.readline()
        lines.append(line)
        if line.startswith("flag2_ct.hex()"):
            return parse_round(lines)


def parse_ct_line(line):
    return ast.literal_eval(line.split("=", 1)[1].strip())


def query_ct_big(conn, iv, plaintext):
    conn.send_json({"options": "encrypt", "iv": iv, "plaintext": plaintext})
    first = conn.readline()
    if first.startswith("ct_big = "):
        ct_big = parse_ct_line(first)
        _ = conn.readline()  # ct_pants or nope
        return ct_big
    return None


def recover_part2(conn, round_data, max_tries=200):
    cur = round_data
    for _ in range(max_tries):
        big, pants, _, ct2 = cur
        if sum(a != b for a, b in zip(big, pants)) >= 3:
            ct_big = query_ct_big(conn, list(pants), "A" * len(ct2))
            if ct_big is not None:
                ks = bytes(c ^ 0x41 for c in ct_big[: len(ct2)])
                return bytes(c ^ k for c, k in zip(ct2, ks))
        conn.send_json({"options": "reset"})
        cur = read_round(conn)
    raise RuntimeError("failed to recover flag second half")


def is_printable(bs):
    return all(chr(b) in string.printable for b in bs)


def recover_part1(
    conn,
    max_tries=400,
    prefixes=(b"C2C{", b"c2c{", b"flag{", b"1pc{", b"1PC{"),
):
    weights = [65536, 256, 1]
    max_j = sum(weights)
    for _ in range(max_tries):
        conn.send_json({"options": "reset"})
        big, _, ct1, _ = read_round(conn)

        iv = big[:]
        for idx in (13, 14, 15):
            iv[idx] ^= 1

        blocks_needed = math.ceil(len(ct1) / 16)
        nbytes = (max_j + blocks_needed) * 16
        ct_big = query_ct_big(conn, iv, "A" * nbytes)
        if ct_big is None:
            continue

        candidates = []
        for s13, s14, s15 in itertools.product([1, -1], repeat=3):
            delta = s13 * weights[0] + s14 * weights[1] + s15 * weights[2]
            if delta >= 0:
                continue
            j = -delta
            start = j * 16
            end = start + len(ct1)
            if end > len(ct_big):
                continue
            seg = ct_big[start:end]
            ks = bytes(c ^ 0x41 for c in seg)
            part = bytes(c ^ k for c, k in zip(ct1, ks))
            if is_printable(part):
                candidates.append(part)

        for c in candidates:
            if c.startswith(prefixes):
                return c
        if len(candidates) == 1:
            return candidates[0]
    raise RuntimeError("failed to recover flag first half")


def solve(conn):
    first_round = read_round(conn)
    part2 = recover_part2(conn, first_round)
    part1 = recover_part1(conn)
    return part1 + part2


def main():
    ap = argparse.ArgumentParser(description="big guy pants ok solver")
    ap.add_argument("--local", action="store_true", help="run against local chall.py")
    ap.add_argument("--chall", default="chall.py", help="path to local chall.py")
    ap.add_argument("--host", help="remote host")
    ap.add_argument("--port", type=int, help="remote port")
    ap.add_argument("--timeout", type=float, default=300.0, help="recvline timeout")
    args = ap.parse_args()

    if args.local:
        conn = LocalConn(args.chall, timeout=args.timeout)
    else:
        if not args.host or not args.port:
            print("use --local or provide --host and --port", file=sys.stderr)
            sys.exit(1)
        conn = RemoteConn(args.host, args.port, timeout=args.timeout)

    try:
        flag = solve(conn)
        print(flag.decode(errors="replace"))
    finally:
        conn.close()


if __name__ == "__main__":
    main()
