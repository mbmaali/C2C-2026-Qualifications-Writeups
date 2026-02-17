# Challenge Overview
Target: `c2c2026-quals-blockchain-tge`  
Start page: `http://challenges.1pc.tf:50000/c2c2026-quals-blockchain-tge`

The challenge deploys three Solidity contracts:
- `Token.sol` (ERC20-like payment token)
- `TGE.sol` (tier registration + upgrade logic)
- `Setup.sol` (challenge setup and solve condition)

Solve condition in `Setup.sol`: `tge.userTiers(player) == 3`.

# Initial Analysis
Static analysis was done directly on the provided files:
- `TGE.sol`
- `Setup.sol`
- `Token.sol`

Key observations:
- `Setup` gives the player `15` tokens (`token.mint(player, 15)`).
- `TGE.buy()` requires `token.transferFrom(..., mintPrice[TIER_1])`.
- In constructor, `mintPrice[TIER_1] = maxSupplyTier1 = 15`, so player can buy exactly one Tier 1.
- `upgrade(2)` and `upgrade(3)` require:
  - sequential tier progression (`userTiers[msg.sender] + 1 == tier`)
  - `tgeActivated && isTgePeriod`
  - `preTGEBalance[msg.sender][tier] > preTGESupply[tier]`

# Vulnerability Identification
Vulnerable logic in `TGE.upgrade()`:

1. `_burn(msg.sender, tier-1, 1);`
2. `_mint(msg.sender, tier, 1);`
3. `require(preTGEBalance[msg.sender][tier] > preTGESupply[tier], "not eligible");`

Why this is exploitable:
- `_mint()` updates `preTGEBalance[to][tier]` when `isTgePeriod == true`.
- The eligibility check is performed **after** minting.
- Snapshot values `preTGESupply[tier]` are set only once when TGE is toggled from true to false.
- At snapshot time, tiers 2 and 3 supply are `0`.
- During `upgrade(2)` or `upgrade(3)`, `_mint()` sets attacker `preTGEBalance[..., tier]` to `1`, so `1 > 0` passes.

This is a check-effects ordering bug (state changed before access control check).

# Exploitation
Exploit transaction sequence:

1. Approve Tier 1 cost (`15`) to `TGE`.
2. Call `buy()` to register Tier 1.
3. Toggle TGE off then on via `Setup.enableTge(false)` and `Setup.enableTge(true)` to activate snapshot mode.
4. Call `upgrade(2)`.
5. Call `upgrade(3)`.
6. Call `/flag`.

Exact manual commands used during solve in this chat:

```bash
curl -s -c /tmp/tge_cookies -b /tmp/tge_cookies 'http://challenges.1pc.tf:35250/challenge'
curl -sSfL https://pwn.red/pow | sh -s 's.AAAnEA==.ZUw8iMHBVJWxPdbNJNRcDg=='
curl -s -c /tmp/tge_cookies -b /tmp/tge_cookies -H 'Content-Type: application/json' -d '{"solution":"s.Vm11YZ03nMAqK/SKpU0UUPmw2aRJuAAJz6b0gHnaQhhmR/C80pnlgWFMxuP25tcYxAAVeL4cFib1V64gm0LnattBj39kTqKdlahCPG/iw9C8pK9ybbdyfGbPJMzCvree8TRSf+kV1S5W2CKIy5pjHxKv2pIYppk4u1X37Kd4X9bxAnkZOgpYLAg1IwIpQdv0yojP6BSKEMnL6Pu8CFO0sQ=="}' 'http://challenges.1pc.tf:35250/solution'
curl -s -c /tmp/tge_cookies -b /tmp/tge_cookies -X POST 'http://challenges.1pc.tf:35250/launch'
curl -s -c /tmp/tge_cookies -b /tmp/tge_cookies 'http://challenges.1pc.tf:35250/flag'
```

Payload example used in verified run (`/solution`):

```json
{"solution":"s.UdOnHZrH9t14J4Pj3uBmANF0irNACJ5FUlgZVBIKUZBZ8Bq4rqzN3+2Ug6oWL/0mbe0dNxghlr868qgt3z1yeEHXfKQM8DjRH0LI1ltl9+dEy42wtlYIRTm38z4S370eeH5lpSbM3osZaHnVQNsw0lQJOWYP79ijOetXOtJc4PieySxII/BZ0BAZmFfSjCzMFPDz9rfJvMnD3wUgyp6zqQ=="}
```

Offsets:
- No binary offsets were used or required in this challenge.

# Files Used
- `official_tge_writeup/solve.py`
  - Purpose: Full automation of PoW solve, session handling, instance launch, Web3 exploit txs, and final flag retrieval.
  - Execution: `python official_tge_writeup/solve.py --base-url <launcher_base_url>`

- `official_tge_writeup/requirements.txt`
  - Purpose: Python dependencies for the solver.
  - Execution: `pip install -r official_tge_writeup/requirements.txt`

- `TGE.sol`
  - Purpose: Primary vulnerability source (`upgrade` ordering bug).
  - Usage: Inspected with `sed -n` during analysis.

- `Setup.sol`
  - Purpose: Shows initial token mint and final solve condition.
  - Usage: Inspected with `sed -n` during analysis.

- `Token.sol`
  - Purpose: Confirms payment token behavior and initial supply handling.
  - Usage: Inspected with `sed -n` during analysis.

- `official_tge_writeup/writeup.md`
  - Purpose: Final official writeup.
  - Usage: Submission document.

# How to Reproduce
Required dependencies:
- `python3`
- `venv` module
- `pip`
- `curl`
- `sh`
- `rg` (ripgrep, used to extract current dynamic port)

1. Resolve current challenge launcher port:

```bash
PORT=$(curl -s 'http://challenges.1pc.tf:50000/c2c2026-quals-blockchain-tge' | rg -o 'Port [0-9]+:8080' | head -n 1 | awk '{print $2}' | cut -d: -f1)
BASE_URL="http://challenges.1pc.tf:${PORT}"
echo "$BASE_URL"
```

2. Create isolated environment and install dependencies:

```bash
python3 -m venv /tmp/tge-writeup-venv
/tmp/tge-writeup-venv/bin/pip install -r official_tge_writeup/requirements.txt
```

3. Run exploit solver:

```bash
/tmp/tge-writeup-venv/bin/python official_tge_writeup/solve.py --base-url "$BASE_URL"
```

4. Expected result:
- Script prints successful tx hashes for `approve`, `buy`, `enableTge(false)`, `enableTge(true)`, `upgrade(2)`, `upgrade(3)`.
- `final tier: 3`
- `isSolved(): True`
- `/flag` response contains the flag.

# Flag
`C2C{just_a_warmup_from_someone_who_barely_warms_up}`

# Proof of Exploit
Verified run (fresh instance during this writeup process):

- PoW challenge:
  - `s.AAAnEA==.XdtlAEE4iVpUmMNuoo4wgA==`
- PoW solution submitted:
  - `s.UdOnHZrH9t14J4Pj3uBmANF0irNACJ5FUlgZVBIKUZBZ8Bq4rqzN3+2Ug6oWL/0mbe0dNxghlr868qgt3z1yeEHXfKQM8DjRH0LI1ltl9+dEy42wtlYIRTm38z4S370eeH5lpSbM3osZaHnVQNsw0lQJOWYP79ijOetXOtJc4PieySxII/BZ0BAZmFfSjCzMFPDz9rfJvMnD3wUgyp6zqQ==`
- Launch response included:
  - `RPC_URL`: `{ORIGIN}/eed17716-6bc0-461d-bd0a-c78fa19bff4b`
  - `SETUP_CONTRACT_ADDR`: `0xE54A6610bf5Cda4DEAA9a8076cE8dc4cc80c3A10`
  - `WALLET_ADDR`: `0x92E701E7221cC7a53aDB862eac338b16fF2FD8c3`

On-chain proof transactions:
- `approve`: `0x571da2646c9f46676757e81047d30e02139ea5c5d918acc85b4d2569a1dbec83`
- `buy`: `0x79403d6dbcbdcd67bcdc0945de34e4667aa5ebbf2f23caeb689f77376e455f2f`
- `enableTge(false)`: `0x357cc8851d893464945a150f0815b3fd5749ff34be18f04be8965ec49cd84e30`
- `enableTge(true)`: `0x20420ad52fa12012430a6c8766f9ee8b15d4359707ff106889b84bdee6c928b0`
- `upgrade(2)`: `0xc3cc5c0984a616ffbac7085141ded27b6ece7bca914f4a000c490a1386278b2e`
- `upgrade(3)`: `0xe60ad10937a9ae0edfe16bd7b84ba2e7ba4170b64dbd9a180d5d887ff72e0939`

Post-conditions:
- `final tier: 3`
- `isSolved(): True`
- `/flag`: `{"flag":"C2C{just_a_warmup_from_someone_who_barely_warms_up}","message":"Congratulations!","success":true}`

# AI Usage Disclosure
Did you use AI? → Yes  
Model → gpt-5.3-codex xhigh  
Subscription → ChatGPT Business  
Prompts Used → prompts.txt  
Verification → All AI-generated steps were executed manually in the terminal, including PoW solving, solution submission, launch, on-chain transactions, and flag retrieval. Failed assumptions (stale port `35250`) were corrected by re-discovering the active launcher port and re-running the full exploit.

# Lessons Learned
- Access-control or eligibility checks must be done before state mutations when the mutation affects checked state.
- Snapshot-based gating is fragile if snapshot-dependent variables can be modified prior to validation in the same call path.
- CTF infra ports can rotate; automation should resolve active target endpoints dynamically.
