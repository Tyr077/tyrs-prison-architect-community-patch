# Tyr's Prison Architect Community Patch

Fixes for bugs in Prison Architect 1's own code, delivered as a small
patcher that edits your own copy of the game.

This project does not contain or distribute the game. The patcher only edits the
`Prison Architect64.exe` you already own, keeps a backup, and can put everything
back.

Works with the Steam and GOG "Sunset Update" builds, which are the final version
of the game. Other builds (Epic, older versions) are detected and refused; see
"Unsupported build" below.

## Download

Two kinds of release, the way mod sites do it:

- **Stable** — the normal release, marked *Latest*.
  This is the one to take unless you have a reason not to.
- **Test build** — a pre-release, tagged `-testN`. Has the newest fixes in it,
  but not all of them have been confirmed in-game yet. Take one of these if you want to
  help test, or if it fixes something that is bothering you now.

Both are a single `TyrsPAPatch.exe` on the
[Releases page](https://github.com/Tyr077/tyrs-prison-architect-community-patch/releases);
there is nothing to build. Either way your game file is backed up before
anything is written, and **Revert to original** puts it back at any time.

The fixes listed below are what is in the newest test build. The stable release
may be behind them; each release says what is in it.

## Install

1. Download `TyrsPAPatch.exe` from the latest release.
2. Close Prison Architect.
3. Run `TyrsPAPatch.exe`. It finds the game in your Steam library or
   GOG install (**Browse…** picks another copy), shows which
   fixes are installed, and has an **Apply selection** button. That is it.

Windows SmartScreen will warn the first time because the file is not
code-signed. Click **More info**, then **Run anyway**. Each release lists the
SHA256 of the download so you can check it.

If Steam or GOG Galaxy ever verifies or repairs the game files, it restores the original
executable. Just run the patcher again and click Apply.

The patcher groups everything into **Core fixes**, **Additional fixes** and
**Optional tweaks**. Fixes are on by default, tweaks are off.
Each group is ticked or unticked as a whole, or expanded to pick individual
items, and each line says whether it is currently installed in your game. Your choices
are remembered for next time, and **Apply selection** makes the game match them:
it installs what you ticked and removes what you unticked.

**Revert to original** restores the unpatched game at any time, whatever is
ticked.

## Core fixes

Each entry links to a short page on the fix and whether it has been tested in
game.

- **Shops without prisoners inside.** The shop front can face a hallway and
  prisoners buy from it without being allowed into the shop, so who works in a
  shop and who shops there can be kept apart.
  [Details](docs/shop-front.md)
- **Prisoners near gunfire surrender.** A guard's gunshot makes up to ten
  prisoners within four squares react as if they were the target.
  [Details](docs/gunfire-surrender.md)
- **Muzzle flash, smoke and buckshot.** Assault rifles and SMGs show a muzzle
  flash and the shotgun fires a spread of buckshot with smoke again.
  [Details](docs/weapon-effects.md)
- **Armed guards reload in pavilions.** An armed guard manning a Guard Pavilion
  keeps firing instead of stopping after one shot.
  [Details](docs/pavilion-reload.md)
- **Escape Mode Freefire with per-sector actions.** The warden's Freefire order
  after your gang kills someone now reaches the guards when "Search and Actions
  per sector" is on. [Details](docs/escape-freefire-sectors.md)
- **Intake with route-restricted categories.** A helipad, boat dock or road that
  accepts only some prisoner categories no longer ends with *Your prison is
  closed to new inmates* while cells stand empty. Every category you take still
  needs at least one route that accepts it.
  [Details](docs/intake-route-categories.md)
- **Visitor booths facing up.** Booths work with the prisoners' side at the top,
  not just the bottom. Rotate the booth to face your prisoners while placing
  it.
  [Details](docs/visitor-booth-facing.md)
- **Exercise equipment counts for grading.** Time on gym equipment counts towards
  the Health grade's exercise score, not just jogging laps around the yard.
  [Details](docs/exercise-grading.md)
- **Scripted status effects (mods).** Mods that set status effects from Lua, such
  as Less Lethal Expansion, work again: tazed, sedated and suppressed prisoners
  actually are. Adds a small code section to the executable, removed on revert.
  [Details](docs/lua-status-effects.md)
- **Staff detour around keycard doors.** Staff go through keycard doors instead
  of taking long detours around them.
  [Details](docs/keycard-door-path-cost.md)
- **Prisoner and staff directions saved.** Direction markings survive a save and
  load. First fixed by vojin154, included with their permission.
  [Details](docs/direction-save.md)
- **Visitors and civilians stuck at visitor doors.** Mentors, therapists
  and other visitors no longer wait forever at a single visitor
  door or gate. [Details](docs/visitor-door-access.md)
- **Visitors in every visitation room.** One visitor table or booth that no
  prisoner can be matched with, such as a booth facing an empty Protective
  Custody sector, no longer stops visits in the whole prison, and with several
  visitation rooms every room gets visitors, not only one.
  [Details](docs/visitor-spawn-tables.md)
- **Visitors wasted on prisoners with no family.** A visitor is no longer
  matched with a prisoner who has no family and can never be visited, so
  waiting visitors are no longer used up for nothing.
  [Details](docs/visitor-no-family.md)
- **Released prisoners behind revoked keycard doors.** When a keycard door with
  prisoner access revoked is the only way out, released prisoners call a guard to
  let them out instead of standing still forever.
  [Details](docs/keycard-door-released-prisoners.md)
- **Alert icons with custom sprite-sheet mods.** Alert icons, the bakery oven
  glow, the bounty hunter trike's rider and object pictures in the staff report
  and other panels draw correctly with mods that bring their own `sprites.png`.
  Disable the Alert Icons Partial Fix mod if you use it.
  [Details](docs/alert-icons.md)
- **Gang contraband hand-off (Gangs DLC).** Hand-offs no longer leave gang
  members pacing forever or crooked guards doing nothing.
  [Details](docs/gang-handoff.md)
- **Ranged weapon fire rate.** Assault rifles and SMGs fire automatically
  instead of once every two seconds, and other guns wait 0.7 s between shots
  instead of two seconds, plus the weapon's `RechargeTime` from `materials.txt`.
  [Details](docs/weapon-firerate.md)
- **Disarmed armed guards can fight.** An armed guard who loses its shotgun
  fights with its fists while Freefire is on or it is badly hurt, instead of not
  fighting back, and its fists show like a prisoner's in a brawl.
  [Details](docs/disarmed-armed-guards.md)
- **Hold to fire automatic weapons.** Holding the mouse button keeps assault
  rifles and SMGs firing in Warden Mode and Escape Mode, at zombies too.
  [Details](docs/full-auto-hold.md)
- **Assigned guards blocking solitary and treatment.** Prisoners with a guard
  assigned to them are taken to solitary, treated by doctors and carried to a
  bed when knocked out again.
  [Details](docs/assigned-guard-jobs.md)
- **Emergency orders for Death Row and Visitor Only sectors.** With orders set by
  sector, the Death Row Only button works for Freefire, Lockdown and Roll Call, and
  every sector menu has a Visitor Only button. Before, only ALL Sectors reached
  them. Issues #13 and #14. [Details](docs/death-row-sector-orders.md)
- **Callouts limited only by squad count and money.** Dismissed or knocked-out
  squads, your own armed guards and other callouts with the same units, such as
  those from mods, no longer stop you from calling more. Issue #16.
  [Details](docs/callout-headcount.md)
- **Hand colours that match the character.** Elite ops, doctors, farmers, repairmen,
  plumbers, bounty hunters, spiritual leaders, wardens and others have hands in
  their own skin colour instead of light ones. Issue #15.
  [Details](docs/vanilla-hand-colours.md)
- **Hands drawn behind vests and held items.** Fists show in front of stab vests and
  backpack straps, and hands in front of the item they hold.
  [Details](docs/hand-layers.md)
- **Mods can replace the game's Quick Build rooms (mods).** Rooms in a mod's
  `prefabs.txt` and `prefabs_dlc.txt` replace the game's rooms of the same name.
  Issue #17. [Details](docs/mod-prefabs.md)
- **Bangup by sector lets prisoners out for visits.** Prisoners in a sector under
  Bangup stay in instead of leaving for visits, also after loading a save. Issue
  #13. [Details](docs/sector-bangup.md)
- **Cells in mixed sectors count for who lives there.** In sectors for several
  security levels, Fill Capacity no longer leaves cells empty because they were
  divided evenly between the levels. Issue #9. [Details](docs/mixed-sector-capacity.md)
- **Weather follows a season changed by a mod.** Perfect Storm weather planned for
  the old season is replaced. Issue #11. [Details](docs/season-weather.md)
- **Patrolling guards counted as available.** The top bar's available guards no
  longer include guards, armed guards and dog handlers on patrol, snipers in
  their towers, or the warden's squad in Warden Mode. Issue #7. [Details](docs/available-guards-patrol.md)
- **Reform programs without equipment restart every session.** Flower Therapy and
  Three Strikes keep their students between sessions, so their progress builds up
  and they pass prisoners as other programs do. Issue #5.
  [Details](docs/reform-program-places.md)

## Additional fixes

Fixes for things the game never finished, or that players expect it to do. They
are **on by default**; untick any you don't want in the patcher, or pass
`--fixes-only` on the command line to leave all of them out. None at the moment:
disarmed armed guards and hold to fire are core fixes now.

## Modding extensions

New things for mod authors to use from Lua or data files; they do nothing unless
a mod uses them. They are experimental for now: **off by default**, and they may change
between releases. Turn them all on with the **Modding extensions** box in the
patcher, or pass `--experimental` on the command line.

**Mod authors:** [how to detect and use them](docs/modding-api.md). Mods can also
check which bug fixes and tweaks are installed, for example to leave out their own
workaround for a bug the patch fixes.

- **Status effects on staff and other characters** (experimental). Every
  character gets the `StatusEffects` table that only prisoners had, so a mod
  can set and read effects on a guard. Most effects change nothing in what
  staff do. [Details](docs/status-effects-entities.md)
- **Weapon effects for mod weapons** (experimental). A `materials.txt` key,
  `Tyrs.WeaponEffects`, gives a mod's guns a muzzle flash, smoke, buckshot, a
  burst sound or automatic fire, like the vanilla ones.
  [Details](docs/weapon-effects-key.md)
- **Hand colours for characters** (experimental). A `materials.txt` block,
  `HandColours`, sets the hand colour of any character type per sprite variant,
  so mod characters and redrawn staff get hands that match their sprites.
  [Details](docs/hand-colours.md)

## Optional tweaks

Balance changes rather than bug fixes, so they are **off by default**. Tick them
in the patcher, or pass `--tweaks` on the command line to turn all of them on.
[Details](docs/tweaks.md)

- **No reoffending fine (Second Chances).** Removes the flat $5,000 charge when a
  released prisoner reoffends.
- **No returning prisoners (Second Chances).** Intake always generates new
  prisoners instead of bringing back reoffenders with all their old reputations.
- **Staff death morale penalty fades.** The morale penalty for staff deaths
  shrinks by one death per in-game day; the death count itself is unchanged.
- **Armed guard warnings ignore overall staff morale.** With Staff Needs on, an
  armed guard's chance to shout a warning before attacking no longer scales with
  the prison's overall staff morale. A guard whose own needs are neglected still
  attacks without warning. Listed as a fix in the 1.10.0 test build.
- **Protective Custody prisoners work and attend programs in shared sectors.**
  Protective Custody prisoners take jobs and go to classes in Shared sectors and
  in Custom sectors that include Protective Custody, not only in Protective
  Custody Only sectors.
- **Strict Eat, Shower and Yard regimes.** Prisoners stay in the canteen, shower
  or yard for the whole regime, as in the 2018 version. Issue #6.

## Known issues

Not fixed yet. These happen with or without the patch.

- **Injured prisoners wander without a cell when there is no doctor.** A prisoner
  who needs healing, with no doctor to treat them, can end up without a cell and
  wander the prison, even at night.

## Unsupported build

The patcher checks the game file before touching anything. If it says
"Unsupported game build", it will not change your game. Click **Copy file
hash** and open an issue with the hash and where you bought the game. If enough
people have that build it can be supported.

## Reporting other bugs

Fixes are considered for reproducible bugs in the game's code. Please include a save file that shows the bug, what you expected to happen, and
what happens instead.

## For the technically inclined

- `patches/*.patch.json` are the actual patches: file offsets, the bytes
  expected there, and the replacement bytes. The patcher embeds these. An edit
  may also carry `superseded`, the bytes earlier releases wrote at that site, so
  a game file patched by an older version is recognised and rewritten instead of
  being rejected as an unknown build.
- `patches/gog/*.patch.json` are the same patches for the GOG executable. The
  patcher picks the set that matches your game file.
- A patch marked `withdrawn` is never offered or installed, and the patcher
  removes it from any game file an earlier release left it in.
- A patch marked `experimental` is a modding extension that is off by default.
- `TyrsPAPatch.exe` also accepts `--status`, `--apply` (installs the core and
  additional fixes and stable modding extensions; add `--fixes-only` to leave all
  but the core fixes out, `--tweaks` to add the optional tweaks, `--experimental` to add
  the experimental modding extensions) and `--revert`. It is a windowed program, so a console does
  not wait for it; scripts should use `Start-Process -Wait`.
- Patches that need new code use a small section appended to the executable;
  see `docs/code-section.md`.
- Build the patcher with `dotnet build -c Release` in `patcher/`. It targets
  .NET Framework 4.8, which is already part of Windows 10 and 11.

## Credits

- **Ozoneraxi** (All-in-One patch and its bug tracker): the findings behind the
  fire rate, pavilion, shop, exercise, intake, visitor booth and several weapon
  fixes.
- **BurpBurp** and **Ozoneraxi** (Less Lethal Expansion): the scripts the
  scripted status effects fix was built and checked against.
- **Ozoneraxi** and **Deskius** (Alert Icons Partial Fix), with wackypanda and
  Quin_BNK: their work pointed at the alert icon bug.
- **vojin154** (pa_fix_direction_serialization) fixed the lost directions
  first and gave their blessing for the fix to be included here. Their DLL and
  this patch are compatible, but you only need one.

## Licence

MIT. See `LICENSE`.
