<!-- yowanda-polish:start -->
<div align="center">

# 🎮 Ashes of Flesh: Boncvatra 🎮

### Ashes of Flesh: Boncvatra - Narrative Action RPG Unity Scripts

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=17&duration=2800&pause=900&color=8957E5&center=true&vCenter=true&width=720&lines=Ashes+of+Flesh%3A+Boncvatra+-+Narrative+Action+RPG+Unity+Scripts;Game+%C2%B7+C%23;Built+by+%40yowanda" alt="Project typing banner" />

<br/>

![Stack: C#](https://img.shields.io/badge/Stack-C%23-8957e5?style=for-the-badge&logo=csharp&logoColor=white) ![Type: Game](https://img.shields.io/badge/Type-Game-24292f?style=for-the-badge) [![Stars](https://img.shields.io/github/stars/yowanda/math-basic?style=for-the-badge&color=8957e5)](https://github.com/yowanda/math-basic/stargazers) [![Last commit](https://img.shields.io/github/last-commit/yowanda/math-basic?style=for-the-badge&color=8957e5)](https://github.com/yowanda/math-basic/commits)

</div>

---

## ✨ At a glance

| | |
|---|---|
| **Project** | `math-basic` |
| **Category** | 🎮 Game |
| **Primary stack** | C# |
| **Visibility** | Public |

<details>
<summary><b>About this repository</b></summary>

Part of [@yowanda](https://github.com/yowanda)'s game portfolio. The original project documentation is preserved below.

</details>

---

<!-- yowanda-polish:end -->
A Narrative Action RPG built with Unity featuring a unique memory-as-progression mechanic.

## Game Concept

You are "The Wanderer" - a being of bone and ash seeking to reclaim humanity. Your memories define who you are, but they come at a cost. Every memory you keep... is a memory you must sacrifice.

### Core Themes
- 🎭 **Identity** - What makes us human?
- 💭 **Memory** - What do we keep, what do we lose?
- ❤️ **Connection** - Bonds with others shape our ending

## Features

### Memory System
- Limited memory capacity forces meaningful choices
- Memories affect combat abilities, story branches, and endings
- Four tiers: Fragile, Enduring, Defining, Scar

### Humanity Transformation
- Four stages: Skeleton → Flesh → Blood → Human
- Visual progression as you gain humanity
- Stat bonuses increase with each stage

### Combat
- Third-person action combat
- Lock-on targeting system
- Dodge-focused gameplay
- Bone, Blood, Soul skill trees

### 4 Ending Types
- **Home** - Return to humanity, live among people
- **Continuance** - Continue the journey
- **Echo** - Leave a lasting legacy
- **Ash** - Fade away

## Vertical Slice

Currently implementing MQ-01 to MQ-03 (20-30 minutes playable content).

### Scene Segments
1. **Awakening Ruins** (3-5 min) - Movement tutorial
2. **First Combat** (5 min) - Combat tutorial vs Ash Crawler
3. **Village Outskirts** (5 min) - Stealth/escape sequence
4. **Protect Survivor** (5-8 min) - Combat with narrative objective
5. **First Voice** (2-4 min) - First memory unlock and humanity gain

## Project Structure

```
Assets/_Boncvatra/
├── Scripts/
│   ├── Core/Enums.cs
│   ├── Data/GameState.cs
│   ├── Combat/
│   │   ├── HealthComponent.cs
│   │   ├── HitboxHurtbox.cs
│   │   └── Projectile.cs
│   ├── Player/PlayerController.cs
│   ├── Systems/
│   │   ├── Memory/MemoryManager.cs
│   │   ├── Humanity/HumanityManager.cs
│   │   ├── Soul/SoulManager.cs
│   │   ├── Bond/BondManager.cs
│   │   ├── Quest/QuestManager.cs
│   │   └── Dialogue/DialogueManager.cs
│   ├── Enemies/AshCrawlerAI.cs
│   ├── Save/SaveManager.cs
│   └── UI/
│       ├── HUDScript.cs
│       └── MobileControls.cs
├── ScriptableObjects/
│   ├── Memories/
│   ├── Skills/
│   ├── Enemies/
│   ├── Quests/
│   └── Dialogue/
├── Scenes/
│   ├── VS_01_AwakeningRuins.unity
│   ├── VS_02_VillageOutskirts.unity
│   ├── Sandbox_Combat.unity
│   └── Sandbox_MemoryUI.unity
└── Prefabs/
```

## Tech Stack

- **Engine**: Unity 2022.3 LTS
- **Language**: C# (.NET 4.x)
- **Target Platform**: Android (iOS later)
- **Input System**: Unity Input System
- **UI**: TextMeshPro

## Getting Started

### Prerequisites
- Unity 2022.3 LTS or newer
- Unity ID account
- Android Build Support module

### Setup
1. Clone the repository
2. Open in Unity Hub
3. Wait for packages to import
4. Open `Scenes/VS_01_AwakeningRuins.unity`
5. Build and run on device

### Import to Existing Project
1. Copy `Assets/_Boncvatra/` to your Unity project's Assets folder
2. All scripts and ScriptableObjects will be available

## Development Status

- [ ] Project setup ✅
- [ ] Core data systems ✅
- [ ] Player controller ✅
- [ ] Combat system ✅
- [ ] Memory system ✅
- [ ] Humanity system ✅
- [ ] Quest system ✅
- [ ] Dialogue system ✅
- [ ] Save system ✅
- [ ] Enemy AI ✅
- [ ] Mobile UI controls ⏳
- [ ] Scene assembly ⏳
- [x] Vertical slice playtest 🔲

## Team

- **Game Designer**: Boncvatra
- **Developer**: AI-assisted development

## License

All rights reserved. This project is for portfolio purposes.

---

*"Tolong... ada yang bisa mendengar..."*

---

<div align="center">

Built and maintained by [@yowanda](https://github.com/yowanda) · [Back to top](#readme)

<img src="https://capsule-render.vercel.app/api?type=waving&color=2f81f7&height=70&section=footer" alt="" />

</div>
