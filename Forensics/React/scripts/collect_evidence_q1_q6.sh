#!/usr/bin/env bash
set -euo pipefail
PCAP=${1:-network.pcap}

echo "[Q1/Q2] Source->Destination pairs for attacker POST exploit traffic:" 
tshark -r "$PCAP" -Y 'http.request.method=="POST" && tcp.dstport==3000' -T fields -e ip.src -e ip.dst | sort -u

echo

echo "[Q3] SYN scan profile (src dst unique_dst_ports syn_count)" 
python3 - "$PCAP" <<'PY'
import subprocess, sys
pcap=sys.argv[1]
out=subprocess.check_output(
    f"tshark -r {pcap} -Y 'tcp.flags.syn==1 && tcp.flags.ack==0' -T fields -e ip.src -e ip.dst -e tcp.dstport",
    shell=True, text=True
)
stats={}
for line in out.splitlines():
    if not line.strip():
        continue
    s,d,p=line.split('\t')
    stats.setdefault((s,d), {'ports':set(), 'syn':0})
    stats[(s,d)]['ports'].add(int(p)); stats[(s,d)]['syn']+=1
for (s,d),v in sorted(stats.items(), key=lambda kv:(len(kv[1]['ports']), kv[1]['syn']), reverse=True)[:5]:
    print(s,d,len(v['ports']),v['syn'])
PY

echo

echo "[Q4/Q5] First malicious Server Action POST frame + extracted execSync command:" 
python3 - "$PCAP" <<'PY'
import re,subprocess,sys,binascii
pcap=sys.argv[1]
out=subprocess.check_output(
    f"tshark -r {pcap} -Y 'http.request.method==\"POST\" && tcp.dstport==3000' -T fields -e frame.number -e http.file_data",
    shell=True, text=True
)
for line in out.splitlines():
    if not line.strip() or '\t' not in line:
        continue
    fr,h=line.split('\t',1)
    try:
        text=binascii.unhexlify(h).decode('utf-8',errors='ignore')
    except Exception:
        continue
    if "constructor:constructor" in text and "__proto__" in text and "execSync('" in text:
        m=re.search(r"execSync\('([^']+)'\)", text)
        print("frame",fr)
        print("contains __proto__ + constructor:constructor gadget chain = Next.js Server Action abuse")
        if m:
            print("first execSync command:",m.group(1))
        break
PY

echo

echo "[Q6] TrevorC2 evidence from solved agent payload:" 
python3 scripts/solve_q7_q10.py --pcap "$PCAP" --json /tmp/q7q10.json >/dev/null
python3 - <<'PY'
import json
x=json.load(open('/tmp/q7q10.json'))
print('agent_has_trevorc2 =', x['agent_has_trevorc2'])
print('agent download frames = request', x['agent_request_frame'], 'response', x['agent_frame'])
PY
