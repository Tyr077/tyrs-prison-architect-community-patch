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

- `TyrsPAPatch.exe`: `555b433c25dc61d8a5de9640bc12fae7f56f606d6902a0845b2855dd814a5b2c`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the twenty-eight core fixes (the default, and `--fixes-only`): `52068be55db89d78f0d7534ecdca13e339ff574238f029e0b8e5d2cc3855f4b0`
- With the core fixes and all five tweaks: `584ee48ae653de93e361d4de10fd8da85b2f9a296d48f61638eca704340199db`
- With everything, including the three experimental modding extensions: `a05cc7838554b0e4984b8e14dc0537053925bfdb2393fd27f3eba2cab753fa19`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-eight core fixes (the default, and `--fixes-only`): `8010bacb07cc48c78767608e90759f0e5b5ba3d32bd9bca559cd07747ebe4fb8`
- With the core fixes and all five tweaks: `dba077549c3e8d86876db4290f6ab90902d446afd251547e2bbfba28325d42ec`
- With everything, including the three experimental modding extensions: `dbb92d3d90e0071020007dafc84468b7df74b55812a9e6272fadbfac209a1622`
