# 🎮 Coin Collector - 3D Platformer Game

A classic 3D platformer "collect-a-thon" game built with Unity 6.

![Unity](https://img.shields.io/badge/Unity-6000.2.12f1-black?logo=unity)
![Platform](https://img.shields.io/badge/Platform-PC-blue)
![Language](https://img.shields.io/badge/Language-C%23-purple)

> **🚀 NEW TO THIS PROJECT?** Start here: **[START_HERE.md](START_HERE.md)**  
> **📚 LOOKING FOR SOMETHING?** Check: **[INDEX.md](INDEX.md)**

## 🎯 Game Description

**Goal:** Collect all coins across two levels and travel between them using portals.

**Genre:** 3rd-person 3D Platformer  
**Engine:** Unity 6 (6000.2.12f1)  
**Platform:** PC (Windows/macOS)

## 🚀 Quick Start

### For Russian Speakers
📖 **[Полная русская документация →](README_RU.md)**

### Setup Instructions
1. Open project in Unity 6
2. Follow detailed instructions in [SETUP_INSTRUCTIONS.md](SETUP_INSTRUCTIONS.md)
3. Create game objects in Unity Editor according to the guide
4. Press Play!

## 📂 Project Structure

```
Assets/
├── Scenes/           # Game levels
│   ├── Level_01.unity
│   └── Level_02.unity
├── Scripts/          # Game logic
│   ├── PlayerMovement.cs
│   ├── Coin.cs
│   ├── Portal.cs
│   ├── GameManager.cs
│   ├── CameraFollow.cs
│   └── Editor/
│       └── GameSetupHelper.cs
├── Prefabs/          # Reusable game objects
├── Materials/        # Visual materials
└── Audio/           # Sound effects
```

## 🎮 Controls

| Action | Keys |
|--------|------|
| Move | WASD / Arrow Keys |
| Jump | Space |
| Pause | ESC (default) |

## ✨ Features

- ✅ Character movement with CharacterController
- ✅ Collectible coins with rotation animation
- ✅ Portal system for level transitions
- ✅ UI with coin counter
- ✅ Camera follow system
- ✅ Game state management
- ✅ Two playable levels
- ✅ Editor helper tools

## 🛠️ Technical Details

### Core Components

**Player**
- Movement with WASD/Arrows
- Jump with Space
- Uses CharacterController for physics

**Coins**
- Rotate around Y-axis
- Collected on player contact
- Updates game state

**Portals**
- Transport between levels
- Configurable target scene
- Visual rotation effect

**GameManager**
- Tracks collected coins
- Updates UI
- Detects level completion

## 📝 Documentation

- 📖 [Russian Documentation](README_RU.md) - Полная документация на русском
- 🔧 [Setup Instructions](SETUP_INSTRUCTIONS.md) - Detailed setup guide
- 💡 [Development Tips](DEVELOPMENT_TIPS.md) - Tips and best practices

## 🧪 Testing

Before playing, ensure:
- [x] Scripts are created
- [ ] Objects are set up in scenes (follow SETUP_INSTRUCTIONS.md)
- [ ] Tags "Player" and "Coin" are configured
- [ ] Both scenes are added to Build Settings
- [ ] UI is connected to GameManager

## 📋 Requirements

- Unity 6000.2.12f1 or higher
- TextMeshPro (auto-imported)
- Universal Render Pipeline (URP) - pre-configured
- Input System - pre-configured

## 🎨 Credits

This project is created for educational purposes.

## 📄 License

Educational/Open Source

---

**Happy Gaming! 🎮✨**

---

## 🌐 Language Options

- 🇬🇧 [English](README.md) (this file)
- 🇷🇺 [Русский](README_RU.md) (Russian documentation)
