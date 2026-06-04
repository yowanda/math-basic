# Boncvatra - Asset Import Guide

## Batch 1 - Reference Assets (PNG Spritesheets)

### Asset Categories

#### Characters
- `CH001_Wanderer_Portraits.png` - Main character portraits (skeleton → human stages)
- `CH002_Hearth.png` - NPC helper character
- `CH003_Returned.png` - Another playthrough-able character concept
- `CH005_Fool.png` - Mysterious character

#### Enemies
- `EN001_AshCrawler.png` - Basic enemy (used in VS tutorial)
- `EN002_WildHound.png` - Fast-moving enemy
- `EN004_HollowStalker.png` - Stealth enemy
- `EN006_EchoShade.png` - Shadow enemy variant

#### Bosses
- `BOSS002_BurnedHunter.png` - Boss concept
- `BOSS003_NamelessReturned.png` - Major boss
- `BOSS004_Keeper.png` - Final boss concept

#### Weapons
- `WP002_BloodBlade.png` - Blood skill tree weapon
- `WP003_HunterWeaponSet.png` - Hunter-style weapons

#### VFX
- `VFX001_BoneSpear.png` - Bone Spear skill visual
- `VFX004_HumanityTransform.png` - Transformation effect
- `VFX005_KeeperUltimate.png` - Boss ultimate skill

#### UI
- `UI001_MainMenu.png` - Main menu background
- `UI002_MemoryJournal.png` - Memory journal UI
- `UI003_BondJournal.png` - Character relationships UI
- `UI006_QuestJournal.png` - Quest tracker UI

#### Environments
- `ENV001_EmberHollow.png` - Tutorial area concept art

---

## Next Steps

### Import into Unity
1. Select all PNG files in Unity
2. Set Texture Type = Sprite (2D and UI)
3. Slice spritesheets if needed
4. Assign to material references

### Create Prefabs
Use `Scripts/Art/PlaceholderPrefabs.cs` as base for prefab configuration.

### Create 3D Models
These PNGs are placeholders. Final models should match these designs.

---

## Batch 2 Coming Soon
- Additional character portraits
- Environment tilesets
- Animation sprite sheets
- Audio files
