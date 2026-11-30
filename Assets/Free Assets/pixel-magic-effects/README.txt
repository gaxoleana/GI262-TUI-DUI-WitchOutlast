Pixel Magic Effects
22 animated pixel spell effects in 3 sizes, with colour variants.

CONTENTS
effects/<name>/<name>_<colour>_<size>.png    one sheet per colour and size, transparent background
effects/<name>/<name>_<colour>_<size>.json   frame size, frame count, fps, loop, pivot, frame rects
effects/<name>/palette.png                   one row per colour, one pixel per colour, same column
                                             means the same shade in every row
effects/<name>/preview.gif                   every colour at 64 px, 3x scale
effects.json                                 list of all effects with sizes, colours and fps
LICENSE.txt                                  what you can and cannot do with the files

EFFECTS (loop = repeats seamlessly, once = play once and remove)
loop  fire_bolt, frost_shard, lightning_arc, magic_trail (projectiles, drawn travelling right)
loop  arcane_orb, charge_up, shield_bubble, buff_aura, debuff, poison_cloud, summon_circle
once  fire_impact, frost_impact, elemental_hit (7 element colours), mana_burst, lightning_strike,
      heal_sparkle, teleport, holy_beam, shadow_tendril, wind_slash, earth_spike

SHEET LAYOUT
Each sheet is one row of square frames, left to right from frame 0. Sizes are 32, 48 and 64 px.
Every size is drawn at that size, so a 32 px effect is not a shrunk 64 px one.
Frame counts run from 8 to 16. Read the exact count and fps from the JSON next to each sheet.
"pivot" is the point to place on your target: the centre for most effects, the bottom centre
for ground effects (buff_aura, debuff, heal_sparkle, teleport, holy_beam, lightning_strike,
shadow_tendril, earth_spike). One-shot effects list their anticipation, peak and dissipation
frames under "phases", so you can sync damage to the peak.

PROJECTILES
fire_bolt, frost_shard, lightning_arc and magic_trail face right. Flip the sprite to go left,
or rotate it for other angles. Play the matching impact when the projectile lands:
fire_bolt -> fire_impact, frost_shard -> frost_impact, anything else -> elemental_hit.

RECOLOURING
All colours of one effect use the same pixels. To make your own colour, swap the colours of
one row of palette.png for your own in the same order (a palette swap shader or a find and
replace in any editor both work).

SCALING
Scale by whole numbers (2x, 3x, 4x) with nearest-neighbour filtering.
In Godot set texture filter to Nearest; in Unity set Filter Mode to Point and
Compression to None; in GameMaker turn off texture interpolation.
