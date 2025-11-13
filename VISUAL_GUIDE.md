# 🎨 Visual Setup Guide

## 📐 Scene Layout Diagram

### Level_01 Top View
```
    North Wall
    ═══════════════════════════
    ║                         ║
W   ║   C1    C2    C3       ║   E
a   ║                         ║   a
l   ║      P (Start)          ║   s
l   ║                         ║   t
    ║   C4         C5    [P] ║   
    ║                         ║   W
    ║                         ║   a
    ║                         ║   l
    ║                         ║   l
    ═══════════════════════════
    South Wall

Legend:
P  = Player (starting position)
C1-C5 = Coins
[P] = Portal (to Level_02)
```

### Level_02 Top View
```
    North Wall
    ═══════════════════════════
    ║                         ║
W   ║  [P]    ╔══╗           ║   E
a   ║         ║C6║           ║   a
l   ║         ╚══╝           ║   s
l   ║   C7  C8    P          ║   t
    ║                         ║   
    ║   C9    ╔══╗  C10      ║   W
    ║         ║C11║          ║   a
    ║         ╚══╝           ║   l
    ║                         ║   l
    ═══════════════════════════
    South Wall

Legend:
P   = Player (starting position)
C6-C11 = Coins
╔══╗ = Platform (elevated)
[P] = Portal (back to Level_01)
```

## 🎮 Player Setup

```
Player (Capsule)
├── Transform
│   ├── Position: (0, 1, 0)
│   ├── Rotation: (0, 0, 0)
│   └── Scale: (1, 1, 1)
│
├── Capsule Collider (auto)
│   ├── Radius: 0.5
│   └── Height: 2
│
├── Character Controller
│   ├── Center: (0, 0, 0)
│   ├── Radius: 0.5
│   ├── Height: 2
│   ├── Slope Limit: 45
│   └── Step Offset: 0.3
│
└── PlayerMovement (Script)
    ├── Move Speed: 5
    ├── Jump Height: 8
    └── Gravity: 20

Tag: "Player"
```

## 🪙 Coin Setup

```
Coin (Cylinder)
├── Transform
│   ├── Position: (X, 1, Z)  ← Y always 1
│   ├── Rotation: (0, 0, 90) ← Rotated to lay flat
│   └── Scale: (1, 0.1, 1)   ← Thin like a coin
│
├── Sphere Collider
│   ├── Radius: 1
│   └── Is Trigger: ✓ (MUST BE CHECKED!)
│
├── Coin (Script)
│   ├── Rotation Speed: 100
│   └── Pickup Sound: [optional]
│
└── Material: Gold/Yellow

Tag: "Coin"
```

### Coin Visual (Side View)
```
Before rotation:        After rotation (0, 0, 90):
    ╔═╗                      ═══════
    ║ ║                      Coin
    ║ ║                      ═══════
    ╚═╝                    (Flat on ground)
```

## 🌀 Portal Setup

```
Portal (Cube)
├── Transform
│   ├── Position: (20, 2, 0)  ← Adjust as needed
│   ├── Rotation: (0, 0, 0)
│   └── Scale: (2, 4, 0.5)    ← Tall and thin
│
├── Box Collider
│   ├── Size: (1, 1, 1)
│   └── Is Trigger: ✓ (MUST BE CHECKED!)
│
├── Portal (Script)
│   ├── Scene To Load: "Level_02"
│   ├── Rotation Speed: 50
│   └── Portal Sound: [optional]
│
└── Material: Blue/Purple with Emission

Tag: Untagged (default)
```

### Portal Visual (Front View)
```
     ╔══════╗
     ║      ║
     ║      ║
     ║ 🌀   ║  ← Glowing, rotating
     ║      ║
     ║      ║
     ╚══════╝
   ═══════════ (Ground)
```

## 📹 Camera Setup

```
Main Camera
├── Transform
│   ├── Position: (0, 5, -10)
│   ├── Rotation: (calculated by script)
│   └── Scale: (1, 1, 1)
│
├── Camera (Component)
│   ├── Field of View: 60
│   ├── Clipping Planes:
│   │   ├── Near: 0.3
│   │   └── Far: 1000
│   └── Depth: -1
│
├── Audio Listener (auto)
│
└── CameraFollow (Script)
    ├── Target: [Player Transform]
    ├── Offset: (0, 5, -10)
    ├── Smooth Speed: 10
    └── Look At Target: ✓

Tag: "MainCamera"
```

### Camera View Diagram
```
Side View:
         📹 Camera
          ╱
         ╱
        ╱
       ╱
      ●────────→ Player
    ═════════════ Ground
    
Offset: (0, 5, -10)
- 0 units left/right
- 5 units up
- 10 units back
```

## 🎨 UI Setup

```
Canvas
├── Canvas (Component)
│   ├── Render Mode: Screen Space - Overlay
│   └── Canvas Scaler
│       ├── UI Scale Mode: Scale With Screen Size
│       └── Reference Resolution: (1920, 1080)
│
└── CoinCounterText (TextMeshPro)
    ├── RectTransform
    │   ├── Anchor: Top-Left
    │   ├── Position X: 100
    │   ├── Position Y: -50
    │   ├── Width: 400
    │   └── Height: 100
    │
    └── TextMeshProUGUI
        ├── Text: "Монеты: 0 / 0"
        ├── Font Size: 36
        ├── Color: White
        ├── Alignment: Left, Top
        └── Overflow: Overflow
```

### UI Visual
```
┌─────────────────────────────────┐
│ Монеты: 3 / 5                  │  ← Top-Left corner
│                                 │
│                                 │
│            GAME VIEW            │
│                                 │
│                                 │
│                                 │
└─────────────────────────────────┘
```

## 🎯 GameManager Setup

```
GameManager (Empty GameObject)
├── Transform (default at origin)
│
└── GameManager (Script)
    └── Coin Counter Text: [CoinCounterText from Canvas]
```

## 🌍 Ground Setup

```
Ground (Plane)
├── Transform
│   ├── Position: (0, 0, 0)
│   ├── Rotation: (0, 0, 0)
│   └── Scale: (5, 1, 5)  ← Creates 50x50 unit surface
│
├── Mesh Collider (auto)
│   └── Convex: ✗
│
└── Material: Green/Grass

Tag: Untagged
```

### Ground Size Reference
```
Scale (1, 1, 1) = 10x10 units
Scale (5, 1, 5) = 50x50 units ← Recommended

Top View:
   0   10   20   30   40   50
   ┌─────────────────────────┐
 0 │                         │
10 │                         │
20 │        Ground           │
30 │        50x50            │
40 │                         │
50 └─────────────────────────┘
```

## 🧱 Wall Setup

```
North Wall
├── Position: (0, 2.5, 25)
├── Scale: (50, 5, 1)
└── Material: Grey/Stone

South Wall
├── Position: (0, 2.5, -25)
├── Scale: (50, 5, 1)
└── Material: Grey/Stone

East Wall
├── Position: (25, 2.5, 0)
├── Scale: (1, 5, 50)
└── Material: Grey/Stone

West Wall
├── Position: (-25, 2.5, 0)
├── Scale: (1, 5, 50)
└── Material: Grey/Stone
```

### Wall Layout (3D View)
```
              North Wall (50 wide)
              ═════════════════════
              ║                   ║
    West Wall ║                   ║ East Wall
    (50 long) ║     Ground        ║ (50 long)
              ║                   ║
              ║                   ║
              ═════════════════════
              South Wall (50 wide)

All walls: 5 units tall
```

## 🎨 Material Color Reference

### Coin Material
```
Color Picker:
  ╔════╗
  ║ 🟡 ║  RGB: (255, 220, 0)
  ╚════╝  Hex: #FFDC00

Settings:
- Metallic: 1.0 (slider all the way right)
- Smoothness: 0.8
- Emission: ✓ Enabled
  - Color: (255, 200, 0)
  - Intensity: 0.3
```

### Portal Material
```
Color Picker:
  ╔════╗
  ║ 🔵 ║  RGB: (100, 100, 255)
  ╚════╝  Hex: #6464FF

Settings:
- Metallic: 0.5
- Smoothness: 0.9
- Emission: ✓ Enabled
  - Color: (150, 150, 255)
  - Intensity: 1.0
```

### Player Material
```
Color Picker:
  ╔════╗
  ║ 🔷 ║  RGB: (0, 200, 255)
  ╚════╝  Hex: #00C8FF

Settings:
- Metallic: 0.3
- Smoothness: 0.6
```

### Ground Material
```
Color Picker:
  ╔════╗
  ║ 🟢 ║  RGB: (100, 150, 100)
  ╚════╝  Hex: #649664

Settings:
- Metallic: 0.0
- Smoothness: 0.3
```

## 🎬 Animation Preview

### Coin Rotation
```
Frame 1:  ═══════    Frame 2:  ═════╱═    Frame 3:  ════║════
          Coin                Coin              Coin
          
Rotates continuously around Y-axis at 100°/second
```

### Portal Effect
```
Frame 1:     Frame 2:     Frame 3:     Frame 4:
  ╔══╗        ╔══╗        ╔══╗        ╔══╗
  ║ ◉║        ║◉ ║        ║ ◉║        ║◉ ║
  ╚══╝        ╚══╝        ╚══╝        ╚══╝
  
Rotates slowly + glows with emission
```

## 📏 Measurement Reference

### Unity Units
```
1 Unit = 1 Meter (approximately)

Player Capsule:
- Radius: 0.5 units (1 unit diameter)
- Height: 2 units (about 6 feet tall)

Coin:
- Diameter: 2 units (scale 1,0.1,1)
- Thickness: 0.2 units (very thin)

Portal:
- Width: 2 units
- Height: 4 units (twice player height)
- Depth: 0.5 units (thin doorway)

Ground:
- 50x50 units (50 meters square)

Jump Height: 8 units upward
```

## 🎯 Object Placement Tips

### Coin Placement
```
Good spacing:
●      ●      ●
   ●      ●
      ●

5-10 units apart
Height: Always Y = 1

Bad spacing:
●●● ●● ●●●●

Too clustered!
```

### Portal Placement
```
Good:
  [Portal] ← Far from start
     
     ● Coins in between
     
  P ← Player start

Bad:
  [Portal] ← Too close!
  P ← Player can exit immediately
```

## 🔧 Inspector Checklist

### Player ✓
- [ ] Tag: "Player"
- [ ] Has CharacterController
- [ ] Has PlayerMovement script
- [ ] Position Y = 1 (not 0)

### Coin ✓
- [ ] Tag: "Coin"
- [ ] Has Collider with Is Trigger ✓
- [ ] Has Coin script
- [ ] Rotation (0, 0, 90)
- [ ] Scale (1, 0.1, 1)
- [ ] Position Y = 1

### Portal ✓
- [ ] Has Collider with Is Trigger ✓
- [ ] Has Portal script
- [ ] Scene To Load is filled in
- [ ] Scale (2, 4, 0.5)

### Camera ✓
- [ ] Tag: "MainCamera"
- [ ] Has CameraFollow script
- [ ] Target is set to Player
- [ ] Offset set to (0, 5, -10)

### GameManager ✓
- [ ] Has GameManager script
- [ ] Coin Counter Text is assigned

## 🎮 Testing Positions

### Level_01 Suggested Coin Positions
```
Coin 1: (5, 1, 5)
Coin 2: (10, 1, -5)
Coin 3: (-5, 1, 10)
Coin 4: (-10, 1, -5)
Coin 5: (0, 1, 15)
Coin 6: (15, 1, 0)
Coin 7: (-15, 1, 8)
Coin 8: (8, 1, -12)
```

### Level_01 Portal Position
```
Portal: (20, 2, 0)
(Far right side of level)
```

### Level_02 Suggested Changes
```
- Move coins to different positions
- Add elevated platforms at Y = 2 or Y = 3
- Place some coins on platforms
- Move portal to left side: (-20, 2, 0)
```

---

**Visual guide complete! Follow diagrams for easy setup. ✨**
