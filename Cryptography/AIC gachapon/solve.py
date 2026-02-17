#!/usr/bin/env python3
import argparse
import json
import sys
import time
import urllib.error
import urllib.request

from z3 import Int, Optimize, Sum, sat

M = 2147483647
REDEEM_MAX = 10_000_000


def http_get_json(url: str):
    with urllib.request.urlopen(url, timeout=10) as r:
        return json.loads(r.read().decode())


def http_post_json(url: str, body: dict):
    data = json.dumps(body).encode()
    req = urllib.request.Request(url, data=data, headers={"Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(req, timeout=10) as r:
            return r.status, json.loads(r.read().decode())
    except urllib.error.HTTPError as e:
        payload = e.read().decode(errors="ignore")
        try:
            payload = json.loads(payload)
        except Exception:
            payload = {"raw": payload}
        return e.code, payload


def recover_codes(frames, timeout_ms=30000):
    frames = sorted(frames, key=lambda x: x["tickId"])
    t_count = len(frames)
    n = t_count * 25

    x = [Int(f"x{i}") for i in range(n)]
    opt = Optimize()
    opt.set("timeout", timeout_ms)

    for v in x:
        opt.add(v >= 0, v < M)

    # Compat PRNG recurrence used by seeded .NET Random:
    # x[i] = x[i-55] - x[i-34] (mod int.MaxValue)
    for i in range(55, n):
        k = Int(f"k{i}")
        opt.add(k >= 0, k <= 1)
        opt.add(x[i] == x[i - 55] - x[i - 34] + k * M)

    rounding_errs = []

    for ti, fr in enumerate(frames):
        b = ti * 25

        # draws 1..3: Next(10) -> reels
        for j, d in enumerate(fr["reels"], start=1):
            lo = (d * M + 9) // 10
            hi = ((d + 1) * M + 9) // 10 - 1
            opt.add(x[b + j - 1] >= lo, x[b + j - 1] <= hi)

        # draw 4: Next(1_000_000) -> jackpot preview
        d = fr["jackpotPreview"]
        lo = (d * M + 1_000_000 - 1) // 1_000_000
        hi = ((d + 1) * M + 1_000_000 - 1) // 1_000_000 - 1
        opt.add(x[b + 3] >= lo, x[b + 3] <= hi)

        # draws 5..20: Next(int.MaxValue) -> sampleInts
        # Allow +/- 1 floating-point edge behavior via x == val or x == val + 1.
        for j, val in enumerate(fr["sampleInts"], start=5):
            e = Int(f"e_{ti}_{j}")
            opt.add(e >= 0, e <= 1)
            opt.add(x[b + j - 1] == int(val) + e)
            rounding_errs.append(e)

        # draws 21..24: NextBytes(4) -> low byte of each internal sample
        bb = bytes.fromhex(fr["sampleBytesHex"])
        for off, byte in enumerate(bb, start=21):
            opt.add(x[b + off - 1] % 256 == byte)

    opt.minimize(Sum(rounding_errs))

    if opt.check() != sat:
        return None

    m = opt.model()
    err_count = sum(m[e].as_long() for e in rounding_errs)

    predictions = []
    for ti, fr in enumerate(frames):
        y = m[x[ti * 25 + 24]].as_long()  # draw #25 = redeem code source
        code = (y * REDEEM_MAX) // M
        predictions.append((fr["tickId"], code))

    return err_count, predictions


def main():
    ap = argparse.ArgumentParser(description="Exploit Lucky Slots redeem code prediction")
    ap.add_argument("host", help="host:port (example: challenges.1pc.tf:45888)")
    ap.add_argument("--scheme", default="http", choices=["http", "https"])
    ap.add_argument("--recent", type=int, default=30)
    ap.add_argument("--window", type=int, default=12)
    ap.add_argument("--retries", type=int, default=8)
    ap.add_argument("--solve-timeout-ms", type=int, default=30000)
    args = ap.parse_args()

    base = f"{args.scheme}://{args.host}"

    for attempt in range(1, args.retries + 1):
        recent = http_get_json(f"{base}/api/recent/{args.recent}")
        recent = sorted(recent, key=lambda x: x["tickId"])[-args.window :]
        if not recent:
            print(f"[attempt {attempt}] no frames")
            time.sleep(1.0)
            continue

        solved = recover_codes(recent, timeout_ms=args.solve_timeout_ms)
        if solved is None:
            print(f"[attempt {attempt}] solver unsat")
            time.sleep(1.0)
            continue

        err_count, preds = solved
        print(f"[attempt {attempt}] ticks {preds[0][0]}..{preds[-1][0]} rounding_errs={err_count}")

        # Try newest predicted ticks first.
        for tick_id, code in reversed(preds):
            status, body = http_post_json(f"{base}/api/redeem", {"tickId": tick_id, "code": code})
            print(f"  redeem tick={tick_id} code={code} status={status} body={body}")

            if isinstance(body, dict) and body.get("success") is True and "flag" in body:
                print(f"FLAG: {body['flag']}")
                return 0

        time.sleep(1.0)

    print("Failed to recover flag within retries", file=sys.stderr)
    return 1


if __name__ == "__main__":
    raise SystemExit(main())
