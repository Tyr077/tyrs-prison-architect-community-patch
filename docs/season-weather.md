# Weather follows a season changed by a mod

Patch: `patches/season-weather.patch.json`. Issue #11.

## What you'll notice

Only with Perfect Storm weather, and only when a mod changes the season, such as
Season Changer.

The game plans its weather ahead. When a mod changes the season, weather and
calamities planned for the old season are now replaced straight away. Before,
they still happened, so a heatwave carried on in winter, and an endless summer
had autumn weather at the start of each week.

Without such a mod the planned weather is not touched. Basic weather, without
Perfect Storm, is not changed.

## For mod authors

Set `World.StartingSeason`. Nothing else is needed.

## Status

Tested in game with the Season Changer mod: an endless summer kept summer
weather past the end of the week, and changing summer to winter ended a
heatwave.
