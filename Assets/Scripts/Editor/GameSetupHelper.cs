using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR
public class GameSetupHelper : EditorWindow
{
    [MenuItem("Game Setup/Quick Setup Guide")]
    public static void ShowWindow()
    {
        GetWindow<GameSetupHelper>("Setup Guide");
    }

    void OnGUI()
    {
        GUILayout.Label("🎮 Сборщик Монет - Setup Guide", EditorStyles.boldLabel);
        GUILayout.Space(10);

        GUILayout.Label("Быстрая настройка игры:", EditorStyles.boldLabel);
        GUILayout.Space(5);

        if (GUILayout.Button("1. Открыть SETUP_INSTRUCTIONS.md", GUILayout.Height(30)))
        {
            System.Diagnostics.Process.Start("SETUP_INSTRUCTIONS.md");
        }

        GUILayout.Space(5);

        if (GUILayout.Button("2. Проверить теги (Player, Coin)", GUILayout.Height(30)))
        {
            CheckTags();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("3. Проверить сцены в Build Settings", GUILayout.Height(30)))
        {
            CheckBuildSettings();
        }

        GUILayout.Space(10);
        GUILayout.Label("Создание объектов:", EditorStyles.boldLabel);
        GUILayout.Space(5);

        if (GUILayout.Button("Создать Player", GUILayout.Height(25)))
        {
            CreatePlayer();
        }

        if (GUILayout.Button("Создать Coin", GUILayout.Height(25)))
        {
            CreateCoin();
        }

        if (GUILayout.Button("Создать Portal", GUILayout.Height(25)))
        {
            CreatePortal();
        }

        if (GUILayout.Button("Создать GameManager с UI", GUILayout.Height(25)))
        {
            CreateGameManager();
        }

        if (GUILayout.Button("Создать Ground (Plane)", GUILayout.Height(25)))
        {
            CreateGround();
        }

        GUILayout.Space(10);
        EditorGUILayout.HelpBox(
            "Следуйте инструкциям в SETUP_INSTRUCTIONS.md для полной настройки игры.",
            MessageType.Info
        );
    }

    void CheckTags()
    {
        bool hasPlayer = TagExists("Player");
        bool hasCoin = TagExists("Coin");

        if (hasPlayer && hasCoin)
        {
            EditorUtility.DisplayDialog("Теги", "✅ Все необходимые теги найдены!", "OK");
        }
        else
        {
            string missing = "";
            if (!hasPlayer) missing += "Player ";
            if (!hasCoin) missing += "Coin ";
            EditorUtility.DisplayDialog("Теги", $"❌ Отсутствуют теги: {missing}\n\nДобавьте их в Edit → Project Settings → Tags and Layers", "OK");
        }
    }

    bool TagExists(string tag)
    {
        try
        {
            GameObject.FindGameObjectWithTag(tag);
            return true;
        }
        catch
        {
            return false;
        }
    }

    void CheckBuildSettings()
    {
        var scenes = EditorBuildSettings.scenes;
        bool hasLevel01 = false;
        bool hasLevel02 = false;

        foreach (var scene in scenes)
        {
            if (scene.path.Contains("Level_01")) hasLevel01 = true;
            if (scene.path.Contains("Level_02")) hasLevel02 = true;
        }

        if (hasLevel01 && hasLevel02)
        {
            EditorUtility.DisplayDialog("Build Settings", "✅ Обе сцены добавлены в Build Settings!", "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Build Settings", "❌ Сцены не добавлены в Build Settings!\n\nДобавьте Level_01 и Level_02 в File → Build Settings", "OK");
        }
    }

    void CreatePlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerMovement>();
        
        Selection.activeGameObject = player;
        EditorUtility.DisplayDialog("Player", "Player создан!\nНастройте параметры в Inspector.", "OK");
    }

    void CreateCoin()
    {
        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        coin.tag = "Coin";
        coin.transform.position = new Vector3(0, 1, 0);
        coin.transform.rotation = Quaternion.Euler(0, 0, 90);
        coin.transform.localScale = new Vector3(1, 0.1f, 1);

        DestroyImmediate(coin.GetComponent<Collider>());
        SphereCollider collider = coin.AddComponent<SphereCollider>();
        collider.isTrigger = true;
        collider.radius = 1f;

        coin.AddComponent<Coin>();

        Selection.activeGameObject = coin;
        EditorUtility.DisplayDialog("Coin", "Монета создана!\n\n1. Добавьте материал\n2. Создайте префаб в Assets/Prefabs/", "OK");
    }

    void CreatePortal()
    {
        GameObject portal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        portal.name = "Portal";
        portal.transform.position = new Vector3(0, 2, 0);
        portal.transform.localScale = new Vector3(2, 4, 0.5f);

        BoxCollider collider = portal.GetComponent<BoxCollider>();
        collider.isTrigger = true;

        Portal portalScript = portal.AddComponent<Portal>();

        Selection.activeGameObject = portal;
        EditorUtility.DisplayDialog("Portal", "Портал создан!\n\nНе забудьте указать Scene To Load в Inspector!", "OK");
    }

    void CreateGameManager()
    {
        GameObject gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        Selection.activeGameObject = gm;
        EditorUtility.DisplayDialog("GameManager", "GameManager создан!\n\nТеперь создайте UI:\n1. GameObject → UI → Canvas\n2. GameObject → UI → Text - TextMeshPro\n3. Назначьте текст в GameManager", "OK");
    }

    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(5, 1, 5);

        Selection.activeGameObject = ground;
        EditorUtility.DisplayDialog("Ground", "Земля создана!", "OK");
    }
}
#endif
