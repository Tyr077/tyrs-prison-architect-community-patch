# Emergency orders for Death Row sectors

Patch: `patches/death-row-sector-orders.patch.json`.

## What you'll notice

With emergency orders set by sector, choosing **Death Row Only** for Freefire,
Lockdown or Roll Call did nothing there. Only **ALL Sectors** reached
Death Row. With the fix the Death Row button works like the other sectors'
buttons.

## What changes

The game now looks up Death Row's own setting instead of the one behind the
**ALL Sectors** button. Other sectors are not affected.

## Status

Freefire tested in game: with only Death Row chosen, an armed guard in a Death
Row sector was not on Freefire without the fix and was with it. **ALL Sectors**
still works, and choosing another sector does not affect Death Row. Lockdown,
Freefire and Roll Call were also tested in all sectors by Ozoneraxi, with no
problems found. Bangup works differently and is not changed.
