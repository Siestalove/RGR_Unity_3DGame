# 💡 Советы по разработке "Сборщик Монет"

## 🎨 Визуальные улучшения

### Материалы

#### Материал для монет (Gold Coin)
```
1. Assets → Create → Material → "CoinMaterial"
2. Настройки:
   - Albedo: RGB(255, 220, 0) - золотой цвет
   - Metallic: 1.0
   - Smoothness: 0.8
   - Emission: Включить, цвет RGB(255, 200, 0), intensity 0.3
```

#### Материал для портала (Portal)
```
1. Assets → Create → Material → "PortalMaterial"
2. Настройки:
   - Albedo: RGB(100, 100, 255) - синий
   - Metallic: 0.5
   - Smoothness: 0.9
   - Emission: Включить, цвет RGB(150, 150, 255), intensity 1.0
```

#### Материал для игрока (Player)
```
1. Assets → Create → Material → "PlayerMaterial"
2. Настройки:
   - Albedo: RGB(0, 200, 255) - голубой
   - Metallic: 0.3
   - Smoothness: 0.6
```

#### Материал для земли (Ground)
```
1. Assets → Create → Material → "GroundMaterial"
2. Настройки:
   - Albedo: RGB(100, 150, 100) - зеленый
   - Metallic: 0
   - Smoothness: 0.3
```

### Освещение

```
Directional Light настройки:
- Rotation: (50, -30, 0)
- Intensity: 1.0
- Color: Слегка желтоватый RGB(255, 244, 214)
- Shadow Type: Soft Shadows
```

## 🎵 Звуки

### Рекомендуемые звуки

1. **Coin Pickup Sound**
   - Короткий "динь" звук
   - Формат: .wav или .mp3
   - Длительность: 0.1-0.3 секунды

2. **Portal Sound**
   - "Whoosh" звук
   - Длительность: 0.5-1 секунда

3. **Jump Sound**
   - Короткий прыжок "boing"
   - Длительность: 0.2-0.4 секунды

### Где взять звуки
- [Freesound.org](https://freesound.org/) - бесплатные звуки
- [OpenGameArt.org](https://opengameart.org/) - звуки для игр
- Unity Asset Store - бесплатные паки звуков

## 🏗️ Дизайн уровней

### Level_01 - Простой уровень
```
Размер: 50x50 юнитов
Монет: 5-8 штук
Сложность: Легкая

Расположение монет:
1. (5, 1, 5) - на земле
2. (10, 1, -5) - на земле
3. (-5, 1, 10) - на земле
4. (0, 3, 0) - на платформе (нужно прыгнуть)
5. (15, 1, 15) - в углу

Портал: (20, 2, 0) - справа
```

### Level_02 - Средний уровень
```
Размер: 50x50 юнитов
Монет: 8-12 штук
Сложность: Средняя

Особенности:
- Добавить платформы на разной высоте
- Монеты на платформах (требуют прыжков)
- Более сложная геометрия

Портал: (-20, 2, 0) - слева (обратно на Level_01)
```

## 🎮 Балансировка геймплея

### Рекомендуемые значения

#### PlayerMovement
```csharp
moveSpeed = 5f;      // Комфортная скорость
jumpHeight = 8f;     // Достаточно для платформ высотой 2-3 юнита
gravity = 20f;       // Реалистичная гравитация
```

#### Coin
```csharp
rotationSpeed = 100f;  // Заметное, но не слишком быстрое вращение
```

#### Portal
```csharp
rotationSpeed = 50f;   // Медленное вращение для эффекта
```

#### CameraFollow
```csharp
offset = (0, 5, -10);  // Хороший обзор
smoothSpeed = 10f;     // Плавное следование
lookAtTarget = true;   // Всегда смотрит на игрока
```

## 🧩 Дополнительные фичи

### 1. Частицы при сборе монеты
```csharp
// В Coin.cs, в OnTriggerEnter:
GameObject particles = Instantiate(particlePrefab, transform.position, Quaternion.identity);
Destroy(particles, 2f);
```

### 2. Вращение монет с анимацией вверх-вниз
```csharp
// В Coin.cs, добавить в Update():
float newY = startY + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
transform.position = new Vector3(transform.position.x, newY, transform.position.z);
```

### 3. Таймер уровня
```csharp
// В GameManager.cs:
private float levelTime = 0f;

void Update()
{
    levelTime += Time.deltaTime;
    timerText.text = "Время: " + Mathf.Floor(levelTime).ToString();
}
```

### 4. Система жизней
```csharp
// В GameManager.cs:
private int lives = 3;

public void LoseLife()
{
    lives--;
    UpdateUI();
    
    if (lives <= 0)
    {
        // Game Over
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
```

### 5. Экран победы
```
1. Создать новую сцену "WinScreen"
2. Добавить UI с текстом "Победа!"
3. Кнопка "Играть снова" → LoadScene("Level_01")
4. В Portal Level_02 → sceneToLoad = "WinScreen"
```

## 🐛 Частые проблемы и решения

### Проблема: Игрок проваливается сквозь землю
**Решение:** 
- Убедитесь что у Ground есть Collider
- У Player должен быть CharacterController, а не Rigidbody

### Проблема: Монеты не собираются
**Решение:**
- Проверьте тег "Player" на игроке
- Убедитесь что у монеты коллайдер с Is Trigger
- Проверьте что скрипт Coin прикреплен

### Проблема: Портал не работает
**Решение:**
- Проверьте что поле sceneToLoad заполнено
- Убедитесь что сцена добавлена в Build Settings
- Имя сцены должно быть точным (с учетом регистра)

### Проблема: UI не обновляется
**Решение:**
- Проверьте что GameManager.coinCounterText назначен
- Убедитесь что у монет тег "Coin"
- Проверьте консоль на ошибки

### Проблема: Камера не следует за игроком
**Решение:**
- Проверьте что CameraFollow.target назначен
- Убедитесь что скрипт включен (enabled)

## 📊 Оптимизация

### Для лучшей производительности:

1. **Object Pooling для монет** (для большого количества)
2. **Occlusion Culling** (если уровни большие)
3. **LOD (Level of Detail)** для сложных моделей
4. **Bake освещения** для статических объектов

### Настройки URP для лучшей графики:
```
Edit → Project Settings → Quality:
- Anti Aliasing: MSAA x4
- Shadow Resolution: High
- Shadow Distance: 50
- Shadow Cascades: 2 Cascades
```

## 🎯 Тестирование

### Чек-лист перед релизом:
- [ ] Игрок двигается плавно
- [ ] Все монеты собираются
- [ ] UI корректно обновляется
- [ ] Портал работает в обе стороны
- [ ] Нет ошибок в консоли
- [ ] Камера работает правильно
- [ ] Звуки воспроизводятся
- [ ] Можно пройти оба уровня
- [ ] Build собирается без ошибок

## 📚 Полезные ресурсы Unity

- **Character Controller**: https://docs.unity3d.com/Manual/class-CharacterController.html
- **Scene Management**: https://docs.unity3d.com/Manual/SceneManagementUnityAPI.html
- **Audio**: https://docs.unity3d.com/Manual/Audio.html
- **UI System**: https://docs.unity3d.com/Packages/com.unity.ugui@latest
- **TextMeshPro**: https://docs.unity3d.com/Manual/com.unity.textmeshpro.html

---

**Удачи в разработке! 🚀**
