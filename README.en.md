<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

# Transmog (SPT 4.1 port) — Transmog-zzap--Bootleg-

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

**Original Works:**

1. **szszss** — Transmog
   - Repository: [szszss/EFT.Transmog](https://github.com/szszss/EFT.Transmog)
   - License: MIT
2. **IcyClawz** — Custom Interactions (source repository: IgorEisberg)
   - Repository: [IgorEisberg/SPT-ClientMods](https://github.com/IgorEisberg/SPT-ClientMods) (CustomInteractions)
   - Link: https://hub.sp-tarkov.com/files/file/1278-custom-interactions/
   - License: University of Illinois/NCSA Open Source License (full text: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md))

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (3 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

## What it is

Changes **only the appearance of PMC/Scav equipment** (stats/protection stay the same). Right-click an inventory item → **Transmog** menu →
choose an option such as "Set as PMC Armor" to show that item on your character in the main menu, Tab menu, and raids. Hide and Reset are also available.
Supported slots: body armor, rigs, backpacks, eyewear, face covers, helmets, headsets, armbands.

## Installation

1. Place it at `BepInEx\plugins\Transmog\Transmog.dll` under the game folder (e.g. `E:\SPT 4.1`).
2. **Remove the old 4.0 Transmog.dll** (same mod ID; do not keep both).
3. Original Custom Interactions is **not required** (embedded in this dll). Designed to avoid conflicts if other mods use it separately.
4. Configure with F12 BepInEx Configuration Manager → Transmog (`BepInEx\config\net.hakugyokurou.Transmog.cfg`). Enable *Show Scav in transmog menu* to use it for Scavs too.

## Build

```
copy LocalSettings.props.example LocalSettings.props   (SptRoot 를 본인 SPT 경로로)
dotnet build Transmog.csproj -c Release
```
Output: `bin\Release\Transmog.dll` → automatically copies to the game folder if present, plus `release\Transmog-<버전>.zip`.

## Changes from 4.0 → 4.1 (for readers familiar with the code)

| 4.0 | 4.1 |
|---|---|
| Custom Interactions + Prepatch (modified `DynamicInteractionClass`) | Embedded. `DynamicContextInteraction` is already public, so no patcher needed. Submenus implemented directly through a `CreateDynamicContextButton` prefix + `SetSubInteractions` |
| `LastPlayerStateClass` | `PlayerVisualRepresentation` |
| `ItemFactoryClass` / `NotificationManagerClass` | `ItemFactory` / `NotificationManager` |
| `GClass3380.smethod_2` (equipment cloning) | `ItemExtensions.CloneItemInternal(…, SameIdGenerator.Instance, skipInvisibleContent: true)` |
| `HideoutPlayerOwner.method_34` | `HideSkinsForGym` |
| `TacticalClothingView`'s `profile_1` | `_emptyProfile` (inferred from declaration order, not the actual `_profile`) |
| `MatchMakerSideSelectionScreen`'s `profile_1` | `_savageProfile` (4.1 assigns `_profile` first) |
| `ClientAppUtils.GetMainApp()` (spt-common) | `Singleton<ClientApplication<IEftSession>>.Instance` (removed spt-common dependency) |
| `ISession` | `IEftSession` |

## Please check in game (unverified)

1. Right-click an inventory item: does Transmog appear, and do its Set as / Hide / Reset submenus open?
2. After applying, do the main-menu/Tab characters change? Does the in-raid model follow *Affect ingame player entity*?
3. Is transmog **not** applied on Peacekeeper/Ragman clothing-store screens (normal clothing previews)?
4. Does matchmaking (side selection) avoid freezing, and does the Scav display option work?
5. Does hiding a backpack during hideout gym exercise avoid freezing?

If there is a problem, send `BepInEx\LogOutput.log` first.

