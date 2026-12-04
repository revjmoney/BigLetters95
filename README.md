<p align="center">
  <img src="docs/img/icon.png" width="96" height="96" alt="BigLetters95 keycap icon">
</p>

<h1 align="center">BigLetters95 Service Pack 2</h1>

<p align="center"><b>Uppercase governance for Windows.</b><br>
A structured, auditable workflow for a key that previously just worked.</p>

<p align="center">
  <a href="https://buymeacoffee.com/revjmoney"><img src="docs/img/buy-me-a-coffee.svg" width="300" alt="Buy me a coffee"></a>
</p>

<p align="center">
  By Rev. J. Money · <a href="https://jmscnc.com">jmscnc.com</a> · <a href="#installation">Install</a> · <a href="#the-workflow">Workflow</a> · <a href="#what-it-really-does-to-your-pc">Safety and privacy</a>
</p>

## Executive summary

Most organizations have no idea how many capital letters they use. There is no budget, no approval chain and no paper trail. Any employee can press Caps Lock at any time, for any reason, and nobody is notified.

BigLetters95 closes this gap. It replaces a single keypress with a twelve-step process covering intake, identity, authorization, procurement, appeals and audit. A typical engagement takes about four minutes, after which the operator may type approximately fifteen letters.

## Business outcomes

| Metric | Before | After |
|---|---|---|
| Time to first capital letter | Immediate | About 4 minutes |
| Approvals required | 0 | 1 notary, after 1 rejection |
| Cost per letter | Unmanaged | Fully managed, and rising |
| Accidental shouting | Possible | Requires a signature |
| Audit trail | None | Dot matrix |
| Customer satisfaction | Unknown | Very Satisfied (only available answer) |

## The workflow

| Step | Department | Deliverable |
|---|---|---|
| 1 | **Reception** | Review the license agreement in full. Demonstrate humanity through addition. |
| 2 | **Queue management** | You are number 847. Now serving: 12. |
| 3 | **Customer engagement** | Hold music. Your capital letter is important to us. |
| 4 | **Form 27-B/CAPS** | Declare in advance each letter you intend to capitalize, with written justification. All justifications are graded. |
| 5 | **Notary Public** | Submit a signature. Your first will be rejected for cause. The cause varies. |
| 6 | **Letter Credit Bureau** | Receive a score and a budget in Capital Units (CU). |
| 7 | **Mainframe connectivity** | 56k handshake. Progress is reported accurately up to 99%. |
| 8 | **Letter Market** | Caps Lock is enabled. Each letter is bought at the current market price. |
| 9 | **Court of Capital Appeals** | For operators who exhaust their budget. The court may award one letter. It is X. |
| 10 | **Audit** | Itemized usage, citations, and a yelling surcharge. |
| 11 | **Exit interview** | Your honest feedback, within the supported range. |
| 12 | **BigLetters95 Pro** | Unlocks the semicolon. Available by fax. |

Every step is staffed by **Doris**, who has been at this window since 1995 and gets a lunch.

<p align="center">
  <img src="docs/img/form.png" width="400" alt="Form 27-B/CAPS, with a checkbox for every letter and a box for the reason">
  <img src="docs/img/notary.png" width="400" alt="The notary window, with a signature box">
</p>
<p align="center">
  <img src="docs/img/market.png" width="400" alt="The Letter Market, showing a price for every letter and the remaining budget">
  <img src="docs/img/audit.png" width="400" alt="The dot matrix audit, with citations and a waived yelling surcharge">
</p>

## Letter procurement

- **Pricing:** vowels open at 1.50 CU and E at 2.00. J, Q, X and Z open at 0.50, reflecting demand. Everything else is 1.00.
- **Price discovery:** each purchase raises that letter 10% and lowers another 5%, at random, as markets do.
- **Market stability:** five vowels in a row doubles every price for ten seconds. Please plan your vowels.
- **Compliance:** an undeclared letter costs an additional 2.00 CU and is noted on your file.
- **Credit:** scores run from 300 to 850 and persist between visits. Debt carries forward. Operators below 400 qualify for a payment plan, presented in lowercase.

CU are imaginary. No money changes hands anywhere in the application.

## Installation

**Requirements:** 64-bit Windows with .NET Framework 4, which Windows 10 and 11 already include. Nothing to download. The compiler has been in your Windows folder the entire time.

Download or clone this repository, open PowerShell in its folder, and build:

```powershell
powershell -ExecutionPolicy Bypass -File .\Build.ps1
```

Then begin your engagement:

```powershell
.\BigLetters95SP2.exe
```

| Switch | Purpose |
|---|---|
| `/fast` | Shortens the waiting. Intended for testing. Doris disapproves. |
| `/amnesty` | Deletes your record. We have never met. |

## What it really does to your PC

*This section is not a joke.*

- **Emergency exit:** **Ctrl+Alt+Q** quits from any window and restores Caps Lock to how it was at launch. Ctrl+Alt+Q is shared with the other programs from the Office of Useless Software: one press closes all of them. If a different program has taken the shortcut, BigLetters95 refuses to start. The X on every window works too.
- **Keyboard hook:** it installs a system-wide low-level hook only while the Letter Market is open and while a granted appeal is waiting for its letter. The hook sees key presses in every program, reacts only to A to Z and Caps Lock, and never blocks or changes a key. Per-letter counts stay in memory and appear in the audit window. **Avoid typing passwords while the market is open**, as with any program that watches keys.
- **Caps Lock:** it turns Caps Lock on for the market and for an appeal, and restores it afterward. If it ever sticks on, press it.
- **Clipboard:** a completed visit **overwrites your clipboard** with a receipt. If Caps Lock is already on at launch, it turns Caps Lock off, replaces the clipboard with an amnesty receipt immediately, and the visit ends there.
- **Saved data:** one small text file, `%LOCALAPPDATA%\BigLetters95\record.txt`, holding a format version, visits, score, debt, defaults, citations and the last rejection number. What you type, sign or plead is never saved.
- **Not included:** network access, telemetry, autostart, installer, admin rights.
- **Antivirus:** an unsigned program with a keyboard hook may draw suspicion. That is reasonable of it. Read the source and build it yourself.
- **Removal:** run it with `/amnesty`, then delete the folder.

## Release status

**Pre-release.** The automated suite passes 245 checks using a simulated keyboard, clipboard and sound, with every window off-screen. A full visit on a real keyboard has not been validated yet. Save your clipboard before your first run.

```powershell
powershell -ExecutionPolicy Bypass -File .\Test.ps1
```

## For auditors

| File | Responsibility |
|---|---|
| `src/Engine.cs` | Market, budget, citations, score, approved rejection reasons |
| `src/Flow.cs` | Window order and every way out |
| `src/Native.cs` | Keyboard hook, Caps Lock, hotkey, clipboard |
| `src/Record.cs` | The entire filing system |
| `src/Sound.cs` | Doris, the hold music, and the modem |
| `src/Windows/` | The departments |
| `tests/Tests.cs` | Internal affairs |

If Windows has no working voice installed, Doris mumbles.

## Frequently asked questions

**Can I hold Shift instead?**
Yes. Shifted letters are outside our jurisdiction.

**What was in Service Pack 1?**
Service Pack 2 fixes issues introduced in Service Pack 1.

**Does it scale?**
One visit at a time. A second copy will be directed to the other window.

**How do I get BigLetters95 Pro?**
By fax. Nobody has ever gotten through.

## Support

Enterprise support is provided by one person and is powered by coffee. Contributions do not improve your credit score.

<p align="center">
  <a href="https://buymeacoffee.com/revjmoney"><img src="docs/img/buy-me-a-coffee.svg" width="300" alt="Buy me a coffee"></a>
</p>

For products that do something, visit **[jmscnc.com](https://jmscnc.com)**.

## License

[GPL-3.0](LICENSE). Copyright © 2026 Rev. J. Money, [jmscnc.com](https://jmscnc.com). Source code may be written in either case.
