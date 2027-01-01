# Mods can replace the game's Quick Build rooms

Patch: `patches/mod-prefabs.patch.json`.

## What you'll notice

Quick Build rooms changed by a mod show up in the game. Before, the game's own
version of a room always replaced the mod's.

## For mod authors

- A room in your `data/prefabs.txt` or `data/prefabs_dlc.txt` replaces the
  game's room with the same `Name`. Use the file the game has that room in.
- Without the fix, rooms from the game's `prefabs.txt` could only be replaced
  through a `prefabs_dlc.txt`, and rooms from its `prefabs_dlc.txt` not at all.
  Mods that use that way keep working.
- When several mods change the same room in the same file, the highest in the
  mod list wins.
- Check for it with `TyrsPatch.Has("mod-prefabs")`.

## Status

Tested in game with two test mods that change the same rooms, and with Ozone's
Fixes & Qol All-In-One: its version of the padded intermediate cell is now used,
and its other three rooms still are.
