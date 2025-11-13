# 🎮 Quick Reference Guide

## 📋 Quick Checklist

### Before Starting
- [ ] Open project in Unity 6
- [ ] Check that all scripts compiled without errors
- [ ] Open Game Setup menu: `Game Setup → Quick Setup Guide`

### Scene Setup (for each level)
- [ ] Create Ground (Plane, scale 5x5)
- [ ] Create Walls (4 cubes around perimeter)
- [ ] Create Player (Capsule, tag "Player", add scripts)
- [ ] Create 5-10 Coins (Cylinder, tag "Coin", scale 1,0.1,1)
- [ ] Create Portal (Cube, scale 2,4,0.5)
- [ ] Create GameManager (empty GameObject)
- [ ] Create UI Canvas with TextMeshPro text
- [ ] Setup Main Camera with CameraFollow

### Essential Tags
- `Player` - for player character
- `Coin` - for collectible coins
- `MainCamera` - for camera (auto-created)

## 🎯 Script Parameters

### PlayerMovement.cs
```
moveSpeed: 5f      // How fast player moves
jumpHeight: 8f     // Jump power
gravity: 20f       // Gravity strength
```

### Coin.cs
```
rotationSpeed: 100f    // Rotation speed
pickupSound: AudioClip // Sound effect (optional)
```

### Portal.cs
```
sceneToLoad: "Level_02"  // Target scene name
rotationSpeed: 50f       // Visual rotation
portalSound: AudioClip   // Sound effect (optional)
```

### GameManager.cs
```
coinCounterText: TextMeshProUGUI  // UI text reference
```

### CameraFollow.cs
```
target: Transform         // Player transform
offset: (0, 5, -10)      // Camera position offset
smoothSpeed: 10f         // Follow smoothness
lookAtTarget: true       // Always look at player
```

## 🔧 Common Tasks

### Create a Coin Prefab
1. GameObject → 3D Object → Cylinder
2. Name: "Coin", Tag: "Coin"
3. Transform: Rotation (0,0,90), Scale (1,0.1,1)
4. Add SphereCollider, set Is Trigger ✓
5. Add Coin script
6. Add yellow Material
7. Drag to Assets/Prefabs folder

### Setup Player
1. GameObject → 3D Object → Capsule
2. Name: "Player", Tag: "Player"
3. Position: (0, 1, 0)
4. Add Component: Character Controller
5. Add Component: PlayerMovement script

### Setup Portal
1. GameObject → 3D Object → Cube
2. Name: "Portal"
3. Transform: Scale (2, 4, 0.5)
4. BoxCollider: Is Trigger ✓
5. Add Portal script
6. Set "Scene To Load" in Inspector

### Setup GameManager + UI
1. Create empty GameObject → "GameManager"
2. Add GameManager script
3. GameObject → UI → Canvas
4. GameObject → UI → Text - TextMeshPro
5. Position text in top-left corner
6. Drag text to GameManager's "Coin Counter Text" field

### Setup Camera
1. Select Main Camera
2. Add CameraFollow script
3. Drag Player to "Target" field
4. Set Offset: (0, 5, -10)

## 🎨 Quick Material Setup

### Coin Material (Gold)
```
Albedo: RGB(255, 220, 0)
Metallic: 1.0
Smoothness: 0.8
Emission: RGB(255, 200, 0) intensity 0.3
```

### Portal Material (Blue)
```
Albedo: RGB(100, 100, 255)
Metallic: 0.5
Smoothness: 0.9
Emission: RGB(150, 150, 255) intensity 1.0
```

### Player Material (Cyan)
```
Albedo: RGB(0, 200, 255)
Metallic: 0.3
Smoothness: 0.6
```

## 🐛 Troubleshooting

| Problem | Solution |
|---------|----------|
| Coins don't collect | Check "Player" tag, check Is Trigger on coin |
| Portal doesn't work | Check scene name, add scenes to Build Settings |
| UI doesn't update | Link text to GameManager, check "Coin" tags |
| Player falls through | Add Collider to Ground |
| Camera doesn't follow | Link Player to Camera's target field |

## ⌨️ Keyboard Shortcuts (Unity)

| Action | Shortcut |
|--------|----------|
| Play/Stop | Ctrl+P |
| Pause | Ctrl+Shift+P |
| Frame Selected | F |
| Hand Tool | Q |
| Move Tool | W |
| Rotate Tool | E |
| Scale Tool | R |
| Duplicate | Ctrl+D |
| Delete | Delete |

## 📦 Build Settings

1. File → Build Settings
2. Add Open Scenes
3. Switch to Level_01
4. Click "Add Open Scenes"
5. Switch to Level_02
6. Click "Add Open Scenes"
7. Ensure Level_01 is at index 0

## 🎮 Testing Checklist

- [ ] Player moves smoothly
- [ ] Player can jump
- [ ] Coins rotate
- [ ] Coins disappear when collected
- [ ] UI updates correctly
- [ ] Portal transports to next level
- [ ] Can return to previous level
- [ ] No errors in Console

## 📁 Project Folders

```
Assets/
├── Scenes/          - All game levels
├── Scripts/         - All C# scripts
├── Prefabs/         - Reusable objects
├── Materials/       - Visual materials
└── Audio/          - Sound effects
```

## 🔗 Quick Links

- [Full Setup Guide](SETUP_INSTRUCTIONS.md)
- [Russian Documentation](README_RU.md)
- [Development Tips](DEVELOPMENT_TIPS.md)
- [Changelog](CHANGELOG.md)

## 💡 Pro Tips

1. Always save scenes: Ctrl+S
2. Create prefabs for reusable objects
3. Test frequently (press Play often)
4. Check Console for errors (Window → General → Console)
5. Use "Game Setup → Quick Setup Guide" menu for help
6. Keep hierarchy organized (use empty GameObjects as folders)

---

**Need more help? Check SETUP_INSTRUCTIONS.md for detailed guide!**
