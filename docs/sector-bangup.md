# Bangup by sector lets prisoners out for visits

Patch: `patches/sector-bangup.patch.json`.

## What you'll notice

With emergency orders set by sector, **Bangup** now holds until you stop it:

- Prisoners under Bangup are not called out for visits, and a visit under way
  ends when the order is given. Before, they left for visits as usual.
- The order still holds after loading a save. Before, the button was lit but
  nobody was kept in.
- It also covers prisoners who arrive or move into the sector later.

Prisoners in other sectors still get visits. Bangup for the whole prison already
worked this way for visits.

## Status

Tested in game in a player's prison with visits under way: with Bangup for all
sectors there were up to 6 visits at once without the fix and none with it.
After loading a save with the order on, none of 267 prisoners were under Bangup
without the fix and all 268 were with it. With Bangup for Death Row only, other
prisoners still got visits, and stopping the order released everyone.

Not tested separately: prisoners who arrive or move in while the order is on.
