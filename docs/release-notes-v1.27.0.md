Test build. Everything in 1.26.0 test build 1, with two new fixes and one new optional tweak. For Steam and GOG. Download the new `TyrsPAPatch.exe`, run it, click **Apply selection**. Your choices are kept, and a game patched with an older version is brought up to date.

## New in 1.27.0

- **Cells in mixed sectors.** In a Custom sector for several security levels, occupied cells now count for the prisoners living in them, and only the free cells are divided between the levels. Fill Capacity no longer stops for one level while cells it may use are empty. Issue #9.
- **Weather follows a season changed by a mod.** With Perfect Storm weather, weather and calamities planned for the old season are replaced, for example with the Season Changer mod. Issue #11.
- **New tweak: strict Eat, Shower and Yard.** Prisoners stay in the canteen, shower or yard for the whole regime, as in the 2018 version. Off unless you tick it. Issue #6.

## Tested in game for this build

- **Mixed sectors:** a player's prison with 172 cells for Min and Med, intake set to Med only. With 51 cells empty, nobody arrived at the next intake without the fix and 29 prisoners arrived with it, and there were never more prisoners than cells.
- **Weather:** with the Season Changer mod, an endless summer kept summer weather past the end of the week, and changing summer to winter ended a heatwave. Without a season change the planned weather stayed the same.
- **Strict regimes:** a player's prison, one day with and without the tweak. Far more prisoners were in the right room, most of all during Yard.
- A game patched with 1.5.0, 1.18.0, 1.19.0, 1.20.1 or 1.21.0 to 1.26.0 (1.21.0 to 1.26.0 on GOG) upgrades to the same file as a fresh install, and every combination reverts to the original.

## Please test

- **Strict regimes over several days:** needs, trouble and work in your own prison. Only short runs were tested.
- Fill Capacity with your own mixed sectors.
- Season mods with Perfect Storm. Basic weather is not changed.
- **GOG players:** your own prison with the fixes on, with and without DLC.

## Install

1. Download `TyrsPAPatch.exe` and close Prison Architect.
2. Run it, tick what you want, click **Apply selection**. SmartScreen warns once because the file is not code-signed: **More info**, then **Run anyway**.

If Steam or GOG Galaxy verifies or repairs the game files, run the patcher again. **Revert to original** undoes everything at any time. The patcher works on the final version of the game only; if you have the 2018 beta branch selected in Steam, switch back first.

## Credits

- **Ozoneraxi** (AIO bug tracker and All-in-One mod) for the findings behind many of the fixes.
- **BurpBurp** and **Ozoneraxi** (Less Lethal Expansion), **Ozoneraxi** (AIO, fire rate), **vojin154** (pa_fix_direction_serialization), **Deskius**, wackypanda and Quin_BNK (Alert Icons Partial Fix), for the earlier fixes.

## Checksums (SHA-256)

- `TyrsPAPatch.exe`: `ad4957f99ccaa07589916201469bdc3a32ec60e544ee0fe687abdf80cf231bd9`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the thirty-one core fixes (the default, and `--fixes-only`): `8c56a7636d046d00b770a55b204ce33d5cf1dcd648cf2dfcffbd722cbeaf9a41`
- With the core fixes and all six tweaks: `e329620b505ef765791248a44b2d13d8ce471267fb4730f72e3ed8dbbed3d690`
- With everything, including the three experimental modding extensions: `55db3cda03f2be9ea812456fa54b012584cbd974a770e23e5aae3aa160cdaa49`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the thirty-one core fixes (the default, and `--fixes-only`): `1c30241641b731abcb734e32d0c455adafebc9071d14945ff1496a1384901303`
- With the core fixes and all six tweaks: `a0a2e41558d2dae72c813675a4e81c216b61ac509c385e2be8a81633992fc452`
- With everything, including the three experimental modding extensions: `76125c92b0c04265b1355b279c69087183dd5e22f2c53a47e098fe3363a1fa37`
