using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Construtor automático do projeto B0LT.
///   • Configura a importação dos sprites (pixel art, 16 px por unidade).
///   • Cria os AnimationClips e AnimatorControllers (ferramenta de animação da Unity).
///   • Lê os mapas ASCII em Assets/Levels e monta as cenas das fases.
///   • Cria menu, tela final, Build Settings e exporta o executável do Windows.
/// Menu: B0LT ▸ ... — e roda sozinho na primeira vez que o projeto é aberto.
/// </summary>
[InitializeOnLoad]
public static class B0LTBuilder
{
    const string Art = "Assets/Art/";
    const string AnimDir = "Assets/Animations/";
    const string SceneDir = "Assets/Scenes/";
    const string PrefabDir = "Assets/Resources/Prefabs/";
    const string BuildPath = "Build/B0LT/B0LT.exe";
    const float PPU = 16f;

    static readonly Color BgColor = new Color(0.03f, 0.04f, 0.09f);

    static B0LTBuilder()
    {
        if (Application.isBatchMode) return;
        if (File.Exists(SceneDir + "Level1.unity")) return;
        if (SessionState.GetBool("B0LT_AutoBuildDone", false)) return;
        SessionState.SetBool("B0LT_AutoBuildDone", true);
        EditorApplication.update += WaitThenAutoBuild;
    }

    static double autoStart = -1;
    static void WaitThenAutoBuild()
    {
        if (autoStart < 0) autoStart = EditorApplication.timeSinceStartup;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (EditorApplication.timeSinceStartup - autoStart < 3) return;
        EditorApplication.update -= WaitThenAutoBuild;
        BuildEverythingAndExport();
    }

    // ------------------------------------------------------------------ menus
    [MenuItem("B0LT/1 - Montar fases e cenas", false, 1)]
    public static void BuildEverything()
    {
        try
        {
            EditorUtility.DisplayProgressBar("B0LT", "Configurando sprites...", 0.05f);
            ConfigureProject();
            ConfigureImports();
            EditorUtility.DisplayProgressBar("B0LT", "Criando animações...", 0.2f);
            CreateAnimations();
            EditorUtility.DisplayProgressBar("B0LT", "Criando prefabs...", 0.3f);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreatePrefabs();
            var scenes = new List<string>();
            EditorUtility.DisplayProgressBar("B0LT", "Menu principal...", 0.35f);
            scenes.Add(BuildMenuScene());
            for (int i = 1; i <= GameState.LevelCount; i++)
            {
                EditorUtility.DisplayProgressBar("B0LT", "Montando fase " + i + "...", 0.35f + i * 0.13f);
                scenes.Add(BuildLevelScene(i));
            }
            scenes.Add(BuildEndScene());
            var list = new List<EditorBuildSettingsScene>();
            foreach (var s in scenes) list.Add(new EditorBuildSettingsScene(s, true));
            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(SceneDir + "Level1.unity");
            Debug.Log("[B0LT] Fases montadas com sucesso.");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    [MenuItem("B0LT/2 - Exportar jogo (Windows .exe)", false, 2)]
    public static void Export()
    {
        if (!File.Exists(SceneDir + "Level1.unity")) BuildEverything();
        var scenes = new List<string>();
        foreach (var s in EditorBuildSettings.scenes) if (s.enabled) scenes.Add(s.path);
        var opts = new BuildPlayerOptions
        {
            scenes = scenes.ToArray(),
            locationPathName = BuildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(opts);
        bool ok = report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
        Debug.Log("[B0LT] Build: " + report.summary.result + " — " + Path.GetFullPath(BuildPath));
        if (!Application.isBatchMode)
        {
            EditorUtility.DisplayDialog("B0LT",
                ok ? "Jogo exportado em:\n" + Path.GetFullPath(BuildPath) : "A exportação falhou. Veja o Console.",
                "OK");
            if (ok) EditorUtility.RevealInFinder(Path.GetFullPath(BuildPath));
        }
    }

    [MenuItem("B0LT/3 - Montar tudo e exportar", false, 3)]
    public static void BuildEverythingAndExport()
    {
        BuildEverything();
        CaptureScreenshots();
        Export();
    }

    [MenuItem("B0LT/4 - Gerar prints das fases", false, 20)]
    public static void CaptureScreenshots()
    {
        Directory.CreateDirectory("Screenshots");
        for (int i = 1; i <= GameState.LevelCount; i++)
        {
            var scene = EditorSceneManager.OpenScene(SceneDir + "Level" + i + ".unity");
            var lc = Object.FindFirstObjectByType<LevelController>();
            var cam = Camera.main;
            if (lc == null || cam == null) continue;

            // visão geral do mapa inteiro
            RenderCamera(cam, new Vector3(lc.width / 2f, lc.height / 2f, -10f), lc.height / 2f, (int)(lc.width * 16), (int)(lc.height * 16),
                "Screenshots/fase" + i + "_mapa.png");
            // três trechos em 1280x720
            float[] xs = { 0.12f, 0.5f, 0.85f };
            for (int k = 0; k < xs.Length; k++)
            {
                float x = Mathf.Clamp(lc.width * xs[k], 11f, lc.width - 11f);
                RenderCamera(cam, new Vector3(x, 7f, -10f), 6f, 1280, 720, "Screenshots/fase" + i + "_" + (k + 1) + ".png");
            }
        }
        EditorSceneManager.OpenScene(SceneDir + "Level1.unity");
        Debug.Log("[B0LT] Prints salvos em " + Path.GetFullPath("Screenshots"));
    }

    static void RenderCamera(Camera cam, Vector3 pos, float size, int w, int h, string file)
    {
        var oldPos = cam.transform.position; var oldSize = cam.orthographicSize;
        cam.transform.position = pos; cam.orthographicSize = size;
        // a paralaxe não roda no editor; centraliza as camadas de fundo na câmera
        var layers = Object.FindObjectsByType<Parallax>(FindObjectsSortMode.None);
        var saved = new Vector3[layers.Length];
        for (int i = 0; i < layers.Length; i++)
        {
            saved[i] = layers[i].transform.position;
            layers[i].transform.position = new Vector3(saved[i].x + pos.x * layers[i].factorX, saved[i].y + pos.y * layers[i].factorY, saved[i].z);
        }
        var rt = new RenderTexture(w, h, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
        for (int i = 0; i < layers.Length; i++) layers[i].transform.position = saved[i];
        cam.transform.position = oldPos; cam.orthographicSize = oldSize;
    }

    /// <summary>Para linha de comando: Unity -batchmode -projectPath . -executeMethod B0LTBuilder.CommandLineBuild -quit</summary>
    public static void CommandLineBuild()
    {
        BuildEverything();
        CaptureScreenshots();
        Export();
    }

    // ------------------------------------------------------------------ projeto
    static void ConfigureProject()
    {
        PlayerSettings.companyName = "Philip Machiori";
        PlayerSettings.productName = "B0LT - Fuga da Orbita-7";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;

        // garante que a entrada clássica (Input.GetKey) funcione no executável
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (assets != null && assets.Length > 0)
        {
            var so = new SerializedObject(assets[0]);
            var prop = so.FindProperty("activeInputHandler");
            if (prop != null && prop.intValue == 1)
            {
                prop.intValue = 2; // "Both"
                so.ApplyModifiedProperties();
            }
        }

        foreach (var d in new[] { "Assets/Scenes", "Assets/Animations", "Assets/Resources/Prefabs", "Assets/Materials" })
            Directory.CreateDirectory(d);
        AssetDatabase.Refresh();
    }

    public static void ConfigureImports()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art", "Assets/Resources/UI" });
        foreach (var g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;
            if (ApplyPixelArtSettings(ti, path)) ti.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    /// <summary>Retorna true se algo mudou. Também usado pelo AssetPostprocessor.</summary>
    public static bool ApplyPixelArtSettings(TextureImporter ti, string path)
    {
        bool changed = false;
        if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; changed = true; }
        if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; changed = true; }
        if (!Mathf.Approximately(ti.spritePixelsPerUnit, PPU)) { ti.spritePixelsPerUnit = PPU; changed = true; }
        if (ti.filterMode != FilterMode.Point) { ti.filterMode = FilterMode.Point; changed = true; }
        if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
        if (ti.mipmapEnabled) { ti.mipmapEnabled = false; changed = true; }
        if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; changed = true; }
        if (!ti.isReadable && path.Contains("Resources/UI")) { ti.isReadable = true; changed = true; }

        var st = new TextureImporterSettings();
        ti.ReadTextureSettings(st);
        if (st.spriteMeshType != SpriteMeshType.FullRect || st.spriteGenerateFallbackPhysicsShape)
        {
            st.spriteMeshType = SpriteMeshType.FullRect; // necessário para o modo "Tiled"
            st.spriteGenerateFallbackPhysicsShape = false;
            ti.SetTextureSettings(st);
            changed = true;
        }
        return changed;
    }

    static Sprite S(string rel)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(Art + rel + ".png");
        if (s == null) Debug.LogError("[B0LT] Sprite não encontrado: " + rel);
        return s;
    }

    // ------------------------------------------------------------------ animações
    static readonly Dictionary<string, RuntimeAnimatorController> controllers = new Dictionary<string, RuntimeAnimatorController>();

    static void CreateAnimations()
    {
        controllers.Clear();
        controllers["Player"] = MakeController("Player", new[]
        {
            St("Idle", Clip("Player_Idle", 3, true, "Player/bolt_idle_0", "Player/bolt_idle_1")),
            St("Walk", Clip("Player_Walk", 10, true, "Player/bolt_walk_0", "Player/bolt_walk_1", "Player/bolt_walk_2", "Player/bolt_walk_3")),
            St("Run", Clip("Player_Run", 14, true, "Player/bolt_run_0", "Player/bolt_run_1", "Player/bolt_run_2", "Player/bolt_run_3")),
            St("Jump", Clip("Player_Jump", 1, false, "Player/bolt_jump_0")),
            St("Fall", Clip("Player_Fall", 1, false, "Player/bolt_fall_0")),
            St("Climb", Clip("Player_Climb", 8, true, "Player/bolt_climb_0", "Player/bolt_climb_1")),
            St("Hurt", Clip("Player_Hurt", 1, false, "Player/bolt_hurt_0")),
        });
        controllers["Crawler"] = MakeController("Crawler", new[] { St("Move", Clip("Crawler_Move", 6, true, "Enemies/crawler_0", "Enemies/crawler_1")) });
        controllers["Flyer"] = MakeController("Flyer", new[] { St("Move", Clip("Flyer_Move", 14, true, "Enemies/flyer_0", "Enemies/flyer_1")) });
        controllers["Cell"] = MakeController("Cell", new[] { St("Spin", Clip("Cell_Spin", 8, true, "Objects/cell_0", "Objects/cell_1", "Objects/cell_2", "Objects/cell_3")) });
        controllers["Explosion"] = MakeController("Explosion", new[] { St("Explode", Clip("Explosion", 12, false, "FX/explode_0", "FX/explode_1", "FX/explode_2")) });
        AssetDatabase.SaveAssets();
    }

    static AnimationClip Clip(string name, float fps, bool loop, params string[] frames)
    {
        string path = AnimDir + name + ".anim";
        AssetDatabase.DeleteAsset(path);
        var clip = new AnimationClip { frameRate = fps };
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i < frames.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = S(frames[i]) };
        keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = S(frames[frames.Length - 1]) };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    class StateClip { public string state; public AnimationClip clip; }
    static StateClip St(string state, AnimationClip clip) => new StateClip { state = state, clip = clip };

    static RuntimeAnimatorController MakeController(string name, StateClip[] states)
    {
        string path = AnimDir + name + ".controller";
        AssetDatabase.DeleteAsset(path);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ctrl.layers[0].stateMachine;
        AnimatorState first = null;
        foreach (var entry in states)
        {
            var st = sm.AddState(entry.state);
            st.motion = entry.clip;
            if (first == null) first = st;
        }
        sm.defaultState = first;
        EditorUtility.SetDirty(ctrl);
        return ctrl;
    }

    // ------------------------------------------------------------------ prefabs
    static void CreatePrefabs()
    {
        var go = new GameObject("Explosion");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = S("FX/explode_0");
        sr.sortingOrder = 25;
        go.AddComponent<Animator>().runtimeAnimatorController = controllers["Explosion"];
        go.AddComponent<AutoDestroy>().life = 0.3f;
        PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + "Explosion.prefab");
        Object.DestroyImmediate(go);
    }

    static PhysicsMaterial2D frictionless;
    static PhysicsMaterial2D Frictionless()
    {
        if (frictionless != null) return frictionless;
        string path = "Assets/Materials/Frictionless.physicsMaterial2D";
        frictionless = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (frictionless == null)
        {
            frictionless = new PhysicsMaterial2D("Frictionless") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(frictionless, path);
        }
        return frictionless;
    }

    // ------------------------------------------------------------------ cenas
    static Camera MakeCamera(float size)
    {
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = size;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = BgColor;
        cam.transform.position = new Vector3(0, 0, -10);
        camGo.AddComponent<AudioListener>();
        return cam;
    }

    static SpriteRenderer Tiled(string name, Transform parent, Sprite sprite, Vector2 center, Vector2 size, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = center;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = size;
        sr.sortingOrder = order;
        return sr;
    }

    static void MakeBackground(Transform parent, float levelWidth, float centerY)
    {
        var bg = new GameObject("Background").transform;
        bg.SetParent(parent, false);
        // camada distante: estrelas + planeta (quase parada)
        float fFar = 0.92f, fMid = 0.65f;
        float wFar = levelWidth * (1 - fFar) + 60f;
        var far = Tiled("Far (estrelas)", bg, S("Background/bg_far"), new Vector2(levelWidth * (1 - fFar) / 2f, centerY * (1 - 0.97f)), new Vector2(wFar, 16f), -30);
        var pf = far.gameObject.AddComponent<Parallax>(); pf.factorX = fFar; pf.factorY = 0.97f;
        // camada média: estrutura da estação
        float wMid = levelWidth * (1 - fMid) + 60f;
        var mid = Tiled("Mid (estação)", bg, S("Background/bg_mid"), new Vector2(levelWidth * (1 - fMid) / 2f, centerY * (1 - 0.85f)), new Vector2(wMid, 12f), -20);
        mid.color = new Color(1, 1, 1, 0.9f);
        var pm = mid.gameObject.AddComponent<Parallax>(); pm.factorX = fMid; pm.factorY = 0.85f;
    }

    static string BuildMenuScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = MakeCamera(6f);
        cam.transform.position = new Vector3(12, 6, -10);
        cam.gameObject.AddComponent<MenuCamera>();
        var root = new GameObject("Cenário").transform;
        MakeBackground(root, 800f, 6f);
        // chão longo e o B0LT correndo
        Tiled("Chão", root, S("Tiles/metal_top"), new Vector2(200f, 0.5f), new Vector2(420f, 1f), 0);
        Tiled("Chão base", root, S("Tiles/metal_block"), new Vector2(200f, -0.5f), new Vector2(420f, 1f), 0);
        var bolt = new GameObject("B0LT (menu)");
        bolt.transform.SetParent(cam.transform, false);
        bolt.transform.localPosition = new Vector3(-5f, -4.5f, 10f);
        bolt.transform.localScale = Vector3.one * 2f;
        var sr = bolt.AddComponent<SpriteRenderer>(); sr.sprite = S("Player/bolt_run_0"); sr.sortingOrder = 10;
        var an = bolt.AddComponent<Animator>(); an.runtimeAnimatorController = controllers["Player"];
        bolt.transform.localPosition = new Vector3(-5f, -4f, 10f);
        // como o Animator começa em Idle, um script mínimo troca para Run
        bolt.AddComponent<MenuRunner>();
        new GameObject("Menu").AddComponent<MainMenu>();
        string path = SceneDir + "MainMenu.unity";
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), path);
        return path;
    }

    static string BuildEndScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = MakeCamera(6f);
        cam.transform.position = new Vector3(12, 6, -10);
        var mc = cam.gameObject.AddComponent<MenuCamera>(); mc.speed = 1.5f;
        var root = new GameObject("Cenário").transform;
        MakeBackground(root, 800f, 6f);
        new GameObject("Fim").AddComponent<EndScreen>();
        string path = SceneDir + "End.unity";
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), path);
        return path;
    }

    // ------------------------------------------------------------------ fases
    static string[] map;
    static int W, H;

    static char At(int x, int r)
    {
        if (r < 0 || r >= H || x < 0 || x >= W) return '#';
        return x < map[r].Length ? map[r][x] : ' ';
    }

    // coluna x / linha r (de cima) → centro do tile no mundo
    static Vector2 TileCenter(int x, int r) => new Vector2(x + 0.5f, H - 1 - r + 0.5f);

    static string BuildLevelScene(int level)
    {
        map = File.ReadAllLines("Assets/Levels/Level" + level + ".txt");
        var trimmed = new List<string>();
        foreach (var l in map) if (l.Length > 0) trimmed.Add(l);
        map = trimmed.ToArray();
        H = map.Length;
        W = 0;
        foreach (var l in map) W = Mathf.Max(W, l.Length);

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = MakeCamera(6f);

        var levelGo = new GameObject("Level " + level);
        var lc = levelGo.AddComponent<LevelController>();
        levelGo.AddComponent<HUD>();
        lc.levelIndex = level;
        lc.width = W;
        lc.height = H;
        lc.killY = -2f;
        lc.musicName = level == GameState.LevelCount ? "music_boss" : "music_game";

        MakeBackground(levelGo.transform, W, H / 2f);

        var solids = new GameObject("Solids").transform;
        solids.SetParent(levelGo.transform);
        var solidsRb = solids.gameObject.AddComponent<Rigidbody2D>();
        solidsRb.bodyType = RigidbodyType2D.Static;
        var composite = solids.gameObject.AddComponent<CompositeCollider2D>();
        composite.geometryType = CompositeCollider2D.GeometryType.Polygons;

        var platforms = Group(levelGo, "Platforms");
        var ladders = Group(levelGo, "Ladders");
        var hazards = Group(levelGo, "Hazards");
        var items = Group(levelGo, "Collectibles");
        var enemies = Group(levelGo, "Enemies");
        var objects = Group(levelGo, "Objects");

        float enemySpeed = 1.6f + level * 0.3f;
        int cells = 0, laserCount = 0;

        // sólidos e plataformas: une sequências horizontais em um só objeto
        for (int r = 0; r < H; r++)
        {
            int x = 0;
            while (x < W)
            {
                char c = At(x, r);
                if (c == '#')
                {
                    bool top = At(x, r - 1) != '#' && r > 0;
                    int x0 = x;
                    while (x < W && At(x, r) == '#' && ((At(x, r - 1) != '#' && r > 0) == top)) x++;
                    MakeSolidRun(solids, x0, x - 1, r, top);
                    continue;
                }
                if (c == '=')
                {
                    int x0 = x;
                    while (x < W && At(x, r) == '=') x++;
                    MakeOneWay(platforms, x0, x - 1, r);
                    continue;
                }
                if (c == '^')
                {
                    int x0 = x;
                    while (x < W && At(x, r) == '^') x++;
                    MakeSpikes(hazards, x0, x - 1, r);
                    continue;
                }
                x++;
            }
        }

        // escadas: sequências verticais
        for (int x = 0; x < W; x++)
        {
            int r = 0;
            while (r < H)
            {
                if (At(x, r) == 'H')
                {
                    int r0 = r;
                    while (r < H && At(x, r) == 'H') r++;
                    MakeLadder(ladders, x, r0, r - 1);
                    continue;
                }
                r++;
            }
        }

        // objetos pontuais
        PlayerController player = null;
        for (int r = 0; r < H; r++)
        {
            for (int x = 0; x < W; x++)
            {
                char c = At(x, r);
                Vector2 p = TileCenter(x, r);
                switch (c)
                {
                    case 'P':
                        player = MakePlayer(p);
                        lc.spawnPoint = p;
                        break;
                    case 'o': MakeCollectible(items, p, Collectible.Kind.Cell); cells++; break;
                    case 'h': MakeCollectible(items, p, Collectible.Kind.Heart); break;
                    case 'E': MakeWalker(enemies, p, enemySpeed); break;
                    case 'F': MakeFlyer(enemies, p); break;
                    case 'M': MakeMover(platforms, x, r, new Vector2(5f, 0f), 2f + level * 0.25f); break;
                    case 'V': MakeMover(platforms, x, r, new Vector2(0f, 4f), 1.6f + level * 0.2f); break;
                    case 'L': MakeLaser(hazards, x, r, level, laserCount++); break;
                    case 'C': MakeCheckpoint(objects, p); break;
                    case 'X': MakeExit(objects, p); break;
                }
            }
        }
        lc.totalCells = cells;

        var follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.minBounds = new Vector2(0f, 0f);
        follow.maxBounds = new Vector2(W, H);
        if (player != null)
        {
            follow.target = player.transform;
            cam.transform.position = new Vector3(Mathf.Max(player.transform.position.x, 10.7f), 7f, -10f);
        }

        string path = SceneDir + "Level" + level + ".unity";
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), path);
        return path;
    }

    static Transform Group(GameObject root, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(root.transform);
        return t;
    }

    static void MakeSolidRun(Transform parent, int x0, int x1, int r, bool top)
    {
        int len = x1 - x0 + 1;
        Vector2 c = new Vector2(x0 + len / 2f, H - 1 - r + 0.5f);
        var sr = Tiled(top ? "Piso" : "Bloco", parent, S(top ? "Tiles/metal_top" : "Tiles/metal_block"), c, new Vector2(len, 1f), 0);
        var bc = sr.gameObject.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(len, 1f);
#if UNITY_6000_0_OR_NEWER
        bc.compositeOperation = Collider2D.CompositeOperation.Merge;
#else
        bc.usedByComposite = true;
#endif
    }

    static void MakeOneWay(Transform parent, int x0, int x1, int r)
    {
        int len = x1 - x0 + 1;
        Vector2 c = new Vector2(x0 + len / 2f, H - 1 - r + 0.5f);
        var sr = Tiled("Plataforma", parent, S("Tiles/platform"), c, new Vector2(len, 1f), 1);
        var bc = sr.gameObject.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(len, 0.3f);
        bc.offset = new Vector2(0f, 0.35f);
        bc.usedByEffector = true;
        var eff = sr.gameObject.AddComponent<PlatformEffector2D>();
        eff.useOneWay = true;
        eff.surfaceArc = 160f;
        sr.gameObject.AddComponent<OneWayPlatform>();
    }

    static void MakeSpikes(Transform parent, int x0, int x1, int r)
    {
        int len = x1 - x0 + 1;
        Vector2 c = new Vector2(x0 + len / 2f, H - 1 - r + 0.5f);
        var sr = Tiled("Espinhos", parent, S("Tiles/spikes"), c, new Vector2(len, 1f), 2);
        var bc = sr.gameObject.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(len - 0.25f, 0.45f);
        bc.offset = new Vector2(0f, -0.22f);
        sr.gameObject.AddComponent<Hazard>();
    }

    static void MakeLadder(Transform parent, int x, int r0, int r1)
    {
        // se a escada termina logo abaixo de uma plataforma fina, estende 1 tile para cima
        bool extend = At(x, r0 - 1) == '=';
        int top = extend ? r0 - 1 : r0;
        int len = r1 - top + 1;
        float bottomY = H - 1 - r1;
        Vector2 c = new Vector2(x + 0.5f, bottomY + len / 2f);
        var sr = Tiled("Escada", parent, S("Tiles/ladder"), c, new Vector2(1f, len), -1);
        var bc = sr.gameObject.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.5f, len);
        sr.gameObject.AddComponent<Ladder>();
    }

    static PlayerController MakePlayer(Vector2 p)
    {
        var go = new GameObject("B0LT (Player)");
        go.tag = "Player";
        go.transform.position = p;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = S("Player/bolt_idle_0");
        sr.sortingOrder = 10;
        go.AddComponent<Animator>().runtimeAnimatorController = controllers["Player"];
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 4f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        var bc = go.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(0.55f, 0.85f);
        bc.offset = new Vector2(0f, -0.07f);
        bc.sharedMaterial = Frictionless();
        return go.AddComponent<PlayerController>();
    }

    static void MakeCollectible(Transform parent, Vector2 p, Collectible.Kind kind)
    {
        var go = new GameObject(kind == Collectible.Kind.Cell ? "Célula" : "Coração");
        go.transform.SetParent(parent);
        go.transform.position = p;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 5;
        if (kind == Collectible.Kind.Cell)
        {
            sr.sprite = S("Objects/cell_0");
            go.AddComponent<Animator>().runtimeAnimatorController = controllers["Cell"];
        }
        else sr.sprite = S("Objects/heart_pickup");
        var cc = go.AddComponent<CircleCollider2D>();
        cc.isTrigger = true;
        cc.radius = 0.38f;
        go.AddComponent<Collectible>().kind = kind;
    }

    static GameObject EnemyBase(Transform parent, string name, Vector2 p, string sprite, string ctrl)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = p;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = S(sprite);
        sr.sortingOrder = 8;
        go.AddComponent<Animator>().runtimeAnimatorController = controllers[ctrl];
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        return go;
    }

    static void MakeWalker(Transform parent, Vector2 p, float speed)
    {
        var go = EnemyBase(parent, "Robô-esteira", p, "Enemies/crawler_0", "Crawler");
        var bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.8f, 0.6f);
        bc.offset = new Vector2(0f, -0.18f);
        go.AddComponent<EnemyWalker>().speed = speed;
    }

    static void MakeFlyer(Transform parent, Vector2 p)
    {
        var go = EnemyBase(parent, "Drone", p, "Enemies/flyer_0", "Flyer");
        var bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.7f, 0.6f);
        bc.offset = new Vector2(0f, -0.1f);
        go.AddComponent<EnemyFlyer>();
    }

    static void MakeMover(Transform parent, int x, int r, Vector2 travel, float speed)
    {
        Vector2 c = new Vector2(x + 1.5f, H - 1 - r + 0.5f); // 3 tiles de largura a partir de x
        var sr = Tiled("Plataforma móvel", parent, S("Tiles/mover"), c, new Vector2(3f, 1f), 3);
        var rb = sr.gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var bc = sr.gameObject.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(3f, 0.4f);
        bc.offset = new Vector2(0f, 0.3f);
        var mp = sr.gameObject.AddComponent<MovingPlatform>();
        mp.travel = travel;
        mp.speed = speed;
    }

    static void MakeLaser(Transform parent, int x, int r, int level, int index)
    {
        Vector2 p = TileCenter(x, r);
        var emitter = new GameObject("Laser");
        emitter.transform.SetParent(parent);
        emitter.transform.position = p;
        var esr = emitter.AddComponent<SpriteRenderer>();
        esr.sprite = S("Tiles/laser_emitter");
        esr.sortingOrder = 4;

        int len = 0;
        for (int rr = r + 1; rr < H; rr++)
        {
            char c = At(x, rr);
            if (c == '#' || c == '=') break;
            len++;
        }
        if (len == 0) return;
        var beam = Tiled("Feixe", emitter.transform, S("Tiles/laser_on"),
            new Vector2(p.x, p.y - 0.5f - len / 2f), new Vector2(1f, len), 3);
        var bc = beam.gameObject.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.3f, len - 0.1f);
        beam.gameObject.AddComponent<Hazard>();
        var lb = beam.gameObject.AddComponent<LaserBeam>();
        lb.onSprite = S("Tiles/laser_on");
        lb.warnSprite = S("Tiles/laser_warn");
        lb.onTime = 1.2f + level * 0.1f;
        lb.offTime = Mathf.Max(1.2f, 2f - level * 0.15f);
        lb.offset = index * 0.8f;
    }

    static void MakeCheckpoint(Transform parent, Vector2 p)
    {
        var go = new GameObject("Checkpoint");
        go.transform.SetParent(parent);
        go.transform.position = p + new Vector2(0f, 0.5f); // sprite de 2 tiles de altura
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = S("Objects/checkpoint_off");
        sr.sortingOrder = 4;
        var bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(1f, 2f);
        var cp = go.AddComponent<Checkpoint>();
        cp.offSprite = S("Objects/checkpoint_off");
        cp.onSprite = S("Objects/checkpoint_on");
    }

    static void MakeExit(Transform parent, Vector2 p)
    {
        var go = new GameObject("Saída");
        go.transform.SetParent(parent);
        go.transform.position = p + new Vector2(0f, 0.5f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = S("Objects/door_closed");
        sr.sortingOrder = 4;
        var bc = go.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;
        bc.size = new Vector2(0.8f, 2f);
        go.AddComponent<ExitDoor>().openSprite = S("Objects/door_open");
    }
}

/// <summary>Garante as configurações de pixel art para qualquer imagem nova adicionada em Assets/Art.</summary>
public class B0LTTextureImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Art") && !assetPath.StartsWith("Assets/Resources/UI")) return;
        B0LTBuilder.ApplyPixelArtSettings((TextureImporter)assetImporter, assetPath);
    }
}
