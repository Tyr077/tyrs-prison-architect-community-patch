# Callouts limited only by squad count and money

Patch: `patches/callout-headcount.patch.json`.

## What you'll notice

You can call another squad whenever the number on the callout is below its
maximum and you can pay for it. Once you dismiss a squad you can call a new one,
even if the old one is still on the map, knocked out or dead.

Before, a callout could be refused while it showed 0/3:

- a dismissed squad had not left the map yet, or was knocked out,
- another callout with the same units was out, which often happened with callouts
  added by mods,
- you had armed guards of your own, which stopped Armed Police from coming.

## What changes

The game no longer counts the units and vehicles already on the map before a
callout. The callout's maximum number of squads (`MaxNumber` in
`materials.txt`) and its cost still apply. A squad counts until you dismiss it
or all its members are dead.

## Status

Tested in game with riot police, paramedics and Armed Police, and with every
road, air and boat callout of riot guards, elite ops, armed police, soldiers and
paramedics from these mods:

- Ozone's SWAT Teams
- Ozone's Personal Callouts Lite
- Extra Callouts [Island Bound/Perfect Storm/Undead]
