<div align="center">

# Maxwell the Cat

Maxwell the Cat for SPT 5.0.0.

![Version](https://img.shields.io/badge/version-1.1.0-orange?style=flat)
![SPT](https://img.shields.io/badge/SPT-5.0.0-blue?style=flat)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green?style=flat)

[Features](#features) · [Install](#install) · [The Quest](#the-quest) · [Configuration](#configuration) · [Build](#build-from-source)


</div>

---

## Features

- **New quest, "Nine Lives"**: Therapist found a stray cat behind the clinic and needs supplies to treat, feed and house him.
- **Maxwell in your hideout**: once the quest is done he sits on the bench of your shooting range. He is not an item: you cannot lose, sell or move him.
- **Pet him**: look at him and press the interaction key. He starts tipping from side to side on the beat of his song. Interact again and he stops.

---

## Install

Extract `MaxwellCat.zip` into your SPT game folder:

```
<game folder>/
├── BepInEx/plugins/MaxwellCat/
│   ├── MaxwellCat.dll
│   └── maxwellcat.bundle
└── SPT_Runtime/user/mods/MaxwellCat/
    ├── MaxwellCat.dll
    └── db/
        ├── maxwell_quest.json
        └── maxwell_quest.jpg
```

The server part adds the quest; the client part shows Maxwell in the hideout. You need both.

---

## The Quest

| | |
|---|---|
| Trader | **Therapist** |
| Requirement | Level 20 |
| Reward | 38,000 EXP, +0.08 Therapist standing and Maxwell |

Hand over:

| Item | Amount | Found in raid |
|---|---|---|
| Cat figurine | 2 | Yes |
| Pack of milk | 5 | Yes |
| Can of sprats | 4 | Yes |
| Can of humpback salmon | 4 | Yes |
| Can of pacific saury | 4 | Yes |
| LEDX Skin Transilluminator | 1 | Yes |
| Ophthalmoscope | 1 | Yes |
| Medical tools | 2 | Yes |
| Pile of meds | 3 | Yes |
| Bottle of saline solution | 3 | Yes |
| Disposable syringe | 5 | Yes |
| Fleece fabric | 4 | Yes |
| Ripstop fabric | 2 | Yes |
| BEAR Buddy plush toy | 1 | Yes |
| Golden neck chain | 2 | Yes |
| Roubles | 500,000 | No |

The amounts are in `SPT_Runtime/user/mods/MaxwellCat/db/maxwell_quest.json` (`value` and `onlyFoundInRaid` of each condition). Change the numbers if you like, but keep every `id`: profiles store them.

Maxwell shows up the next time you are in the hideout after completing the quest. Your shooting range has to be built.

---

## Configuration

All settings are in the `F12` menu.

**Music**

| Setting | Default | Description |
|---|---|---|
| Volume | `0.6` | Volume of the song |
| Loop | `true` | Keep the song looping until you interact again. Off: he stops when the song ends |
| Use game mixer | `true` | Play through the game's audio mixer, following the game volume |

**Dance**

| Setting | Default | Description |
|---|---|---|
| BPM | `134` | Beats per minute of the song |
| Beat offset | `0` | Seconds to shift the dance if it lands early or late against the song |
| Sway angle | `16` | How far he tips to each side, in degrees |
| Sway snap | `0.4` | `0` is a smooth sway; higher values make him linger on each side and switch faster |
| Squash | `0.06` | How much he flattens when settling on each side |

**Placement**

| Setting | Default | Description |
|---|---|---|
| Position offset | `0, 0, 0` | Nudges Maxwell from his default spot, in meters |
| Rotation offset | `0` | Turns him around, in degrees |
| Scale | `1` | Size multiplier |

**Debug**

| Setting | Default | Description |
|---|---|---|
| Force unlock | `false` | Show Maxwell without finishing the quest |
| Override position | `false` | Use the position and rotation below instead of the default spot |
| Override position value | `0, 0, 0` | Absolute position in the hideout |
| Override rotation value | `0` | Absolute rotation, in degrees |

---

## Build from Source

**Requirements:** .NET 10 SDK and an SPT 5.0.0 install to test on. The client packages come from the SP-Tushonka feed set in `nuget.config`.

```sh
dotnet build MaxwellCat.sln -c Release
```

The server project builds the client first and creates `MaxwellCat.zip` in the solution folder.

> Both projects point at `D:\Jogos\SPT5` and copy their build output into that install for testing. Pass `-p:SptGameDir=<your SPT folder>` to use another one. Close the SPT server and the game before building, or the copy fails because the DLLs are in use.

### Project Structure

```
MaxwellCat/
├── MaxwellCat.sln
├── nuget.config                    package feeds
├── Server/                         .NET 10 server mod
│   ├── Mod.cs                      mod metadata
│   ├── MaxwellQuestLoader.cs       registers the quest, its texts and its image
│   └── db/
│       ├── maxwell_quest.json      quest definition and locales (en, po)
│       └── maxwell_quest.jpg       quest image
└── Client/                         BepInEx plugin (.NET 10, IL2CPP)
    ├── Plugin.cs                   F12 settings
    ├── MaxwellSpawner.cs           shows Maxwell when the quest is done
    ├── MaxwellPlacement.cs         his spot for each shooting range level
    ├── MaxwellCat.cs               interaction, dance and music
    ├── MaxwellBundle.cs            loads the bundle and switches its materials to the game's shaders
    ├── Patches/
    │   └── HideoutPatches.cs       hideout load, interaction menu, hideout exit
    └── Assets/maxwellcat.bundle    Maxwell prefab: mesh, materials, collider and song (Unity 6000.5.7f1)
```

---

## Credits

- **Model and textures:** ["Maxwell the cat (Dingus)"](https://sketchfab.com/3d-models/maxwell-the-cat-dingus-2ca7f3c1957847d6a145fc35de9046b0) by bean (alwayshasbean), licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Scaled, rotated and packed into the mod's asset bundle; the textures are unchanged. These assets retain their CC BY attribution; the mod's MIT license covers the code.

---

## Resources

| Resource | URL |
|---|---|
| SPT Server C# | https://github.com/SP-Tushonka/server-csharp |
| Server Mod Examples | https://github.com/SP-Tushonka/server-mod-examples |
| SPT Wiki — Modding Resources | https://wiki.sp-tushonka.com/en/modding/Modding_Resources |
| SPT Scaffold | https://github.com/viniHNS/spt-scaffold |
