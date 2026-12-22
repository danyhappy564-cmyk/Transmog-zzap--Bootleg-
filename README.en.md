<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** szszss (Transmog) · IcyClawz (Custom Interactions, source kept by IgorEisberg)
- **Original Repository:** EFT.Transmog · SPT-ClientMods (CustomInteractions)
- **Original Link:** https://github.com/szszss/EFT.Transmog · https://github.com/IgorEisberg/SPT-ClientMods
- **License:** Transmog: MIT · Custom Interactions: University of Illinois/NCSA ([THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md))
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Transmog

A client mod that changes only the **look** of your gear. Armor class and stats stay those of the gear you really wear. There is no server part.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (v1)](https://github.com/danyhappy564-cmyk/Transmog-zzap--Bootleg-/releases/tag/v1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/Transmog-zzap--Bootleg-/tree/refs/heads/4.1).

Original: [szszss/EFT.Transmog](https://github.com/szszss/EFT.Transmog) (MIT). The right-click menu is IcyClawz's Custom Interactions, built into this mod, so it does not have to be installed separately.

## How to use

1. Right-click an item in your inventory or stash and hover **Transmog**.
2. Pick an entry from the submenu.

| Entry | What it does |
|---|---|
| Set as PMC … | That slot looks like this item |
| Hide PMC … | That slot is not shown |
| Reset PMC … | Back to the gear you really wear |

An armored rig gets the entries of both slots. Supported slots: armor, vest, backpack, eyewear, face cover, headwear, headset and armband.

The new look appears in the main menu, on the character screen, in the profile picture and on your own body in raid, shadow included. Other players and bots are not touched.

## Settings (F12 → Transmog)

| Setting | Default | Meaning |
|---|---|---|
| Show Scav in transmog menu | Off | Adds the Scav entries to the menu |
| Show original equipment for Scav in the lobby | Off | The Scav on the raid preparation screens wears its real gear |
| Affect ingame player entity | On | Also changes your own body in raid. A change made during a raid takes effect in the next one |

Your choices are saved in `BepInEx/config/net.hakugyokurou.Transmog.cfg`.

## Installation

1. Download `Transmog-<version>.zip` from the releases and extract it into the game folder. You should end up with `BepInEx/plugins/Transmog/Transmog.dll`.
2. Delete any older `Transmog.dll` kept somewhere else. The mod must not be present twice.

If something goes wrong, please include `BepInEx/LogOutput.log`.

## Build

```
dotnet build Transmog.csproj -c Release
```

The result is `release/Transmog-<version>.zip`.

## License

Transmog is MIT, Custom Interactions is University of Illinois/NCSA. Full texts: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
