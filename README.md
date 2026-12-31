# RandomCharacter

Adds a Randomize button and body-shape sliders to Valheim's new-character screen.

![The new-character panel with RandomCharacter's rows](https://raw.githubusercontent.com/ctogle/ValheimRandomCharacter/master/screenshots/panel.png)

## Features
- **Randomize** rolls body type, hair, beard, skin and hair colour, body shape, and an Old Norse name. About 1,300 attested names, many from [Nordic Names](https://www.nordicnames.de); some rolls combine parts of two real names, and some add a patronymic.
- **Body shape** sliders: height, build, belly, shoulders, legs and head. Randomize also sets chest, arms, arm and leg girth, and neck.
- The **<** and **>** buttons step back and forward through the characters you've rolled. Randomizing after stepping back drops the ones ahead.
- Uncheck **Body shape** for a vanilla character: the sliders are disabled, Randomize leaves the body alone, and no shape is saved.
- Shape is visual only. Your collider, camera and movement are unchanged.

## Multiplayer
Your shape is saved with your character and shown to other players who have the mod. Players without it see you at normal proportions. The server doesn't need it.

## Console
- `rc_shape`: print your shape. `rc_shape Height=0.96;Legs=0.85` sets values, and `rc_shape reset` returns to normal.
- `rc_equip [1-7] [keep]` and `rc_goto [1-7]` are test-play cheats (devcommands): a random loadout for a biome tier, and a teleport to that biome.

## Install
Install with a mod manager, or put `RandomCharacter.dll` in `BepInEx/plugins`.
