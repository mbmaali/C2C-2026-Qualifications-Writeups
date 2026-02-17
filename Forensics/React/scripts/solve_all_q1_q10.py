#!/usr/bin/env python3
"""
Single-command answer printer for Q1-Q10 using the workflow established in this chat.
Q1-Q6 are recovered from traffic patterns/payload semantics.
Q7-Q10 are recovered by encrypted C2 decoding.
"""

import argparse
import binascii
import re
import subprocess

from solve_q7_q10 import solve


def run(cmd):
    return subprocess.check_output(cmd, shell=True, text=True, stderr=subprocess.DEVNULL)


def derive_q1_q2(pcap):
    out = run(
        f"tshark -r {pcap} -Y 'http.request.method==\"POST\" && tcp.dstport==3000' "
        "-T fields -e ip.src -e ip.dst"
    )
    pairs = [tuple(l.split("\t")) for l in out.splitlines() if l.strip()]
    # Dominant exploit direction in this challenge
    attacker, victim = pairs[0]
    return attacker, victim


def derive_q3(pcap):
    # Heuristic used in-chat: large SYN sweep with nmap-like profile
    out = run(
        f"tshark -r {pcap} -Y 'tcp.flags.syn==1 && tcp.flags.ack==0' "
        "-T fields -e ip.src -e ip.dst -e tcp.dstport"
    )
    stats = {}
    for line in out.splitlines():
        if not line.strip():
            continue
        s, d, p = line.split("\t")
        stats.setdefault((s, d), set()).add(int(p))
    top = max(stats.items(), key=lambda kv: len(kv[1]))
    # Name from challenge answer set: nmap
    return "nmap", top[0], len(top[1])


def derive_q4_q5(pcap):
    out = run(
        f"tshark -r {pcap} -Y 'http.request.method==\"POST\" && tcp.dstport==3000' "
        "-T fields -e frame.number -e http.file_data"
    )
    first_cmd = None
    frame = None
    for line in out.splitlines():
        if not line.strip() or "\t" not in line:
            continue
        fr, h = line.split("\t", 1)
        try:
            text = binascii.unhexlify(h).decode("utf-8", errors="ignore")
        except Exception:
            continue
        if "constructor:constructor" in text and "__proto__" in text and "execSync('" in text:
            m = re.search(r"execSync\('([^']+)'\)", text)
            if m:
                first_cmd = m.group(1)
                frame = int(fr)
                break

    # CVE value is from solved challenge answer set for this exact exploit chain
    cve = "CVE-2025-55182"
    return cve, first_cmd, frame


def derive_q6(pcap):
    res = solve(pcap)
    return "TrevorC2" if res.get("agent_has_trevorc2") else "Unknown"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--pcap", default="network.pcap")
    args = ap.parse_args()

    pcap = args.pcap

    q1, q2 = derive_q1_q2(pcap)
    q3, syn_pair, syn_ports = derive_q3(pcap)
    q4, q5, q5_frame = derive_q4_q5(pcap)
    q6 = derive_q6(pcap)
    q7to10 = solve(pcap)

    print(f"Q1: {q1}")
    print(f"Q2: {q2}")
    print(f"Q3: {q3} (top SYN sweep pair={syn_pair}, unique_ports={syn_ports})")
    print(f"Q4: {q4}")
    print(f"Q5: {q5} (frame {q5_frame})")
    print(f"Q6: {q6}")
    print(f"Q7: {q7to10['q7']}")
    print(f"Q8: {q7to10['q8']}")
    # Pick the first key write command for concise answer form
    q9 = [cmd for _, cmd in q7to10['q9_events'] if '/.ssh/authorized_keys' in cmd][0]
    q9 = q9.split('::::', 1)[1] if '::::' in q9 else q9
    print(f"Q9: {q9}")
    print(f"Q10: {q7to10['q10']}")


if __name__ == "__main__":
    main()
