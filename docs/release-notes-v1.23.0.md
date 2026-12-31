Test build. Everything in 1.22.0 test build 1, with one new fix for emergency callouts. For Steam and GOG. Download the new `TyrsPAPatch.exe`, run it, click **Apply selection**. Your choices are kept, and a game patched with an older version is brought up to date.

## New in 1.23.0

- **Callouts limited only by squad count and money.** You can call another squad whenever the number on the callout is below its maximum and you can pay for it. Issue #16. These no longer stop you:
  - a dismissed squad that is still on the map, walking or knocked out,
  - other callouts with the same units, such as SWAT teams or air and boat riot police from mods,
  - armed guards you hired yourself, which kept Armed Police from coming.

## Tested in game for this build

- **Vanilla callouts:** riot police, paramedics and Armed Police can be called again as soon as their squads are dismissed. Calls over the maximum number of squads are still refused.
- **Mods:** with Ozone's SWAT Teams, Ozone's Personal Callouts Lite and Extra Callouts, every riot, elite ops, armed police, soldier and paramedic callout came while the others were at their maximum. Without the fix most were refused.
- A game patched with 1.5.0, 1.18.0, 1.19.0, 1.20.1, 1.21.0 or 1.22.0 (1.21.0 or 1.22.0 on GOG) upgrades to the same file as a fresh install, and every combination reverts to the original.

## Please test

- Callouts from the toolbar in your own prison, with and without callout mods.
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

- `TyrsPAPatch.exe`: `32bbd158c5bbf7eb2cb8ac4306ef3703f8096b4a15b966ec8d6e00c9266cb02a`

Steam `Prison Architect64.exe`:

- Original: `cc460fc435f2af4b1165f32cadde62b7943890ec8c9b2994e9f120830b2de1d9`
- With the twenty-five core fixes (the default, and `--fixes-only`): `55b60a7812cc842fb17df5f1dcefeac6f11aa9e97f52b2dd970b719934d301b1`
- With the core fixes and all five tweaks: `02748016bf8992b1656ca70fbbf57ffa97c75f731f5e94342bb9d76c3a9bc040`
- With everything, including the three experimental modding extensions: `048ed8436989fd33e1cf9c1ec830ca7032c7140ffcad29e54153cca079074e9d`

GOG `Prison Architect64.exe`:

- Original: `05d744daf2d7decb8518e9a3bdf7884c2018e1b14ce150f57154495338f177d0`
- With the twenty-five core fixes (the default, and `--fixes-only`): `00c8013585072fd429e9c060de46f6bf6c7a06768ff767ba7faf10584b85cf36`
- With the core fixes and all five tweaks: `ff63ea88d62560daebf86d75dfed2d3649c86aae3b21c8ec8a0a46a93a774b52`
- With everything, including the three experimental modding extensions: `1dad8065582be270b083b3db1fb7392fa7e206007073e8ee09a21f060999f5c1`
