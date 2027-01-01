Test build. Everything in 1.24.0 test build 1, with one new fix and one extended fix. For Steam and GOG. Download the new `TyrsPAPatch.exe`, run it, click **Apply selection**. Your choices are kept, and a game patched with an older version is brought up to date.

## New in 1.25.0

- **Visitor Only in the sector menus.** With orders set by sector, Freefire, Tunnel Search, Shakedown, Lockdown, Bangup, Roll Call and Narcotic Search have a **Visitor Only** button. Before, only **ALL Sectors** reached these sectors. Searches of ALL Sectors now include them too. This extends the fix *Emergency orders for Death Row sectors*. Issue #14.
- **Mods can replace the game's Quick Build rooms.** Rooms in a mod's `prefabs.txt` and `prefabs_dlc.txt` replace the game's rooms of the same name. When several mods change the same room, the highest in the mod list wins. Issue #17.

## Tested in game for this build

- **Visitor Only:** in every menu, with ALL Sectors and Stop ALL. With only Visitor Only chosen, armed guards there were on Freefire, a janitor could not open a door there during Lockdown, and Shakedown and Narcotic Search searched prisoners there. The choice is read back from a save.
- **Quick Build rooms:** with two test mods that change the same rooms, and with Ozone's Fixes & Qol All-In-One.
- A game patched with 1.5.0, 1.18.0, 1.19.0, 1.20.1, 1.21.0, 1.22.0, 1.23.0 or 1.24.0 (1.21.0 to 1.24.0 on GOG) upgrades to the same file as a fresh install, and every combination reverts to the original.

## Please test

- Roll Call, Bangup and Tunnel Search with only Visitor Only chosen.
- Your mods that change Quick Build rooms.
- A fight with guards in stab vests: fists should be in front of the vest (new in 1.24.0).
- **GOG players:** your own prison with the fixes on, with and without DLC.

## Install

1. Download `TyrsPAPatch.exe` and close Prison Architect.
2. Run it, tick what you want, click **Apply selection**. SmartScreen warns once because the file is not code-signed: **More info**, then **Run anyway**.

If Steam or GOG Galaxy verifies or repairs the game files, run the patcher again. **Revert to original** undoes everything at any time. The patcher works on the final version of the game only; if you have the 2018 beta branch selected in Steam, switch back first.

## Credits

- **Ozoneraxi** (AIO bug tracker and All-in-One mod) for the findings behind many of the fixes.
- **BurpBurp** and **Ozoneraxi** (Less Lethal Expansion), **Ozoneraxi** (AIO, fire rate), **vojin154** (pa_fix_direction_serialization), **Deskius**, wackypanda and Quin_BNK (Alert Icons Partial Fix), for the earlier fixes.

## Checksums (SHA-256)

- `TyrsPAPatch.exe`: `b7aafc16a32f42b9cfdfbd85a5a565c980b4a550f1bdab16dcd1f644e03b6a8f`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the twenty-eight core fixes (the default, and `--fixes-only`): `d4c10cff4b92f78aae7c50b25167af1a886d0aef78f0513fdae54935ab0e0989`
- With the core fixes and all five tweaks: `136993d75f40fcbd6c7757f56faf2afc476416f27132bf4d32e40abc9222ca08`
- With everything, including the three experimental modding extensions: `99ec32a5f00194005ac9b2e049d432e9739c67df2dfe08efc07b79aecb59164c`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-eight core fixes (the default, and `--fixes-only`): `0882b881d5a54464debcff73b2ea73b2733fc7755ecf51198f79fcf35a2e5c03`
- With the core fixes and all five tweaks: `274ebe63aacb7e973cc9f62e8f4614b9aabd9182816fe2bac623d9e85427b926`
- With everything, including the three experimental modding extensions: `62042dccd3185d51be167babdfb426a0f66a296757b6a5c4b5dd46bf22e44316`
