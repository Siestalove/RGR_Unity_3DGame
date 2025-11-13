# 🏗️ Code Structure Documentation

## Overview

This document describes the architecture and code organization of the Coin Collector game.

## 📐 Architecture Pattern

The project follows a simple **Component-Based Architecture** using Unity's GameObject-Component system.

### Design Principles
- **Single Responsibility**: Each script handles one specific task
- **Loose Coupling**: Components communicate through Unity's built-in systems
- **Easy to Extend**: New features can be added without modifying existing code

## 🧩 Core Components

### 1. PlayerMovement.cs

**Purpose:** Handles player character movement and physics

**Dependencies:**
- `CharacterController` component (Unity built-in)
- Unity Input System

**Public API:**
```csharp
public float moveSpeed = 5f;      // Movement speed
public float jumpHeight = 8f;     // Jump force
public float gravity = 20f;       // Gravity multiplier
```

**Key Methods:**
- `HandleMovement()` - Processes input and calculates movement
- `HandleJump()` - Manages jump logic and grounded checks
- `ApplyGravity()` - Applies gravity when airborne

**Communication:**
- **Input:** Reads from Input.GetAxis("Horizontal"/"Vertical")
- **Output:** Moves CharacterController via `Move()`

**Design Notes:**
- Uses `CharacterController` instead of Rigidbody for simpler collision handling
- Gravity is manually applied (required by CharacterController)
- Movement is relative to world space (not camera-relative)

---

### 2. Coin.cs

**Purpose:** Manages collectible coin behavior

**Dependencies:**
- `Collider` component with `isTrigger = true`
- `GameManager` (found at runtime)

**Public API:**
```csharp
public float rotationSpeed = 100f;     // Visual rotation speed
public AudioClip pickupSound;          // Optional sound effect
```

**Key Methods:**
- `Update()` - Rotates coin around Y-axis
- `OnTriggerEnter()` - Detects collision with player

**Communication:**
- **Input:** Collision events from Unity physics
- **Output:** Calls `GameManager.AddCoin()`

**Design Notes:**
- Uses `FindObjectOfType<GameManager>()` to locate manager (cached would be more performant)
- Self-destructs after collection
- Tag-based detection ("Player" tag required)

**Potential Improvements:**
```csharp
// Cache GameManager reference
private GameManager gameManager;

void Start()
{
    gameManager = FindObjectOfType<GameManager>();
}
```

---

### 3. Portal.cs

**Purpose:** Handles level transitions

**Dependencies:**
- `BoxCollider` with `isTrigger = true`
- Unity's `SceneManager`

**Public API:**
```csharp
public string sceneToLoad;             // Target scene name
public float rotationSpeed = 50f;      // Visual effect
public AudioClip portalSound;          // Optional sound
```

**Key Methods:**
- `Update()` - Visual rotation effect
- `OnTriggerEnter()` - Initiates scene transition

**Communication:**
- **Input:** Collision with player
- **Output:** `SceneManager.LoadScene()`

**Design Notes:**
- Validates scene name before loading
- Tag-based detection ("Player" tag)
- Synchronous scene loading (could use async for loading screen)

**Potential Improvements:**
```csharp
// Async loading with progress bar
IEnumerator LoadSceneAsync(string sceneName)
{
    AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
    while (!operation.isDone)
    {
        float progress = operation.progress;
        // Update loading bar UI
        yield return null;
    }
}
```

---

### 4. GameManager.cs

**Purpose:** Manages game state and UI

**Dependencies:**
- TextMeshPro (`TMPro` namespace)
- All coins in scene (found via tag)

**Public API:**
```csharp
public TextMeshProUGUI coinCounterText;   // UI reference

// Methods
public void AddCoin()                      // Call when coin collected
```

**Private State:**
```csharp
private int coinsCollected = 0;           // Current score
private int totalCoinsInLevel;            // Total coins in scene
```

**Key Methods:**
- `Start()` - Counts total coins in scene
- `AddCoin()` - Increments counter and checks win condition
- `UpdateUI()` - Refreshes UI text
- `OnLevelComplete()` - Handles victory state

**Communication:**
- **Input:** Calls from `Coin.cs` via `AddCoin()`
- **Output:** Updates UI, logs to console

**Design Notes:**
- Singleton pattern could be used but not necessary for single-scene games
- Uses `FindGameObjectsWithTag()` which isn't performant (but fine for small games)
- Win condition is simple (all coins collected)

**Potential Improvements:**
```csharp
// Singleton pattern
public static GameManager Instance { get; private set; }

void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    else
    {
        Destroy(gameObject);
    }
}
```

---

### 5. CameraFollow.cs

**Purpose:** 3rd-person camera system

**Dependencies:**
- Transform of player character

**Public API:**
```csharp
public Transform target;              // Player to follow
public Vector3 offset = (0, 5, -10); // Camera offset
public float smoothSpeed = 10f;       // Interpolation speed
public bool lookAtTarget = true;      // Auto-aim at player
```

**Key Methods:**
- `LateUpdate()` - Updates camera position (after player movement)

**Communication:**
- **Input:** Reads player's transform position
- **Output:** Updates own transform

**Design Notes:**
- Uses `LateUpdate()` to ensure smooth following (runs after Update)
- `Vector3.Lerp()` for smooth movement
- Offset is world-space relative to player

**Potential Improvements:**
```csharp
// Collision detection to avoid walls
RaycastHit hit;
if (Physics.Linecast(target.position, desiredPosition, out hit))
{
    desiredPosition = hit.point;
}
```

---

### 6. GameSetupHelper.cs (Editor Only)

**Purpose:** Unity Editor extension for quick setup

**Dependencies:**
- UnityEditor namespace (Editor-only)

**Features:**
- Quick object creation buttons
- Tag and scene validation
- Documentation links

**Design Notes:**
- Only compiled in Editor (`#if UNITY_EDITOR`)
- Uses `EditorWindow` for custom UI
- Helper methods create GameObjects programmatically

---

## 🔄 Data Flow

```
Player Input
    ↓
PlayerMovement.cs (moves player)
    ↓
CharacterController (physics)
    ↓
Collision Detection
    ↓
Coin.OnTriggerEnter() OR Portal.OnTriggerEnter()
    ↓
GameManager.AddCoin() OR SceneManager.LoadScene()
    ↓
UI Update OR Scene Transition
```

## 📦 Object Hierarchy

```
Scene
├── Main Camera
│   └── CameraFollow.cs
├── Directional Light
├── Ground (Plane)
├── Walls (Cubes) x4
├── Player (Capsule)
│   ├── CharacterController
│   └── PlayerMovement.cs
├── Coins (Cylinders) x5-10
│   ├── SphereCollider (Trigger)
│   └── Coin.cs
├── Portal (Cube)
│   ├── BoxCollider (Trigger)
│   └── Portal.cs
├── GameManager (Empty)
│   └── GameManager.cs
└── Canvas (UI)
    ├── EventSystem
    └── CoinCounterText (TextMeshPro)
```

## 🏷️ Tags and Layers

### Required Tags
- `Player` - Player character (for collision detection)
- `Coin` - Collectible items (for counting)
- `MainCamera` - Camera (auto-created by Unity)

### Layers
- Uses default Unity layers
- No custom layers required

## 🎯 Collision Matrix

| Object | Collider Type | Is Trigger | Interacts With |
|--------|---------------|------------|----------------|
| Player | CharacterController | No | Ground, Walls |
| Coin | SphereCollider | Yes | Player |
| Portal | BoxCollider | Yes | Player |
| Ground | MeshCollider | No | Player |
| Walls | BoxCollider | No | Player |

## 📊 Performance Considerations

### Current Implementation
- **Good:**
  - Simple and readable code
  - No expensive calculations per frame
  - Component-based design allows easy optimization

- **Could Improve:**
  - `FindObjectOfType()` calls (cache references instead)
  - `FindGameObjectsWithTag()` every scene load
  - No object pooling for coins
  - Synchronous scene loading

### Optimization Opportunities

1. **Cache Manager References**
```csharp
// Instead of:
FindObjectOfType<GameManager>().AddCoin();

// Use cached reference:
private GameManager gameManager;
void Start() { gameManager = FindObjectOfType<GameManager>(); }
gameManager.AddCoin();
```

2. **Object Pooling for Coins**
```csharp
// Reuse coin objects instead of Instantiate/Destroy
public class CoinPool : MonoBehaviour
{
    private Queue<GameObject> coinPool = new Queue<GameObject>();
    
    public GameObject GetCoin()
    {
        if (coinPool.Count > 0)
        {
            GameObject coin = coinPool.Dequeue();
            coin.SetActive(true);
            return coin;
        }
        return Instantiate(coinPrefab);
    }
    
    public void ReturnCoin(GameObject coin)
    {
        coin.SetActive(false);
        coinPool.Enqueue(coin);
    }
}
```

3. **Async Scene Loading**
```csharp
// Show loading screen during transition
StartCoroutine(LoadSceneAsync(sceneToLoad));
```

## 🔌 Extension Points

### Adding New Features

**Timer System:**
```csharp
// Add to GameManager.cs
private float levelTime;

void Update()
{
    levelTime += Time.deltaTime;
    timerText.text = $"Time: {levelTime:F1}";
}
```

**Lives System:**
```csharp
// Add to GameManager.cs
public int lives = 3;

public void LoseLife()
{
    lives--;
    if (lives <= 0) GameOver();
}
```

**Particle Effects:**
```csharp
// Add to Coin.cs
public GameObject particleEffect;

void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        Instantiate(particleEffect, transform.position, Quaternion.identity);
        // ... rest of collection logic
    }
}
```

## 🧪 Testing Considerations

### Testable Components
- PlayerMovement (unit test input handling)
- GameManager (test coin counting logic)
- Portal (test scene name validation)

### Manual Testing Checklist
- Movement in all directions
- Jump mechanics
- Coin collection
- UI updates
- Portal transitions
- Camera following

## 📚 Further Reading

- [Unity Component Pattern](https://docs.unity3d.com/Manual/GameObjects.html)
- [CharacterController Best Practices](https://docs.unity3d.com/Manual/class-CharacterController.html)
- [Scene Management](https://docs.unity3d.com/Manual/SceneManagementUnityAPI.html)
- [Performance Optimization](https://docs.unity3d.com/Manual/BestPracticeUnderstandingPerformanceInUnity.html)

---

**Last Updated:** 2024-11-13  
**Unity Version:** 6000.2.12f1
