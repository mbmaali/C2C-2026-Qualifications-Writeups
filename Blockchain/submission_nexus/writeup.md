# Challenge Overview
`nexus` is a smart-contract challenge with three contracts:
- `Essence.sol`
- `CrystalNexus.sol`
- `Setup.sol`

Solve condition in `Setup.sol`:
- `isSolved()` returns true when `essence.balanceOf(player) > 20250 ether`
- Player starts with `10000 ether`

# Initial Analysis
Files analyzed:
- `Essence.sol`
- `CrystalNexus.sol`
- `Setup.sol`

Key observations from source:
- `Setup.conductRituals()` mints `15000 ether` to itself and attunes twice (`6000` then `9000`).
- `CrystalNexus.attune()` mints crystals with:
  - `crystals = essenceAmount * totalCrystals / amplitude`
- `amplitude()` is:
  - `essence.balanceOf(nexus) - catalystReserve`
- Integer division truncates toward zero.

Remote interaction steps used:
1. Challenge control panel was reached at:
   - `http://challenges.1pc.tf:50000/c2c2026-quals-blockchain-nexus`
2. Active launcher port was extracted via WebSocket status:
```bash
python3 - <<'PY'
import asyncio, json, websockets
url = 'ws://challenges.1pc.tf:50000/c2c2026-quals-blockchain-nexus/ws'
async def main():
    async with websockets.connect(url) as ws:
        await ws.send(json.dumps({'type':'start','data':{}}))
        while True:
            msg = json.loads(await ws.recv())
            if msg.get('type') == 'status':
                print(msg['data'].get('allocated_ports', []))
                break
asyncio.run(main())
PY
```
Example output used during validation:
- `['31968:8080']`

So launcher base URL became:
- `http://challenges.1pc.tf:31968`

# Vulnerability Identification
The exploit is an integer-truncation attack in `CrystalNexus.attune()`.

Formula:
- `crystals = (essenceAmount * totalCrystals) / amplitude`

If `totalCrystals` is very small and `amplitude` is made very large, this rounds down to `0`.

What we did:
1. Minted ourselves exactly `1` crystal by attuning `1 wei` first.
2. Donated `6000 ether` directly to Nexus using `Essence.transfer(nexus, amount)`.
   - This increases `amplitude`.
   - This does **not** mint crystals.
3. Called `Setup.conductRituals()`.
   - Setup’s two attunes mint `0` crystals because of truncation.
4. Dissolved our only crystal.
   - Since total crystals stayed `1`, that 1 crystal represented essentially the entire pool.

Why this works technically:
- After donation, `amplitude` is very large.
- During Setup attunes:
  - `6000 ether * 1 / huge_amplitude = 0`
  - `9000 ether * 1 / huge_amplitude = 0`
- Setup gets zero shares despite depositing essence.
- Our 1 crystal still represents nearly all claimable value.

# Exploitation
Payload sequence used (exact transaction calls):
1. `essence.approve(nexus, 1)`
2. `nexus.attune(1)`
3. `essence.transfer(nexus, 6000 ether)`
4. `setup.conductRituals()`
5. `nexus.dissolve(1, player)`

Result:
- Player ESS balance became `20380 ether` (`20380000000000000000000` wei)
- Solve threshold is `20250 ether`
- `setup.isSolved()` returned `true`

# Files Used
- `submission_nexus/solve_nexus.py`
Purpose: End-to-end automation of PoW solve, instance launch, exploit transactions, and `/flag` retrieval.
Execution:
```bash
/tmp/venv/bin/python submission_nexus/solve_nexus.py --base-url http://challenges.1pc.tf:31968
```

- `submission_nexus/requirements.txt`
Purpose: Python dependencies required by the solve script.
Execution:
```bash
/tmp/venv/bin/pip install -r submission_nexus/requirements.txt
```

- `submission_nexus/proof_run.txt`
Purpose: Captured output from a successful exploit run.
Generation:
```bash
/tmp/venv/bin/python submission_nexus/solve_nexus.py --base-url http://challenges.1pc.tf:31968 | tee submission_nexus/proof_run.txt
```

- `submission_nexus/writeup.md`
Purpose: Final official writeup.

# How to Reproduce
1. Discover current launcher port from the challenge control endpoint.
```bash
python3 - <<'PY'
import asyncio, json, websockets
url = 'ws://challenges.1pc.tf:50000/c2c2026-quals-blockchain-nexus/ws'
async def main():
    async with websockets.connect(url) as ws:
        await ws.send(json.dumps({'type':'start','data':{}}))
        while True:
            msg = json.loads(await ws.recv())
            if msg.get('type') == 'status':
                print(msg['data'].get('allocated_ports', []))
                break
asyncio.run(main())
PY
```
Pick the external port from output `['<PORT>:8080']`.

2. Prepare Python environment.
```bash
python3 -m venv /tmp/venv
/tmp/venv/bin/pip install -r submission_nexus/requirements.txt
```

3. Run solver.
```bash
/tmp/venv/bin/python submission_nexus/solve_nexus.py --base-url http://challenges.1pc.tf:<PORT>
```

4. Observe success indicators in output:
- `isSolved: True`
- `/flag: {"flag":"C2C{...}" ...}`

Dependencies required:
- `python3`
- `requests`
- `web3==6.12.0`
- `setuptools<70`
- `curl` (for `https://pwn.red/pow` helper)

Offsets:
- No memory offsets or binary offsets were needed in this challenge.

# Flag
`C2C{the_essence_of_nexus_is_donation_hahahaha}`

# Proof of Exploit
A validated run was captured in `submission_nexus/proof_run.txt`.

Key lines from that proof file:
- `isSolved: True`
- `/flag: {"flag":"C2C{the_essence_of_nexus_is_donation_hahahaha}","message":"Congratulations!","success":true}`

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → Each AI-produced step was manually executed against the live instance. Failed attempts were discarded, successful commands were re-run, and final exploit was validated by confirming `isSolved == true` and retrieving the real flag from `/flag`.

# Lessons Learned
- Share-mint formulas using integer division are dangerous when `totalShares` is tiny.
- Direct donations to a pool can desynchronize value (`amplitude`) from shares (`totalCrystals`) if not accounted for.
- A single minimal-share mint can become dominant if later deposits round to zero shares.
- Reproducibility is improved by scripting the full chain: PoW, launch, exploit txs, and flag retrieval.
