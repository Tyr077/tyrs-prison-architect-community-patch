# Cells in mixed sectors count for who lives there

Patch: `patches/mixed-sector-capacity.patch.json`. Issue #9.

## What you'll notice

In a Custom sector for several security levels:

- Occupied cells count for the level of the prisoner in them. Only the free
  cells are divided evenly between the levels. Before, all cells were divided
  evenly, whoever lived there.
- **Fill Capacity** no longer stops for one level while cells it may use are
  empty. The cells still add up to the same total, so it does not bring in more
  prisoners than there are cells. With intake set to one level only, filling
  the last cells can take a few days.
- Staff and visitors allowed in the sector no longer take a share of the cells.

With 20 cells for Max and SuperMax and 18 Max prisoners in them, the game now
counts 19 cells for Max and 1 for SuperMax, not 10 and 10.

`World.Capacity` in Lua gives the same numbers.

## Status

Tested in game in a player's prison with 172 cells for Min and Med, and intake
set to Med only. After 50 Min prisoners left, no Med prisoners arrived in two
days without the fix. With it, 29 arrived at the next intake.
