# Emergency orders for Death Row and Visitor Only sectors

Patch: `patches/death-row-sector-orders.patch.json`.

## What you'll notice

With emergency orders set by sector:

- **Death Row Only** works for Freefire, Lockdown and Roll Call. Before, the
  button did nothing there and only **ALL Sectors** reached Death Row.
- **Visitor Only** is a new button in every order's sector menu: Freefire, Tunnel
  Search, Shakedown, Lockdown, Bangup, Roll Call and Narcotic Search. Before,
  these sectors could only be reached with **ALL Sectors**.

## What changes

- The game looks up each of the two sectors' own setting instead of the one
  behind the **ALL Sectors** button. Other sectors are not affected.
- A search of **ALL Sectors** now includes Visitor Only sectors.
- The choice is saved with the prison.
- The Custom Schedule window for searches is not changed.

## Status

- **Death Row:** Freefire tested in game. Lockdown, Freefire and Roll Call were
  also tested in all sectors by Ozoneraxi, with no problems found. Bangup works
  differently, see [Bangup by sector](sector-bangup.md).
- **Visitor Only:** every menu tested in game, with the new button, **ALL
  Sectors** and **Stop ALL**. With only Visitor Only chosen, armed guards there
  were on Freefire, a janitor could not open a door there during Lockdown, and
  Shakedown and Narcotic Search searched a prisoner there. What Roll Call, Bangup
  and Tunnel Search do there has not been tested. Multiplayer is not tested.
