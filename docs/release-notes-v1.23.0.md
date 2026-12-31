Test build. Everything in 1.22.0 test build 1, with one new fix and one new optional tweak for emergency callouts. For Steam and GOG. Download the new `TyrsPAPatch.exe`, run it, click **Apply selection**. Your choices are kept, and a game patched with an older version is brought up to date.

## New in 1.23.0

- **Callouts blocked by knocked-out units.** Knocked-out riot guards and elite ops no longer stop you from calling more once you dismiss their squad. Issue #16.
- **Armed Police blocked by your own armed guards.** Armed guards you hired no longer count as Armed Police, so they no longer stop you from calling them. Part of the same fix.
- **New optional tweak: Callouts limited only by squad count and money.** You can call another squad even while a dismissed one is still walking out. The maximum number of squads and the cost still apply. Off by default. Issue #16.

## Tested in game for this build

- **Riot police:** with three squads dismissed and knocked out, another call was refused without the fix and accepted with it, on Steam and on GOG.
- **Armed Police:** with six hired armed guards and no squad on the map, the call was refused without the fix and accepted with it, on Steam and on GOG.
- **The tweak:** with dismissed riot police, paramedics or Armed Police still on the map, another call was accepted. Calls over the maximum number of squads are still refused.
- A game patched with 1.5.0, 1.18.0, 1.19.0, 1.20.1, 1.21.0 or 1.22.0 (1.21.0 or 1.22.0 on GOG) upgrades to the same file as a fresh install, and every combination reverts to the original.

## Please test

- Callouts from the toolbar in your own prison, elite ops included.
- Lockdown and Roll Call with only Death Row chosen (new in 1.22.0).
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
- With the twenty-five core fixes (the default, and `--fixes-only`): `b51c1e8baf4c281188ad537a065fd2d70eac3d30aef27655f419cf2ae81de6ce`
- With the core fixes and all six tweaks: `05931be8dce5139c72a4f5a0bd4c2cd61700095ffbb74a01f0979244ab27b17a`
- With everything, including the three experimental modding extensions: `2cf6f456d3ab63ebcbee1eab59c60c6f622bfa1b8d90e41a2982a9c0866df3bf`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-five core fixes (the default, and `--fixes-only`): `3b958dff0f4dfd28b7fed54f2f7365c73dd54b98ce1816d25cbc3c6a5842a417`
- With the core fixes and all six tweaks: `d383dbb3002afa03b0be82aed48d540fc003e68635a8fc3d2ea5409ea759bed8`
- With everything, including the three experimental modding extensions: `1a9114da34dae51b9d0c94516ae9c0f5abb053b3752924604f6ff271d9e198f4`
