#if UNITY_EDITOR
using PitlaneManager.Camera;
using PitlaneManager.Input;
using PitlaneManager.UI;
using PitlaneManager.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PitlaneManager.Editor
{
    /// <summary>
    /// Idempotent Editor utility that assembles the Sprint 01 playable kart prototype
    /// in the active scene (typically SampleScene.unity) and saves it.
    /// Menu: Pitlane Manager -> Build Sprint 01 Playable Scene
    /// </summary>
    public static class Sprint01SceneBuilder
    {
        private const string HandlingConfigPath = "Assets/_Project/Vehicle/KartHandlingConfig.asset";

        [MenuItem("Pitlane Manager/Build Visual Prototype 01")]
        public static void BuildVisualPrototype01()
        {
            BuildPlayableScene();

            GameObject kart = GameObject.Find("PlayerKart");
            if (kart != null)
            {
                KartModelBuilder.BuildKartVisual(kart.transform);
            }

            CircuitEnvironmentBuilder.BuildCircuitAndEnvironment();

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(activeScene);
                EditorSceneManager.SaveScene(activeScene);
                Debug.Log($"[Sprint01SceneBuilder] Visual Prototype 01 built and saved: {activeScene.path}");
            }
        }

        [MenuItem("Pitlane Manager/Build Sprint 01 Playable Scene")]
        public static void BuildPlayableScene()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (!activeScene.IsValid())
            {
                Debug.LogError("[Sprint01SceneBuilder] No active scene is loaded.");
                return;
            }

            // 1. Ground plane (200m x 200m benchmark surface)
            GameObject ground = GameObject.Find("Ground");
            if (ground == null)
            {
                ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "Ground";
                ground.transform.position = Vector3.zero;
                ground.transform.rotation = Quaternion.identity;
                ground.transform.localScale = new Vector3(20f, 1f, 20f);
                Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
            }

            // 2. PlayerKart root + physics + controller + input
            GameObject kart = GameObject.Find("PlayerKart");
            if (kart == null)
            {
                kart = new GameObject("PlayerKart");
                kart.transform.position = new Vector3(0f, 0.5f, 0f);
                kart.transform.rotation = Quaternion.identity;
                Undo.RegisterCreatedObjectUndo(kart, "Create PlayerKart");
            }

            Rigidbody rb = EnsureComponent<Rigidbody>(kart);
            rb.mass = 150f;
            rb.linearDamping = 0.05f;
            rb.angularDamping = 2.0f;
            rb.useGravity = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            BoxCollider box = EnsureComponent<BoxCollider>(kart);
            box.center = new Vector3(0f, 0.25f, 0f);
            box.size = new Vector3(1.2f, 0.5f, 2.0f);

            // Simple visual body child (no extra collider)
            Transform bodyVisual = kart.transform.Find("BodyVisual");
            if (bodyVisual == null)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = "BodyVisual";
                cube.transform.SetParent(kart.transform, false);
                cube.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                cube.transform.localScale = new Vector3(1.2f, 0.35f, 2.0f);
                Collider visualCol = cube.GetComponent<Collider>();
                if (visualCol != null)
                {
                    Object.DestroyImmediate(visualCol);
                }
            }

            KeyboardKartInputProvider inputProvider = EnsureComponent<KeyboardKartInputProvider>(kart);
            KartController kartController = EnsureComponent<KartController>(kart);

            KartHandlingConfig config = AssetDatabase.LoadAssetAtPath<KartHandlingConfig>(HandlingConfigPath);
            if (config == null)
            {
                Debug.LogWarning($"[Sprint01SceneBuilder] Could not find KartHandlingConfig at {HandlingConfigPath}. KartController will use fallback defaults.");
            }

            SerializedObject kartSO = new SerializedObject(kartController);
            kartSO.FindProperty("config").objectReferenceValue = config;
            kartSO.FindProperty("inputProviderBehaviour").objectReferenceValue = inputProvider;
            kartSO.ApplyModifiedPropertiesWithoutUndo();

            // 3. Main Camera + KartFollowCamera
            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            if (mainCam == null)
            {
                GameObject camGo = GameObject.Find("Main Camera");
                if (camGo != null)
                {
                    mainCam = camGo.GetComponent<UnityEngine.Camera>();
                }
            }

            if (mainCam != null)
            {
                KartFollowCamera followCam = EnsureComponent<KartFollowCamera>(mainCam.gameObject);
                SerializedObject camSO = new SerializedObject(followCam);
                camSO.FindProperty("target").objectReferenceValue = kart.transform;
                camSO.FindProperty("telemetrySource").objectReferenceValue = kartController;
                camSO.FindProperty("targetRigidbody").objectReferenceValue = rb;
                camSO.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                Debug.LogWarning("[Sprint01SceneBuilder] Main Camera not found; KartFollowCamera was not attached.");
            }

            // 4. HUD Canvas + SpeedDisplay + FpsMonitor
            GameObject canvasGo = GameObject.Find("HUDCanvas");
            if (canvasGo == null)
            {
                canvasGo = new GameObject("HUDCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                Canvas canvas = canvasGo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
                Undo.RegisterCreatedObjectUndo(canvasGo, "Create HUDCanvas");
            }

            Text speedText = EnsureHudText(
                canvasGo.transform,
                "SpeedText",
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(-40f, 40f),
                new Vector2(320f, 80f),
                TextAnchor.LowerRight,
                42,
                "0 km/h"
            );
            SpeedDisplay speedDisplay = EnsureComponent<SpeedDisplay>(speedText.gameObject);
            SerializedObject speedSO = new SerializedObject(speedDisplay);
            speedSO.FindProperty("speedText").objectReferenceValue = speedText;
            speedSO.FindProperty("telemetrySource").objectReferenceValue = kartController;
            speedSO.FindProperty("fallbackRigidbody").objectReferenceValue = rb;
            speedSO.ApplyModifiedPropertiesWithoutUndo();

            Text fpsText = EnsureHudText(
                canvasGo.transform,
                "FpsText",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(40f, -40f),
                new Vector2(320f, 60f),
                TextAnchor.UpperLeft,
                28,
                "-- FPS"
            );
            FpsMonitor fpsMonitor = EnsureComponent<FpsMonitor>(fpsText.gameObject);
            SerializedObject fpsSO = new SerializedObject(fpsMonitor);
            fpsSO.FindProperty("fpsText").objectReferenceValue = fpsText;
            fpsSO.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);
            Debug.Log($"[Sprint01SceneBuilder] Sprint 01 scene assembled and saved: {activeScene.path}");
        }

        private static T EnsureComponent<T>(GameObject go) where T : Component
        {
            T comp = go.GetComponent<T>();
            if (comp == null)
            {
                comp = Undo.AddComponent<T>(go);
            }
            return comp;
        }

        private static Text EnsureHudText(
            Transform parent,
            string name,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            TextAnchor alignment,
            int fontSize,
            string initialText)
        {
            Transform existing = parent.Find(name);
            GameObject go;
            if (existing != null)
            {
                go = existing.gameObject;
            }
            else
            {
                go = new GameObject(name, typeof(RectTransform), typeof(Text));
                go.transform.SetParent(parent, false);
                Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
            }

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = sizeDelta;

            Text text = go.GetComponent<Text>();
            Font builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (builtinFont != null)
            {
                text.font = builtinFont;
            }
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.text = initialText;

            Outline outline = EnsureComponent<Outline>(go);
            outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
            outline.effectDistance = new Vector2(2f, -2f);
            return text;
        }
    }
}
#endif
