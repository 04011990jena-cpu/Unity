using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace HorrorGame.Utility
{
    /// <summary>
    /// Editor utility to help set up the horror game scenes.
    /// Attach to any GameObject and use the context menu options.
    /// </summary>
    public class SceneSetup : MonoBehaviour
    {
        #if UNITY_EDITOR

        [ContextMenu("Create Player Setup")]
        public void CreatePlayerSetup()
        {
            // Create player object
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.layer = LayerMask.NameToLayer("Default");

            // Add character controller
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0, 1f, 0);

            // Add scripts
            player.AddComponent<Player.FirstPersonController>();
            player.AddComponent<Player.PlayerHealth>();
            player.AddComponent<Player.PlayerInventory>();

            // Create camera
            GameObject camObj = new GameObject("PlayerCamera");
            camObj.transform.SetParent(player.transform);
            camObj.transform.localPosition = new Vector3(0, 1.6f, 0);
            Camera cam = camObj.AddComponent<Camera>();
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.1f;
            camObj.AddComponent<AudioListener>();

            // Create flashlight holder
            GameObject flashlightHolder = new GameObject("FlashlightHolder");
            flashlightHolder.transform.SetParent(camObj.transform);
            flashlightHolder.transform.localPosition = Vector3.zero;
            Player.Flashlight flashlight = flashlightHolder.AddComponent<Player.Flashlight>();

            // Create flashlight light
            GameObject lightObj = new GameObject("FlashlightLight");
            lightObj.transform.SetParent(flashlightHolder.transform);
            lightObj.transform.localPosition = Vector3.zero;
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Spot;
            light.spotAngle = 50f;
            light.range = 20f;
            light.intensity = 1.5f;
            light.color = new Color(1f, 0.95f, 0.8f);

            player.transform.position = Vector3.up;

            Debug.Log("Player setup created! Don't forget to set up the camera reference in FirstPersonController.");
            Selection.activeGameObject = player;
        }

        [ContextMenu("Create Game Manager Setup")]
        public void CreateGameManagerSetup()
        {
            // Game Manager
            GameObject manager = new GameObject("GameManager");
            manager.AddComponent<HorrorGameManager>();
            manager.AddComponent<Horror.AmbientHorror>();

            // Audio sources for music/ambient
            AudioSource musicSource = manager.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;

            AudioSource ambientSource = manager.AddComponent<AudioSource>();
            ambientSource.playOnAwake = false;
            ambientSource.loop = true;

            Debug.Log("Game Manager created!");
            Selection.activeGameObject = manager;
        }

        [ContextMenu("Create Basic UI Canvas")]
        public void CreateBasicUICanvas()
        {
            // Create Canvas
            GameObject canvasObj = new GameObject("GameUICanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // Add GameUI
            canvasObj.AddComponent<UI.GameUI>();

            // Create HUD Panel
            GameObject hudPanel = CreateUIPanel("HUDPanel", canvasObj.transform);

            // Crosshair
            GameObject crosshair = CreateUIImage("Crosshair", hudPanel.transform);
            RectTransform crosshairRect = crosshair.GetComponent<RectTransform>();
            crosshairRect.sizeDelta = new Vector2(10, 10);
            crosshair.GetComponent<UnityEngine.UI.Image>().color = Color.white;

            // Interaction Prompt
            GameObject prompt = CreateUIText("InteractionPrompt", hudPanel.transform, "");
            RectTransform promptRect = prompt.GetComponent<RectTransform>();
            promptRect.anchorMin = new Vector2(0.5f, 0.3f);
            promptRect.anchorMax = new Vector2(0.5f, 0.3f);

            // Message Text
            GameObject message = CreateUIText("MessageText", canvasObj.transform, "");
            RectTransform msgRect = message.GetComponent<RectTransform>();
            msgRect.anchorMin = new Vector2(0.5f, 0.2f);
            msgRect.anchorMax = new Vector2(0.5f, 0.2f);

            // Fade Overlay
            GameObject fade = CreateUIImage("FadeOverlay", canvasObj.transform);
            fade.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            fade.GetComponent<RectTransform>().anchorMax = Vector2.one;
            fade.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
            fade.GetComponent<UnityEngine.UI.Image>().color = new Color(0, 0, 0, 0);

            // Flash Overlay
            GameObject flash = CreateUIImage("FlashOverlay", canvasObj.transform);
            flash.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            flash.GetComponent<RectTransform>().anchorMax = Vector2.one;
            flash.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
            flash.GetComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, 0);

            Debug.Log("Basic UI Canvas created! You'll need to wire up the references in GameUI inspector.");
            Selection.activeGameObject = canvasObj;
        }

        [ContextMenu("Create Sample Door")]
        public void CreateSampleDoor()
        {
            // Create door
            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Door";
            door.transform.localScale = new Vector3(1f, 2f, 0.1f);
            door.layer = LayerMask.NameToLayer("Default");

            // Create pivot
            GameObject pivot = new GameObject("DoorPivot");
            pivot.transform.position = door.transform.position + new Vector3(-0.5f, 0, 0);
            door.transform.SetParent(pivot.transform);

            // Add door script
            Interactables.Door doorScript = pivot.AddComponent<Interactables.Door>();

            Debug.Log("Sample door created! Set the layer to 'Interactable' and configure in inspector.");
            Selection.activeGameObject = pivot;
        }

        [ContextMenu("Create Sample Note")]
        public void CreateSampleNote()
        {
            GameObject note = GameObject.CreatePrimitive(PrimitiveType.Quad);
            note.name = "Note";
            note.transform.localScale = new Vector3(0.3f, 0.4f, 1f);
            note.transform.rotation = Quaternion.Euler(90, 0, 0);
            note.transform.position = Vector3.up;

            Interactables.CollectibleNote noteScript = note.AddComponent<Interactables.CollectibleNote>();

            // Setup with default story note
            Debug.Log("Sample note created! Call SetupFromDefaultStory() with a note ID to populate content.");
            Selection.activeGameObject = note;
        }

        [ContextMenu("Create Horror Entity")]
        public void CreateHorrorEntity()
        {
            // Create basic capsule for entity
            GameObject entity = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            entity.name = "HorrorEntity";
            entity.transform.localScale = new Vector3(1f, 1f, 1f);

            // Make it dark
            Renderer renderer = entity.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.1f, 0.1f, 0.1f);
            renderer.material = mat;

            // Add NavMeshAgent
            UnityEngine.AI.NavMeshAgent agent = entity.AddComponent<UnityEngine.AI.NavMeshAgent>();
            agent.speed = 3f;
            agent.angularSpeed = 360f;
            agent.stoppingDistance = 1f;

            // Add entity script
            Horror.HorrorEntity entityScript = entity.AddComponent<Horror.HorrorEntity>();

            Debug.Log("Horror Entity created! Bake NavMesh and set up patrol points.");
            Selection.activeGameObject = entity;
        }

        [ContextMenu("Create Jump Scare Trigger")]
        public void CreateJumpScareTrigger()
        {
            GameObject trigger = new GameObject("JumpScareTrigger");

            BoxCollider box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(2, 2, 2);

            Horror.JumpScare scare = trigger.AddComponent<Horror.JumpScare>();

            Debug.Log("Jump scare trigger created! Add a scare object and configure settings.");
            Selection.activeGameObject = trigger;
        }

        [ContextMenu("Create Story Trigger")]
        public void CreateStoryTrigger()
        {
            GameObject trigger = new GameObject("StoryTrigger");

            BoxCollider box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(3, 2, 3);

            Triggers.StoryTrigger story = trigger.AddComponent<Triggers.StoryTrigger>();

            Debug.Log("Story trigger created! Configure event ID and conditions.");
            Selection.activeGameObject = trigger;
        }

        [ContextMenu("Create Hiding Spot")]
        public void CreateHidingSpot()
        {
            GameObject hideSpot = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hideSpot.name = "HidingSpot";
            hideSpot.transform.localScale = new Vector3(1f, 1.5f, 1f);

            // Make semi-transparent
            Renderer renderer = hideSpot.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.5f, 0.3f, 0.1f, 0.5f);
            renderer.material = mat;

            Interactables.HidingSpot hide = hideSpot.AddComponent<Interactables.HidingSpot>();

            Debug.Log("Hiding spot created! Set up hide and exit positions.");
            Selection.activeGameObject = hideSpot;
        }

        private GameObject CreateUIPanel(string name, Transform parent)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            return panel;
        }

        private GameObject CreateUIImage(string name, Transform parent)
        {
            GameObject img = new GameObject(name);
            img.transform.SetParent(parent);
            RectTransform rect = img.AddComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            img.AddComponent<UnityEngine.UI.Image>();
            return img;
        }

        private GameObject CreateUIText(string name, Transform parent, string text)
        {
            GameObject txt = new GameObject(name);
            txt.transform.SetParent(parent);
            RectTransform rect = txt.AddComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(400, 50);
            UnityEngine.UI.Text textComp = txt.AddComponent<UnityEngine.UI.Text>();
            textComp.text = text;
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.alignment = TextAnchor.MiddleCenter;
            textComp.color = Color.white;
            textComp.fontSize = 24;
            return txt;
        }

        #endif
    }
}
