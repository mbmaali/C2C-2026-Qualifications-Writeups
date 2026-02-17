#!/usr/bin/env python3
"""
Submit known answers to the remote challenge service (if still online).
"""

import argparse
import socket
import time

ANSWERS = {
    1: "192.168.56.104",
    2: "192.168.56.103",
    3: "nmap",
    4: "CVE-2025-55182",
    5: "echo 123",
    6: "TrevorC2",
    7: "aa34042ac9c17b459b93c0d49c7124ea",
    8: "/etc/passwd",
    9: "echo 'ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAIP4L46b5SCsXlizakO+iXIr2pjQ48dryUiX1tCGbzEUZ kali@kali' > /home/daffainfo/.ssh/authorized_keys",
    10: "T1098.004",
}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--host", default="challenges.1pc.tf")
    parser.add_argument("--port", type=int, default=42108)
    parser.add_argument("--timeout", type=float, default=10.0)
    args = parser.parse_args()

    sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    sock.settimeout(args.timeout)
    sock.connect((args.host, args.port))

    buf = b""
    try:
        current_q = 0
        while True:
            data = sock.recv(4096)
            if not data:
                break
            buf += data
            text = buf.decode("utf-8", errors="ignore")
            print(text, end="")

            if "Question #" in text and "Your Answer:" in text:
                for q in range(1, 11):
                    if f"Question #{q}" in text:
                        current_q = q
                        break
                if current_q:
                    ans = ANSWERS[current_q] + "\n"
                    sock.sendall(ans.encode())
                    time.sleep(0.2)
                    buf = b""
    finally:
        sock.close()


if __name__ == "__main__":
    main()
