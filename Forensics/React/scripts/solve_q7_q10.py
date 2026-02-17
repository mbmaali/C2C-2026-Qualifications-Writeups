#!/usr/bin/env python3
"""
Recover Q7-Q10 answers from network.pcap (PCAP-only workflow used in this chat).

Requirements:
- tshark in PATH
- pycryptodome
"""

import argparse
import base64
import hashlib
import json
import os
import re
import subprocess
import tempfile
import zlib
from Crypto.Cipher import AES

# Derived in-chat from TLS ClientKeyExchange decryption.
# Format accepted by tshark keylog parser: RSA <first8bytes_EPMS> <PMS>
RSA_PMS_LINES = [
    (
        "24e975fb3782d120",
        "030307d0219855b89f585bd37b72f187440054e1269e7a004ca87838a305d20a77074218d9eab0c99e5e1739b15c3b17",
    ),
    (
        "4adbbf93f9860c60",
        "0303b8d1f7c5a9a89c4a643050b4d39dc2b86395c731c5e8262e86ae6d0ed85bc0038d0156656ca47cae2dc2964ca375",
    ),
]


def run_tshark(cmd):
    return subprocess.check_output(cmd, shell=True, text=True, stderr=subprocess.DEVNULL)


def aes_cbc_b64_decrypt(enc_b64: str, key_text: str):
    key = hashlib.sha256(key_text.encode()).digest()
    enc = base64.b64decode(enc_b64)
    iv, ct = enc[:16], enc[16:]
    pt = AES.new(key, AES.MODE_CBC, iv).decrypt(ct)
    pad = pt[-1]
    if not (1 <= pad <= 16):
        return None
    return pt[:-pad].decode("utf-8", errors="replace")


def build_keylog_file(path: str):
    with open(path, "w", encoding="utf-8") as f:
        for epms8, pms in RSA_PMS_LINES:
            f.write(f"RSA {epms8} {pms}\n")


def decode_agent_and_cipher(pcap: str, keylog: str):
    hex_body = run_tshark(
        f"tshark -r {pcap} -o tls.keylog_file:{keylog} -d tcp.port==4433,tls "
        "-Y 'frame.number==2705' -T fields -e http.file_data"
    ).strip()
    body = bytes.fromhex(hex_body)
    loader = body.decode("utf-8", errors="ignore")

    m = re.search(r"exec\(\(_\)\(b'([^']+)'\)\)", loader, re.S)
    if not m:
        raise RuntimeError("Could not find first obfuscated blob in frame 2705")

    data = zlib.decompress(base64.b64decode(m.group(1).encode()[::-1]))

    # Repeated wrapper peeling (as observed in-chat)
    for _ in range(80):
        txt = data.decode("utf-8", errors="ignore")
        m = re.search(r"exec\(\(_\)\(b'([^']+)'\)\)", txt, re.S)
        if not m:
            break
        data = zlib.decompress(base64.b64decode(m.group(1).encode()[::-1]))

    plain = data.decode("utf-8", errors="ignore")
    m = re.search(r'^CIPHER\s*=\s*\("([a-f0-9]{32})"\)', plain, re.M)
    if not m:
        raise RuntimeError("CIPHER not found in decoded agent")
    return plain, m.group(1)


def extract_guid_events(pcap: str):
    out = run_tshark(
        f"tshark -r {pcap} -Y 'http.request.method==\"GET\" && "
        "ip.src==192.168.56.103 && ip.dst==192.168.56.104 && "
        "http.request.uri contains \"/images?guid=\"' "
        "-T fields -e frame.number -e frame.time_epoch -e http.request.uri"
    )
    events = []
    for line in out.splitlines():
        if not line.strip():
            continue
        fr, ts, uri = line.split("\t", 2)
        guid = uri.split("guid=")[1]
        events.append((int(fr), float(ts), guid))
    return events


def extract_oldcss_events(pcap: str):
    out = run_tshark(
        f"tshark -r {pcap} -Y 'http.response.code==200 && "
        "ip.src==192.168.56.104 && ip.dst==192.168.56.103 && "
        "tcp.stream==1015 && http.file_data' "
        "-T fields -e frame.number -e frame.time_epoch -e http.file_data"
    )
    events = []
    for line in out.splitlines():
        if not line.strip():
            continue
        fr, ts, hex_body = line.split("\t", 2)
        text = bytes.fromhex(hex_body).decode("utf-8", errors="ignore")
        m = re.search(r"oldcss=([A-Za-z0-9+/=]+)", text)
        if m:
            events.append((int(fr), float(ts), m.group(1)))
    return events


def solve(pcap: str):
    with tempfile.NamedTemporaryFile("w", delete=False) as tf:
        keylog = tf.name
    try:
        build_keylog_file(keylog)

        # Q7
        agent_text, cipher = decode_agent_and_cipher(pcap, keylog)

        # Verification sample from frame 2770 guid beacon
        guid_uri = run_tshark(
            f"tshark -r {pcap} -Y 'frame.number==2770' -T fields -e http.request.uri"
        ).strip()
        first_guid = guid_uri.split("guid=")[1]
        first_guid_inner = base64.b64decode(first_guid).decode("utf-8")
        verify_decrypt = aes_cbc_b64_decrypt(first_guid_inner, cipher)

        # Timeline decryption for Q8/Q9
        timeline = []

        for fr, ts, oldcss in extract_oldcss_events(pcap):
            dec = aes_cbc_b64_decrypt(oldcss, cipher)
            if dec is not None:
                timeline.append(
                    {
                        "frame": fr,
                        "ts": ts,
                        "type": "oldcss",
                        "decoded": dec,
                    }
                )

        for fr, ts, guid in extract_guid_events(pcap):
            dec = None
            try:
                inner_b64 = base64.b64decode(guid).decode("utf-8")
                dec = aes_cbc_b64_decrypt(inner_b64, cipher)
            except Exception:
                dec = None
            if dec is not None:
                timeline.append(
                    {
                        "frame": fr,
                        "ts": ts,
                        "type": "guid",
                        "decoded": dec,
                    }
                )

        timeline.sort(key=lambda x: x["ts"])

        # Q8: first file path touched by attacker command in decrypted oldcss channel
        q8 = None
        for ev in timeline:
            if ev["type"] != "oldcss":
                continue
            dec = ev["decoded"]
            if not dec or dec == "nothing":
                continue
            cmd = dec.split("::::", 1)[1] if "::::" in dec else dec
            paths = re.findall(r'(/[^\s\'\";|&]+)', cmd)
            if paths:
                q8 = paths[0]
                break

        # Q9: persistence command(s)
        persistence_cmds = []
        for ev in timeline:
            if ev["type"] != "oldcss":
                continue
            dec = ev["decoded"]
            if "/.ssh/authorized_keys" in dec or "mkdir /home/daffainfo/.ssh" in dec:
                persistence_cmds.append((ev["frame"], dec))

        # Q10: MITRE mapping for authorized_keys persistence
        q10 = "T1098.004"

        return {
            "q7": cipher,
            "q7_verify_frame_2770": verify_decrypt,
            "q8": q8,
            "q9_events": persistence_cmds,
            "q10": q10,
            "timeline": timeline,
            "agent_has_trevorc2": "TrevorC2" in agent_text,
            "agent_frame": 2705,
            "agent_request_frame": 2702,
        }
    finally:
        try:
            os.unlink(keylog)
        except OSError:
            pass


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--pcap", default="network.pcap")
    parser.add_argument("--json", help="Write full JSON output to file")
    args = parser.parse_args()

    result = solve(args.pcap)

    print("[+] Q7:", result["q7"])
    print("[+] Q7 verification decrypt (frame 2770):", result["q7_verify_frame_2770"])
    print("[+] Q8:", result["q8"])
    print("[+] Q9 events:")
    for fr, cmd in result["q9_events"]:
        print(f"    frame {fr}: {cmd}")
    print("[+] Q10:", result["q10"])

    if args.json:
        with open(args.json, "w", encoding="utf-8") as f:
            json.dump(result, f, indent=2)
        print(f"[+] Wrote JSON: {args.json}")


if __name__ == "__main__":
    main()
