# Ashes of Flesh: Boncvatra - Implementation README

## Overview
This is a Narrative Action RPG built with Unity targeting Android (iOS later). The core hook is **Memory as progression and ending logic**.

## Vertical Slice Goal (MQ-01 to MQ-03)
The first production target is a playable 20-30 minute vertical slice from awakening to First Voice.

### Segments:
| Segment | Duration | Main Objective | Systems Tested |
|---------|----------|----------------|----------------|
| Awakening Ruins | 3-5 min | Move, interact, exit ruins | Movement, camera, interaction |
| First Combat | 5 min | Defeat Ash Crawler | Lock-on, dodge, light attack, Bone Spear |
| Village Outskirts | 5 min | Avoid villagers | Stealth/escape, NPC fear reaction |
| Protect Survivor | 5-8 min | Fight small threat for someone else | Combat with narrative objective |
| First Voice | 2-4 min | Unlock voice and Humanity trigger | Cutscene trigger, memory reward, bond update |

### Acceptance Criteria:
- Player can move, dodge, attack, cast Bone Spear, and lock-on without confusion
- Skeleton form feels fragile, strange, and not heroic
- NPC fear reaction is clear without long exposition
- The First Voice moment triggers a Memory reward and Humanity event
- Tester remembers Hearth and the word 'Tolong' after the session
- Tester wants to continue after 20-30 minutes

## Implementation Tasks

### Task 01: Project Setup ✅
- Unity folder structure created
- README_IMPLEMENTATION.md created

### Task 02: Core Data
- Enums: MemoryCategory, MemoryTier, HumanityStage, SoulState, BondState, SkillPath, EndingType, QuestState
- GameState serializable class
- No compile errors

### Task 03: Player Controller
- Third-person movement with virtual joystick support
- Camera follow with adjustable sensitivity
- Dodge roll with stamina/focus cost
- Light attack, heavy attack, skill button, lock-on
- Basic hit reaction and invulnerability frames

### Task 04: Combat System
- HealthComponent, DamageInfo, Hitbox/Hurtbox
- Damage test works

### Task 05: Skills
- SkillData ScriptableObject
- Bone Spear prototype (ranged projectile)

### Task 06: Enemy AI
- Ash Crawler with basic detection and attack
- Enemy telegraphs must be obvious

### Task 07: Memory System
- MemoryData ScriptableObject
- MemoryManager with capacity, add, replace
- Sample memories: First Voice, Rain Shelter, Empty Chair

### Task 08: Memory Replacement UI
- Capacity-based replacement screen
- Pause game, show comparison, resume

### Task 09: Humanity System
- HumanityManager
- Stage transitions: Skeleton → Flesh → Blood → Human

### Task 10: Quest System
- QuestManager
- MQ-01 to MQ-03 data

### Task 11: Dialogue System
- DialogueNode system
- Hearth First Voice dialogue

### Task 12: Save/Load
- SaveData serializable class
- 3 manual save slots + 1 autosave
- State persists across restart

### Task 13: Vertical Slice Assembly
- VS_01_AwakeningRuins.unity
- VS_02_VillageOutskirts.unity
- Scenes playable from start to First Voice

## Folder Structure
```
Assets/_Boncvatra/
├── Scenes/
│   ├── VS_01_AwakeningRuins.unity
│   ├── VS_02_VillageOutskirts.unity
│   ├── Sandbox_Combat.unity
│   └── Sandbox_MemoryUI.unity
├── Scripts/
│   ├── Core/           # Constants, utilities
│   ├── Player/         # Player controller, animations
│   ├── Combat/         # Health, damage, hitboxes
│   ├── Systems/        # Memory, Humanity, Soul, Bond, Quest, Dialogue
│   ├── UI/             # User interface scripts
│   ├── Enemies/        # Enemy AI
│   ├── Bosses/         # Boss controllers
│   ├── Save/           # Save/Load system
│   └── Data/           # Data containers
├── ScriptableObjects/  # Memory, Skills, Enemies, Quests, Dialogue data
├── Prefabs/            # Player, Enemies, NPCs, UI, VFX
├── Art/Placeholder/    # Placeholder art assets
├── Audio/Placeholder/  # Placeholder audio assets
└── Docs/               # Documentation
```

## Core Data Enums
- `MemoryCategory`: Personal, Relationship, Journey, Identity
- `MemoryTier`: Fragile, Enduring, Defining, Scar
- `HumanityStage`: Skeleton, Flesh, Blood, Human
- `SoulState`: Uncertain, Searching, Understanding, Acceptance
- `BondState`: Stranger, Familiar, Trusted, Precious, Irreplaceable
- `SkillPath`: Bone, Blood, Soul
- `EndingType`: Home, Continuance, Echo, Ash
- `QuestState`: Locked, Active, Completed, Failed

## Key Rules
1. Do NOT build open world map
2. Do NOT build gacha economy
3. Do NOT build party system
4. Do NOT build loot rarity as main progression
5. Do NOT build romance route mechanics
6. Do NOT build multiple playable characters
7. Placeholder assets first; gameplay validation comes before final art
8. Every system gets its own folder
9. ScriptableObject data must live under ScriptableObjects

## References
- Full blueprint: `/workspace/Boncvatra_Unity_Execution_Blueprint_Minimax.txt`
