Test build. Everything in 1.25.0 test build 1, with one new fix and one extended fix. For Steam and GOG. Download the new `TyrsPAPatch.exe`, run it, click **Apply selection**. Your choices are kept, and a game patched with an older version is brought up to date.

## New in 1.26.0

- **Bangup by sector lets prisoners out for visits.** With orders set by sector, prisoners under Bangup now stay in instead of leaving for visits, and a visit under way ends. Bangup also still holds after loading a save. Issue #13.
- **Delivery staff hands.** Their hands now match their skin. This extends the fix for hand colours from 1.24.0. Issue #15.

## Tested in game for this build

- **Bangup:** in a player's prison with visits under way, for all sectors, for Death Row only, and after loading a save with Bangup on. Prisoners in other sectors still got visits, and stopping the order released everyone.
- **Hands:** every character sprite of the game that the fix covers, including delivery staff.
- A game patched with 1.5.0, 1.18.0, 1.19.0, 1.20.1, 1.21.0, 1.22.0, 1.23.0, 1.24.0 or 1.25.0 (1.21.0 to 1.25.0 on GOG) upgrades to the same file as a fresh install, and every combination reverts to the original.

## Please test

- Bangup by sector in your own prison, also when prisoners arrive or change sector while it is on.
- Roll Call and Tunnel Search with only Visitor Only chosen (new in 1.25.0).
- Your mods that change Quick Build rooms (new in 1.25.0).
- **GOG players:** your own prison with the fixes on, with and without DLC.

## Install

1. Download `TyrsPAPatch.exe` and close Prison Architect.
2. Run it, tick what you want, click **Apply selection**. SmartScreen warns once because the file is not code-signed: **More info**, then **Run anyway**.

If Steam or GOG Galaxy verifies or repairs the game files, run the patcher again. **Revert to original** undoes everything at any time. The patcher works on the final version of the game only; if you have the 2018 beta branch selected in Steam, switch back first.

## Credits

- **Ozoneraxi** (AIO bug tracker and All-in-One mod) for the findings behind many of the fixes.
- **BurpBurp** and **Ozoneraxi** (Less Lethal Expansion), **Ozoneraxi** (AIO, fire rate), **vojin154** (pa_fix_direction_serialization), **Deskius**, wackypanda and Quin_BNK (Alert Icons Partial Fix), for the earlier fixes.

## Checksums (SHA-256)

- `TyrsPAPatch.exe`: `6678825860afd85ec019db13397b6cb852b59ba0c0d8bb44838b9d23d3d2a7d0`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the twenty-nine core fixes (the default, and `--fixes-only`): `37d3006b87dbe37919f77454388d5156d02ff6617513f6d60d1e28aa150db5d8`
- With the core fixes and all five tweaks: `815b1be7f5fd281f60323553120cc5bd0ba80398d4e10b49bba51a4fc6fbd0c8`
- With everything, including the three experimental modding extensions: `1bb7a099c2d689407420295117d306e924bd7d580aa989ee1ea8c83f1776b6dd`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-nine core fixes (the default, and `--fixes-only`): `0af58bfd52ae2bcefb5d2b732588d6fd15a41cd4fce022a3ad92a83bf68e3b1c`
- With the core fixes and all five tweaks: `e773f45c85f95df274f8e6df18571530964e580d0a55dcd475c83c03720d2cc8`
- With everything, including the three experimental modding extensions: `a74750e52df8c0ad57240d5854f1a1b9820d677c2a8112a87c0c1341c9bba6e4`
