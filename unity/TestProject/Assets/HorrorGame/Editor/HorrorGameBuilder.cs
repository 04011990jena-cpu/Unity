using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

namespace HorrorGame.Editor
{
    public class HorrorGameBuilder : EditorWindow
    {
        [MenuItem("Horror Game/Setup Complete Game", false, 0)]
        public static void SetupCompleteGame()
        {
            if (EditorUtility.DisplayDialog("Horror Game Setup",
                "This will create all scenes and set up the complete horror game.\n\nProceed?",
                "Yes, Set Up Game", "Cancel"))
            {
                CreateScenes();
                SetupBuildSettings();
                EditorUtility.DisplayDialog("Setup Complete",
                    "Horror game has been set up!\n\n" +
                    "1. Open 'Scenes/TitleScreen' scene\n" +
                    "2. Press Play to test\n" +
                    "3. Use File > Build Settings to build the game",
                    "OK");
            }
        }

        [MenuItem("Horror Game/Create Scenes Only", false, 1)]
        public static void CreateScenes()
        {
            // Create Scenes folder
            string scenesPath = "Assets/HorrorGame/Scenes";
            if (!AssetDatabase.IsValidFolder(scenesPath))
            {
                AssetDatabase.CreateFolder("Assets/HorrorGame", "Scenes");
            }

            // Create Title Screen
            CreateTitleScreenScene(scenesPath);

            // Create Main Game
            CreateMainGameScene(scenesPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Scenes created successfully!");
        }

        [MenuItem("Horror Game/Build Game (Windows)", false, 20)]
        public static void BuildWindows()
        {
            BuildGame(BuildTarget.StandaloneWindows64, "Builds/Windows/WhispersInTheDark.exe");
        }

        [MenuItem("Horror Game/Build Game (Mac)", false, 21)]
        public static void BuildMac()
        {
            BuildGame(BuildTarget.StandaloneOSX, "Builds/Mac/WhispersInTheDark.app");
        }

        [MenuItem("Horror Game/Build Game (Linux)", false, 22)]
        public static void BuildLinux()
        {
            BuildGame(BuildTarget.StandaloneLinux64, "Builds/Linux/WhispersInTheDark");
        }

        private static void CreateTitleScreenScene(string scenesPath)
        {
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Remove default camera
            Camera.main?.gameObject.SetActive(false);
            if (Camera.main != null) Object.DestroyImmediate(Camera.main.gameObject);

            // Create Main Camera
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            camObj.AddComponent<AudioListener>();

            // Create Title Screen Manager
            GameObject manager = new GameObject("TitleScreenManager");
            manager.AddComponent<UI.TitleScreenManager>();

            // Create EventSystem
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // Background
            GameObject bg = CreateUIElement("Background", canvasObj.transform, true);
            var bgImage = bg.AddComponent<UnityEngine.UI.Image>();
            bgImage.color = new Color(0.05f, 0.02f, 0.02f);

            // Title Text
            GameObject titleObj = CreateUIElement("TitleText", canvasObj.transform);
            var titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector2(0, 150);
            var titleText = titleObj.AddComponent<UnityEngine.UI.Text>();
            titleText.text = "WHISPERS IN THE DARK";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 72;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = new Color(0.8f, 0.1f, 0.1f);
            var titleFitter = titleObj.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            titleFitter.horizontalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            // Subtitle
            GameObject subObj = CreateUIElement("Subtitle", canvasObj.transform);
            var subRect = subObj.GetComponent<RectTransform>();
            subRect.anchoredPosition = new Vector2(0, 80);
            var subText = subObj.AddComponent<UnityEngine.UI.Text>();
            subText.text = "Some doors should never be opened...";
            subText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            subText.fontSize = 24;
            subText.fontStyle = FontStyle.Italic;
            subText.alignment = TextAnchor.MiddleCenter;
            subText.color = new Color(0.7f, 0.7f, 0.7f);

            // Button Panel
            GameObject buttonPanel = CreateUIElement("ButtonPanel", canvasObj.transform);
            var panelRect = buttonPanel.GetComponent<RectTransform>();
            panelRect.anchoredPosition = new Vector2(0, -50);
            panelRect.sizeDelta = new Vector2(300, 300);
            var vlg = buttonPanel.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = 15;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            // Buttons
            CreateMenuButton("NewGameButton", "NEW GAME", buttonPanel.transform);
            CreateMenuButton("ContinueButton", "CONTINUE", buttonPanel.transform);
            CreateMenuButton("OptionsButton", "OPTIONS", buttonPanel.transform);
            CreateMenuButton("QuitButton", "QUIT", buttonPanel.transform);

            // Fade Overlay
            GameObject fadeObj = CreateUIElement("FadeOverlay", canvasObj.transform, true);
            var fadeImage = fadeObj.AddComponent<UnityEngine.UI.Image>();
            fadeImage.color = Color.black;
            fadeImage.raycastTarget = false;

            // Wire up TitleScreenManager
            var tsm = manager.GetComponent<UI.TitleScreenManager>();
            // Note: References need to be set manually or via SerializedObject

            // Save scene
            string scenePath = $"{scenesPath}/TitleScreen.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"Created: {scenePath}");
        }

        private static void CreateMainGameScene(string scenesPath)
        {
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Setup lighting
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.1f, 0.1f, 0.15f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.05f, 0.05f, 0.08f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.03f;

            // Remove default camera (we'll create player camera)
            if (Camera.main != null) Object.DestroyImmediate(Camera.main.gameObject);

            // Find default light and make it dimmer
            var light = Object.FindObjectOfType<Light>();
            if (light != null)
            {
                light.intensity = 0.3f;
                light.color = new Color(0.7f, 0.7f, 0.9f);
            }

            // Create Player
            GameObject player = CreatePlayer();

            // Create Game Manager
            GameObject gameManager = new GameObject("GameManager");
            gameManager.AddComponent<HorrorGameManager>();
            gameManager.AddComponent<Horror.AmbientHorror>();
            var musicSource = gameManager.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;

            // Create UI
            CreateGameUI();

            // Create simple environment
            CreateSimpleEnvironment();

            // Create EventSystem
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // Save scene
            string scenePath = $"{scenesPath}/MainGame.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"Created: {scenePath}");
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0, 1, 0);

            // Character Controller
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0, 1f, 0);

            // Scripts
            player.AddComponent<Player.FirstPersonController>();
            player.AddComponent<Player.PlayerHealth>();
            player.AddComponent<Player.PlayerInventory>();

            // Camera
            GameObject camObj = new GameObject("PlayerCamera");
            camObj.transform.SetParent(player.transform);
            camObj.transform.localPosition = new Vector3(0, 1.6f, 0);
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.1f;
            camObj.AddComponent<AudioListener>();

            // Flashlight
            GameObject flashlightHolder = new GameObject("FlashlightHolder");
            flashlightHolder.transform.SetParent(camObj.transform);
            flashlightHolder.transform.localPosition = new Vector3(0.3f, -0.2f, 0.5f);
            var flashlight = flashlightHolder.AddComponent<Player.Flashlight>();

            GameObject lightObj = new GameObject("FlashlightLight");
            lightObj.transform.SetParent(flashlightHolder.transform);
            lightObj.transform.localPosition = Vector3.zero;
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Spot;
            light.spotAngle = 50f;
            light.innerSpotAngle = 30f;
            light.range = 25f;
            light.intensity = 2f;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.shadows = LightShadows.Soft;
            light.enabled = false;

            return player;
        }

        private static void CreateGameUI()
        {
            GameObject canvasObj = new GameObject("GameUICanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            canvasObj.AddComponent<UI.GameUI>();

            // HUD Panel
            GameObject hudPanel = CreateUIElement("HUDPanel", canvasObj.transform, true);

            // Crosshair
            GameObject crosshair = CreateUIElement("Crosshair", hudPanel.transform);
            var crossRect = crosshair.GetComponent<RectTransform>();
            crossRect.sizeDelta = new Vector2(4, 4);
            var crossImg = crosshair.AddComponent<UnityEngine.UI.Image>();
            crossImg.color = new Color(1, 1, 1, 0.7f);

            // Interaction Prompt
            GameObject prompt = CreateUIElement("InteractionPrompt", hudPanel.transform);
            var promptRect = prompt.GetComponent<RectTransform>();
            promptRect.anchorMin = new Vector2(0.5f, 0.35f);
            promptRect.anchorMax = new Vector2(0.5f, 0.35f);
            promptRect.sizeDelta = new Vector2(400, 50);
            var promptText = prompt.AddComponent<UnityEngine.UI.Text>();
            promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            promptText.fontSize = 20;
            promptText.alignment = TextAnchor.MiddleCenter;
            promptText.color = Color.white;

            // Stamina Bar (bottom center)
            CreateStatusBar("StaminaBar", hudPanel.transform, new Vector2(0.5f, 0.05f), new Color(0.2f, 0.6f, 1f));

            // Message Text
            GameObject message = CreateUIElement("MessageText", canvasObj.transform);
            var msgRect = message.GetComponent<RectTransform>();
            msgRect.anchorMin = new Vector2(0.5f, 0.15f);
            msgRect.anchorMax = new Vector2(0.5f, 0.15f);
            msgRect.sizeDelta = new Vector2(600, 50);
            var msgText = message.AddComponent<UnityEngine.UI.Text>();
            msgText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            msgText.fontSize = 24;
            msgText.alignment = TextAnchor.MiddleCenter;
            msgText.color = Color.white;

            // Vignette Overlay
            GameObject vignette = CreateUIElement("VignetteOverlay", canvasObj.transform, true);
            var vigImg = vignette.AddComponent<UnityEngine.UI.Image>();
            vigImg.color = new Color(0, 0, 0, 0);
            vigImg.raycastTarget = false;

            // Fade Overlay
            GameObject fade = CreateUIElement("FadeOverlay", canvasObj.transform, true);
            var fadeImg = fade.AddComponent<UnityEngine.UI.Image>();
            fadeImg.color = new Color(0, 0, 0, 0);
            fadeImg.raycastTarget = false;

            // Flash Overlay
            GameObject flash = CreateUIElement("FlashOverlay", canvasObj.transform, true);
            var flashImg = flash.AddComponent<UnityEngine.UI.Image>();
            flashImg.color = new Color(1, 1, 1, 0);
            flashImg.raycastTarget = false;

            // Pause Panel (hidden by default)
            GameObject pausePanel = CreateUIElement("PausePanel", canvasObj.transform, true);
            var pauseBg = pausePanel.AddComponent<UnityEngine.UI.Image>();
            pauseBg.color = new Color(0, 0, 0, 0.8f);
            pausePanel.SetActive(false);

            GameObject pauseTitle = CreateUIElement("PauseTitle", pausePanel.transform);
            var pauseTitleRect = pauseTitle.GetComponent<RectTransform>();
            pauseTitleRect.anchoredPosition = new Vector2(0, 150);
            var pauseTitleText = pauseTitle.AddComponent<UnityEngine.UI.Text>();
            pauseTitleText.text = "PAUSED";
            pauseTitleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            pauseTitleText.fontSize = 48;
            pauseTitleText.alignment = TextAnchor.MiddleCenter;
            pauseTitleText.color = Color.white;

            // Note Panel (hidden by default)
            GameObject notePanel = CreateUIElement("NotePanel", canvasObj.transform, true);
            var noteBg = notePanel.AddComponent<UnityEngine.UI.Image>();
            noteBg.color = new Color(0.9f, 0.85f, 0.7f);
            var noteRect = notePanel.GetComponent<RectTransform>();
            noteRect.sizeDelta = new Vector2(800, 600);
            notePanel.SetActive(false);
        }

        private static void CreateStatusBar(string name, Transform parent, Vector2 anchor, Color fillColor)
        {
            GameObject bar = CreateUIElement(name, parent);
            var barRect = bar.GetComponent<RectTransform>();
            barRect.anchorMin = anchor;
            barRect.anchorMax = anchor;
            barRect.sizeDelta = new Vector2(200, 10);

            var slider = bar.AddComponent<UnityEngine.UI.Slider>();
            slider.interactable = false;
            slider.value = 1f;

            // Background
            GameObject bg = CreateUIElement("Background", bar.transform, true);
            var bgImg = bg.AddComponent<UnityEngine.UI.Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);

            // Fill Area
            GameObject fillArea = CreateUIElement("Fill Area", bar.transform, true);
            var fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.offsetMin = new Vector2(0, 0);
            fillAreaRect.offsetMax = new Vector2(0, 0);

            // Fill
            GameObject fill = CreateUIElement("Fill", fillArea.transform, true);
            var fillImg = fill.AddComponent<UnityEngine.UI.Image>();
            fillImg.color = fillColor;

            slider.fillRect = fill.GetComponent<RectTransform>();
        }

        private static void CreateSimpleEnvironment()
        {
            // Floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = new Vector3(5, 1, 5);
            var floorMat = new Material(Shader.Find("Standard"));
            floorMat.color = new Color(0.15f, 0.1f, 0.1f);
            floor.GetComponent<Renderer>().material = floorMat;

            // Walls
            CreateWall("Wall_North", new Vector3(0, 2.5f, 25), new Vector3(50, 5, 0.5f));
            CreateWall("Wall_South", new Vector3(0, 2.5f, -25), new Vector3(50, 5, 0.5f));
            CreateWall("Wall_East", new Vector3(25, 2.5f, 0), new Vector3(0.5f, 5, 50));
            CreateWall("Wall_West", new Vector3(-25, 2.5f, 0), new Vector3(0.5f, 5, 50));

            // Some pillars for atmosphere
            CreatePillar(new Vector3(10, 0, 10));
            CreatePillar(new Vector3(-10, 0, 10));
            CreatePillar(new Vector3(10, 0, -10));
            CreatePillar(new Vector3(-10, 0, -10));

            // Sample collectible note
            GameObject note = GameObject.CreatePrimitive(PrimitiveType.Quad);
            note.name = "WelcomeNote";
            note.transform.position = new Vector3(3, 1, 3);
            note.transform.localScale = new Vector3(0.3f, 0.4f, 1);
            note.transform.rotation = Quaternion.Euler(0, 0, 0);
            var noteScript = note.AddComponent<Interactables.CollectibleNote>();
            var noteMat = new Material(Shader.Find("Standard"));
            noteMat.color = new Color(0.9f, 0.85f, 0.7f);
            note.GetComponent<Renderer>().material = noteMat;

            // Point light for atmosphere
            GameObject lightObj = new GameObject("RoomLight");
            lightObj.transform.position = new Vector3(0, 4, 0);
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 20;
            light.intensity = 0.5f;
            light.color = new Color(1f, 0.9f, 0.7f);
            lightObj.AddComponent<Horror.FlickeringLight>();

            // Instructions
            GameObject instructions = new GameObject("-- BUILD INSTRUCTIONS --");
            instructions.transform.position = Vector3.zero;
        }

        private static void CreateWall(string name, Vector3 position, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = position;
            wall.transform.localScale = scale;
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.2f, 0.15f, 0.15f);
            wall.GetComponent<Renderer>().material = mat;
        }

        private static void CreatePillar(Vector3 position)
        {
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Pillar";
            pillar.transform.position = position + Vector3.up * 2.5f;
            pillar.transform.localScale = new Vector3(1, 2.5f, 1);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.25f, 0.2f, 0.2f);
            pillar.GetComponent<Renderer>().material = mat;
        }

        private static GameObject CreateUIElement(string name, Transform parent, bool stretch = false)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            var rect = obj.AddComponent<RectTransform>();

            if (stretch)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.sizeDelta = Vector2.zero;
                rect.anchoredPosition = Vector2.zero;
            }
            else
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
            }

            return obj;
        }

        private static void CreateMenuButton(string name, string text, Transform parent)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent);
            var rect = btnObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(250, 50);

            var img = btnObj.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0.2f, 0.1f, 0.1f, 0.9f);

            var btn = btnObj.AddComponent<UnityEngine.UI.Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(0.5f, 0.2f, 0.2f);
            colors.pressedColor = new Color(0.3f, 0.1f, 0.1f);
            btn.colors = colors;

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            var textComp = textObj.AddComponent<UnityEngine.UI.Text>();
            textComp.text = text;
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.fontSize = 28;
            textComp.alignment = TextAnchor.MiddleCenter;
            textComp.color = Color.white;
        }

        private static void SetupBuildSettings()
        {
            // Get scene paths
            string[] scenes = new string[]
            {
                "Assets/HorrorGame/Scenes/TitleScreen.unity",
                "Assets/HorrorGame/Scenes/MainGame.unity"
            };

            // Create build scenes list
            EditorBuildSettingsScene[] buildScenes = new EditorBuildSettingsScene[scenes.Length];
            for (int i = 0; i < scenes.Length; i++)
            {
                buildScenes[i] = new EditorBuildSettingsScene(scenes[i], true);
            }

            EditorBuildSettings.scenes = buildScenes;
            Debug.Log("Build settings configured with game scenes.");
        }

        private static void BuildGame(BuildTarget target, string path)
        {
            // Ensure scenes exist
            if (!File.Exists("Assets/HorrorGame/Scenes/TitleScreen.unity"))
            {
                EditorUtility.DisplayDialog("Build Error",
                    "Scenes not found! Please run 'Horror Game > Setup Complete Game' first.",
                    "OK");
                return;
            }

            // Create build directory
            string dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Build
            string[] scenes = new string[]
            {
                "Assets/HorrorGame/Scenes/TitleScreen.unity",
                "Assets/HorrorGame/Scenes/MainGame.unity"
            };

            BuildPipeline.BuildPlayer(scenes, path, target, BuildOptions.None);

            EditorUtility.DisplayDialog("Build Complete",
                $"Game built to:\n{Path.GetFullPath(path)}",
                "OK");

            // Open folder
            EditorUtility.RevealInFinder(path);
        }
    }
}
