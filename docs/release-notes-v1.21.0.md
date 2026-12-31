Test build. Everything in 1.20.1 test build 1, and it now works on the GOG version of the game. Download the new `TyrsPAPatch.exe`, run it, click **Apply selection**.

## New in 1.21.0

- **GOG support.** The patcher now accepts the GOG version of the game as well as the Steam one, with the same fixes, modding extensions and tweaks. It finds a GOG install on its own; if you have the game on both, it picks the Steam copy, and **Browse…** picks the other. Issue #12.

Nothing changes on Steam: your game file is the same as with 1.20.1.

## Tested in game for this build

On the GOG version without DLC:

- A prison loads and runs, unpatched and with the fixes and tweaks.
- Saved deployment directions, scripted status effects, solitary for prisoners with an assigned guard, and mod detection all work with the fixes and not without them.
- Every combination applies, and reverts to the original GOG file.

The other fixes have not been tried one by one on GOG.

## Please test

- **GOG players:** play your own prison with the fixes on, with and without DLC, and report anything that crashes or behaves differently from the unpatched game.

## Install

1. Download `TyrsPAPatch.exe` and close Prison Architect.
2. Run it, tick what you want, click **Apply selection**. SmartScreen warns once because the file is not code-signed: **More info**, then **Run anyway**.

If Steam or GOG Galaxy verifies or repairs the game files, run the patcher again. **Revert to original** undoes everything at any time. The patcher works on the final version of the game only; if you have the 2018 beta branch selected in Steam, switch back first.

## Credits

- **Ozoneraxi** (AIO bug tracker and All-in-One mod) for the findings behind many of the fixes.
- **BurpBurp** and **Ozoneraxi** (Less Lethal Expansion), **Ozoneraxi** (AIO, fire rate), **vojin154** (pa_fix_direction_serialization), **Deskius**, wackypanda and Quin_BNK (Alert Icons Partial Fix), for the earlier fixes.

## Checksums (SHA-256)

- `TyrsPAPatch.exe`: `390a66bdccc3b20e5fddda25a1164f830b2aefba155bd2ed329028748bdad861`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the twenty-three core fixes (the default, and `--fixes-only`): `ebdba2bf0c3516303eb79cf567ef688732910778df912b6f30ea9de02dee14db`
- With the core fixes and all five tweaks: `fd470d1ef9252e3ed5b954a3a82e042ab68d762bf878a29dd3a992346a86ffaf`
- With everything, including the three experimental modding extensions: `4fc8036d33cf29a3e9b85724e679f791e69587c7104133aa14e2da4de3e2bee5`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-three core fixes (the default, and `--fixes-only`): `0622bd832db2752362504a744232d1887a9944e1ed429690013bb05bb27a6d1b`
- With the core fixes and all five tweaks: `6c5e833f0c81722db00a4f159a849cba91ca4c400e43bfbb13e522ae0e5b016d`
- With everything, including the three experimental modding extensions: `9ec561ff0e562e2e60db04c9e23305b0fc22180cc0658840cb1859a3f7d828b7`
