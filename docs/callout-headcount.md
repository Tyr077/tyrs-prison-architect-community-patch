# Callouts blocked by knocked-out units and hired guards

Patch: `patches/callout-headcount.patch.json`.

## What you'll notice

- **Knocked-out units.** When riot guards were knocked out, you could not call
  replacements even after dismissing their squads. Now you can. Dismiss a
  knocked-out squad first: until then it still counts as one of the callout's
  squads.
- **Armed Police.** Armed guards you hired yourself could stop Armed Police from
  coming, even with no squad on the map. Now they don't.

## What changes

Before a callout the game counts the units of that type already on the map. It
now counts only those that arrived by callout and are not knocked out. Before,
it counted every living one, including your own staff.

A dismissed squad that is still walking out counts as before. The optional tweak
[Callouts limited only by squad count and money](tweaks.md) removes that check
too.

## Status

Tested in game on Steam and GOG. With three riot squads dismissed and knocked
out, another call was refused without the fix and accepted with it. With six
hired armed guards and no squad on the map, Armed Police were refused without
the fix and came with it. Elite ops use the same check and have not been tested
separately.
