# 🎮 Инструкция по настройке игры "Сборщик Монет"

## Созданные Компоненты

### ✅ Скрипты (Assets/Scripts/)
- `PlayerMovement.cs` - Управление движением игрока
- `Coin.cs` - Логика вращения и сбора монет
- `Portal.cs` - Переход между уровнями
- `GameManager.cs` - Управление игровым процессом и UI
- `CameraFollow.cs` - Камера, следующая за игроком

### 📁 Структура папок
- `Assets/Scripts/` - Все игровые скрипты
- `Assets/Prefabs/` - Префабы (создаются в редакторе)
- `Assets/Materials/` - Материалы для объектов
- `Assets/Audio/` - Звуковые эффекты
- `Assets/Scenes/` - Игровые сцены

## 🔧 Настройка в Unity Editor

### Шаг 1: Создание Тегов (Tags)
1. Edit → Project Settings → Tags and Layers
2. Добавьте теги:
   - `Player`
   - `Coin`

### Шаг 2: Настройка Level_01

#### 2.1. Создание Ground (Земля)
1. GameObject → 3D Object → Plane
2. Назовите его "Ground"
3. Transform Position: (0, 0, 0)
4. Transform Scale: (5, 1, 5)

#### 2.2. Создание Walls (Стены)
1. GameObject → 3D Object → Cube
2. Назовите "Wall_North"
3. Position: (0, 2.5, 25), Scale: (50, 5, 1)
4. Дублируйте (Ctrl+D) и создайте:
   - Wall_South: Position (0, 2.5, -25)
   - Wall_East: Position (25, 2.5, 0), Scale: (1, 5, 50)
   - Wall_West: Position (-25, 2.5, 0), Scale: (1, 5, 50)

#### 2.3. Создание Player (Игрок)
1. GameObject → 3D Object → Capsule
2. Назовите "Player"
3. Tag: "Player"
4. Position: (0, 1, 0)
5. Добавьте компоненты:
   - Character Controller (Add Component)
   - PlayerMovement скрипт (перетащите из Assets/Scripts/)
6. Настройте PlayerMovement:
   - Move Speed: 5
   - Jump Height: 8
   - Gravity: 20

#### 2.4. Создание Coin (Монета) - Префаб
1. GameObject → 3D Object → Cylinder
2. Назовите "Coin"
3. Tag: "Coin"
4. Transform:
   - Position: (5, 1, 5)
   - Rotation: (0, 0, 90)
   - Scale: (1, 0.1, 1)
5. Добавьте Sphere Collider:
   - Add Component → Sphere Collider
   - ✅ Is Trigger
   - Radius: 1
6. Добавьте скрипт Coin (Assets/Scripts/Coin.cs)
7. Создайте материал (правый клик в Assets/Materials → Create → Material):
   - Назовите "CoinMaterial"
   - Albedo Color: Желтый (R:255, G:220, B:0)
   - Metallic: 1, Smoothness: 0.8
8. Перетащите материал на Coin
9. Перетащите Coin из Hierarchy в папку Assets/Prefabs/ чтобы создать префаб
10. Разместите 5-10 копий префаба по уровню (разные позиции Y=1)

#### 2.5. Создание Portal (Портал)
1. GameObject → 3D Object → Cube
2. Назовите "Portal"
3. Position: (20, 2, 0)
4. Scale: (2, 4, 0.5)
5. Добавьте Box Collider:
   - ✅ Is Trigger
6. Добавьте скрипт Portal (Assets/Scripts/Portal.cs)
7. В инспекторе Portal → Scene To Load: "Level_02"
8. Создайте материал "PortalMaterial" (синий/фиолетовый, с эмиссией)
9. Перетащите Portal в Assets/Prefabs/

#### 2.6. Создание UI и GameManager
1. GameObject → UI → Canvas (автоматически создаст EventSystem)
2. Назовите Canvas "GameCanvas"
3. В Canvas: GameObject → UI → Text - TextMeshPro
   - Если попросит Import TMP Essentials - нажмите "Import"
4. Назовите текст "CoinCounterText"
5. Настройте RectTransform:
   - Anchor Preset: Top-Left
   - Position: (X: 100, Y: -50)
6. Настройте TextMeshProUGUI:
   - Text: "Монеты: 0 / 0"
   - Font Size: 36
   - Color: Белый

7. Создайте пустой GameObject: GameObject → Create Empty
8. Назовите "GameManager"
9. Добавьте скрипт GameManager (Assets/Scripts/GameManager.cs)
10. Перетащите CoinCounterText в поле "Coin Counter Text" в инспекторе

#### 2.7. Настройка Camera
1. Выберите Main Camera
2. Добавьте скрипт CameraFollow (Assets/Scripts/CameraFollow.cs)
3. Перетащите Player в поле "Target"
4. Настройте:
   - Offset: (0, 5, -10)
   - Smooth Speed: 10
   - ✅ Look At Target

### Шаг 3: Создание Level_02
1. Сохраните Level_01: File → Save
2. Дублируйте сцену: File → Save As → "Level_02"
3. Измените расположение стен и монет
4. У Portal измените "Scene To Load" на "Level_01"

### Шаг 4: Build Settings
1. File → Build Settings
2. Нажмите "Add Open Scenes" для Level_01
3. Откройте Level_02 и также добавьте её
4. Убедитесь, что обе сцены в списке "Scenes In Build"
5. Level_01 должна быть первой (индекс 0)

### Шаг 5: Input Settings (если нужно)
Проект уже настроен с Input System, но убедитесь что:
1. Edit → Project Settings → Player → Active Input Handling: "Both" или "Input System Package"
2. В Input Actions есть привязки для:
   - Horizontal (A/D, Left/Right)
   - Vertical (W/S, Up/Down)
   - Jump (Space)

## 🎮 Управление
- **WASD** / **Стрелки** - Движение
- **Пробел** - Прыжок
- **Цель** - Собрать все монеты и пройти через портал

## 🧪 Тестирование
1. Запустите Level_01 (нажмите Play)
2. Проверьте:
   - ✅ Игрок двигается
   - ✅ Игрок прыгает
   - ✅ Монеты вращаются
   - ✅ При касании монета исчезает
   - ✅ UI обновляется
   - ✅ Портал переносит на Level_02
   - ✅ На Level_02 можно вернуться на Level_01

## 🎨 Дополнительные улучшения (опционально)
1. Добавьте звуки в Assets/Audio/
2. Назначьте звуки в Coin → Pickup Sound и Portal → Portal Sound
3. Создайте разные материалы для красоты
4. Добавьте препятствия (кубы, платформы)
5. Настройте освещение (Directional Light)

## ❗ Важные моменты
- Все монеты должны иметь тег "Coin"
- Player должен иметь тег "Player"
- Коллайдеры монет и портала должны быть Trigger
- Обе сцены должны быть в Build Settings
