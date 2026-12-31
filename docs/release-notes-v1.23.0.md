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

- `TyrsPAPatch.exe`: `cc38a657c715290ab2d9d53594600f680a2e3920effee80c45356491d27ab4de`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the twenty-five core fixes (the default, and `--fixes-only`): `e1720a84bb460514f0a3cf6dd0564205c87bc04a22dca2c930c50cd4ff6c9c8c`
- With the core fixes and all six tweaks: `8863385c129c6be67cf5f0586ee8b22b4c1a186776d491231cf055fdce7a38f7`
- With everything, including the three experimental modding extensions: `ea8a4331d5bce3e36045a0be59cdfa4185b1da9a5d849f812cb6cd6b6c936096`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-five core fixes (the default, and `--fixes-only`): `ac48bb3d24cb93648987d37540bd1aa35f21dad57602c1adf7154101318c58e4`
- With the core fixes and all six tweaks: `d593aad43a9ebe3cd6705fdf19e003fa93db8caf038bd18e470a2d982ea89c0b`
- With everything, including the three experimental modding extensions: `957188dd726ba3304547838693621e38a48c6e20f2bfda1ca8cbdf7326a851ac`
