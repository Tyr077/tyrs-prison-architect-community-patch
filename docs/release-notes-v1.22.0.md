Test build. Everything in 1.21.0 test build 1, with one new fix and one extended fix. For Steam and GOG. Download the new `TyrsPAPatch.exe`, run it, click **Apply selection**. Your choices are kept, and a game patched with an older version is brought up to date.

## New in 1.22.0

- **Emergency orders for Death Row sectors.** With orders set by sector, the **Death Row Only** button now works for Freefire, Lockdown and Roll Call. Before, only **ALL Sectors** reached Death Row. Bangup is not changed. Issue #13.
- **Knocked-out prisoners with an assigned guard are carried to a bed.** They were left on the floor until they recovered by themselves. This extends the fix *Assigned guards blocking solitary and treatment*. Issue #10.

## Tested in game for this build

- **Death Row orders:** with only Death Row chosen for Freefire, an armed guard in a Death Row sector was on Freefire with the fix and not without it. ALL Sectors still works, and choosing another sector does not affect Death Row.
- **Assigned guards:** in the reporter's prison, on Steam and on GOG, a knocked-out prisoner with an assigned guard was in a bed within about an hour of game time. Without the fix he was never taken to one.
- **Protective Custody in Unlocked sectors (issue #3):** with the optional tweak on, Protective Custody prisoners worked and attended programs in Unlocked sectors as well as in Shared ones.
- A game patched with 1.5.0, 1.18.0, 1.19.0, 1.20.1 or 1.21.0 (1.21.0 on GOG) upgrades to the same file as a fresh install, and every combination reverts to the original.

## Please test

- Lockdown and Roll Call with only Death Row chosen.
- **GOG players:** your own prison with the fixes on, with and without DLC.

## Install

1. Download `TyrsPAPatch.exe` and close Prison Architect.
2. Run it, tick what you want, click **Apply selection**. SmartScreen warns once because the file is not code-signed: **More info**, then **Run anyway**.

If Steam or GOG Galaxy verifies or repairs the game files, run the patcher again. **Revert to original** undoes everything at any time. The patcher works on the final version of the game only; if you have the 2018 beta branch selected in Steam, switch back first.

## Credits

- **Ozoneraxi** (AIO bug tracker and All-in-One mod) for the findings behind many of the fixes.
- **BurpBurp** and **Ozoneraxi** (Less Lethal Expansion), **Ozoneraxi** (AIO, fire rate), **vojin154** (pa_fix_direction_serialization), **Deskius**, wackypanda and Quin_BNK (Alert Icons Partial Fix), for the earlier fixes.

## Checksums (SHA-256)

- `TyrsPAPatch.exe`: `0fa792c88e592bc6b52d08776f2300d2c6e5d2eaaf037e3831f9c993600897af`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the twenty-four core fixes (the default, and `--fixes-only`): `b51c1e8baf4c281188ad537a065fd2d70eac3d30aef27655f419cf2ae81de6ce`
- With the core fixes and all five tweaks: `05931be8dce5139c72a4f5a0bd4c2cd61700095ffbb74a01f0979244ab27b17a`
- With everything, including the three experimental modding extensions: `2cf6f456d3ab63ebcbee1eab59c60c6f622bfa1b8d90e41a2982a9c0866df3bf`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-four core fixes (the default, and `--fixes-only`): `3b958dff0f4dfd28b7fed54f2f7365c73dd54b98ce1816d25cbc3c6a5842a417`
- With the core fixes and all five tweaks: `d383dbb3002afa03b0be82aed48d540fc003e68635a8fc3d2ea5409ea759bed8`
- With everything, including the three experimental modding extensions: `1a9114da34dae51b9d0c94516ae9c0f5abb053b3752924604f6ff271d9e198f4`
