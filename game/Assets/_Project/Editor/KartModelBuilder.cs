#if UNITY_EDITOR
using PitlaneManager.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PitlaneManager.Editor
{
    /// <summary>
    /// Idempotent Editor utility that builds an original, well-proportioned fictional racing kart
    /// under PlayerKart/KartVisual using reusable URP Lit materials and wires KartVisualController.
    /// Menu: Pitlane Manager -> Build Kart Visual Only
    /// </summary>
    public static class KartModelBuilder
    {
        private const string MaterialsFolder = "Assets/_Project/Art/Materials";
        private const string KartVisualName = "KartVisual";
        private const string LegacyBodyName = "BodyVisual";

        private const float FrontWheelRadius = 0.14f;
        private const float FrontWheelWidth = 0.15f;
        private const float RearWheelRadius = 0.16f;
        private const float RearWheelWidth = 0.21f;
        private const float FrontAxleZ = 0.62f;
        private const float RearAxleZ = -0.60f;
        private const float FrontTrackHalfX = 0.50f;
        private const float RearTrackHalfX = 0.52f;

        private struct KartMaterials
        {
            public Material LiveryRed;
            public Material White;
            public Material Carbon;
            public Material Metal;
            public Material Rubber;
            public Material Seat;
            public Material Exhaust;
        }

        [MenuItem("Pitlane Manager/Build Kart Visual Only")]
        public static void BuildKartVisualMenu()
        {
            GameObject playerKart = GameObject.Find("PlayerKart");
            if (playerKart == null)
            {
                Debug.LogError("[KartModelBuilder] Could not find 'PlayerKart' in the active scene.");
                return;
            }

            BuildKartVisual(playerKart.transform);

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(activeScene);
            }

            Debug.Log("[KartModelBuilder] Built KartVisual under PlayerKart.");
        }

        public static GameObject BuildKartVisual(Transform playerKartRoot)
        {
            if (playerKartRoot == null)
            {
                Debug.LogError("[KartModelBuilder] playerKartRoot is null.");
                return null;
            }

            // Remove existing placeholder or previous generated visual.
            DestroyChildIfExists(playerKartRoot, LegacyBodyName);
            DestroyChildIfExists(playerKartRoot, KartVisualName);

            KartMaterials mats = LoadOrCreateMaterials();

            GameObject root = new GameObject(KartVisualName);
            root.transform.SetParent(playerKartRoot, false);
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one;
            Undo.RegisterCreatedObjectUndo(root, "Create KartVisual");

            Transform rootT = root.transform;

            BuildChassisAndFloorpan(rootT, mats);
            BuildBodyworkAndAero(rootT, mats);
            BuildSeat(rootT, mats);
            Transform steeringWheelPivot = BuildSteeringAssembly(rootT, mats);
            BuildEngineAndExhaust(rootT, mats);

            Transform flSteerPivot = CreatePivot("SteerPivot_FL", rootT, new Vector3(-FrontTrackHalfX, FrontWheelRadius, FrontAxleZ));
            Transform frSteerPivot = CreatePivot("SteerPivot_FR", rootT, new Vector3(FrontTrackHalfX, FrontWheelRadius, FrontAxleZ));

            Transform flWheel = BuildWheel("Wheel_FL", flSteerPivot, Vector3.zero, FrontWheelRadius, FrontWheelWidth, mats);
            Transform frWheel = BuildWheel("Wheel_FR", frSteerPivot, Vector3.zero, FrontWheelRadius, FrontWheelWidth, mats);
            Transform rlWheel = BuildWheel("Wheel_RL", rootT, new Vector3(-RearTrackHalfX, RearWheelRadius, RearAxleZ), RearWheelRadius, RearWheelWidth, mats);
            Transform rrWheel = BuildWheel("Wheel_RR", rootT, new Vector3(RearTrackHalfX, RearWheelRadius, RearAxleZ), RearWheelRadius, RearWheelWidth, mats);

            KartVisualController visualController = root.AddComponent<KartVisualController>();
            KartController telemetryController = playerKartRoot.GetComponent<KartController>();

            SerializedObject so = new SerializedObject(visualController);
            so.FindProperty("telemetrySource").objectReferenceValue = telemetryController;
            so.FindProperty("frontLeftSteerPivot").objectReferenceValue = flSteerPivot;
            so.FindProperty("frontRightSteerPivot").objectReferenceValue = frSteerPivot;
            so.FindProperty("frontLeftWheel").objectReferenceValue = flWheel;
            so.FindProperty("frontRightWheel").objectReferenceValue = frWheel;
            so.FindProperty("rearLeftWheel").objectReferenceValue = rlWheel;
            so.FindProperty("rearRightWheel").objectReferenceValue = rrWheel;
            so.FindProperty("wheelRadius").floatValue = (FrontWheelRadius + RearWheelRadius) * 0.5f;
            so.FindProperty("steeringWheelPivot").objectReferenceValue = steeringWheelPivot;
            so.FindProperty("steeringWheelLocalAxis").vector3Value = Vector3.forward;
            so.ApplyModifiedPropertiesWithoutUndo();

            return root;
        }

        private static void BuildChassisAndFloorpan(Transform parent, KartMaterials mats)
        {
            Transform chassis = CreatePivot("Chassis", parent, Vector3.zero);

            // Low carbon floorpan
            CreatePrimitivePart(
                "Floorpan",
                PrimitiveType.Cube,
                chassis,
                new Vector3(0f, 0.08f, 0.02f),
                Vector3.zero,
                new Vector3(0.56f, 0.03f, 1.48f),
                mats.Carbon);

            // Main side rails (tubular steel)
            CreatePrimitivePart("Rail_Left", PrimitiveType.Cylinder, chassis, new Vector3(-0.27f, 0.11f, 0.02f), new Vector3(90f, 0f, 0f), new Vector3(0.038f, 0.72f, 0.038f), mats.Metal);
            CreatePrimitivePart("Rail_Right", PrimitiveType.Cylinder, chassis, new Vector3(0.27f, 0.11f, 0.02f), new Vector3(90f, 0f, 0f), new Vector3(0.038f, 0.72f, 0.038f), mats.Metal);

            // Crossmembers
            CreatePrimitivePart("Cross_Front", PrimitiveType.Cylinder, chassis, new Vector3(0f, 0.12f, FrontAxleZ), new Vector3(0f, 0f, 90f), new Vector3(0.042f, 0.48f, 0.042f), mats.Metal);
            CreatePrimitivePart("Cross_Mid", PrimitiveType.Cylinder, chassis, new Vector3(0f, 0.10f, 0.08f), new Vector3(0f, 0f, 90f), new Vector3(0.036f, 0.30f, 0.036f), mats.Metal);
            CreatePrimitivePart("RearAxleShaft", PrimitiveType.Cylinder, chassis, new Vector3(0f, RearWheelRadius, RearAxleZ), new Vector3(0f, 0f, 90f), new Vector3(0.046f, 0.56f, 0.046f), mats.Metal);

            // Front & rear bumpers
            CreatePrimitivePart("Bumper_Front", PrimitiveType.Cylinder, chassis, new Vector3(0f, 0.14f, 0.92f), new Vector3(0f, 0f, 90f), new Vector3(0.05f, 0.44f, 0.05f), mats.Carbon);
            CreatePrimitivePart("Bumper_FrontStrut_L", PrimitiveType.Cube, chassis, new Vector3(-0.20f, 0.13f, 0.80f), Vector3.zero, new Vector3(0.04f, 0.04f, 0.24f), mats.Metal);
            CreatePrimitivePart("Bumper_FrontStrut_R", PrimitiveType.Cube, chassis, new Vector3(0.20f, 0.13f, 0.80f), Vector3.zero, new Vector3(0.04f, 0.04f, 0.24f), mats.Metal);

            CreatePrimitivePart("Bumper_Rear", PrimitiveType.Cube, chassis, new Vector3(0f, 0.18f, -0.92f), Vector3.zero, new Vector3(1.10f, 0.09f, 0.09f), mats.Carbon);
            CreatePrimitivePart("Bumper_RearBar", PrimitiveType.Cube, chassis, new Vector3(0f, 0.18f, -0.965f), Vector3.zero, new Vector3(0.96f, 0.03f, 0.02f), mats.LiveryRed);
            CreatePrimitivePart("Bumper_RearStrut_L", PrimitiveType.Cube, chassis, new Vector3(-0.28f, 0.16f, -0.78f), Vector3.zero, new Vector3(0.045f, 0.045f, 0.28f), mats.Metal);
            CreatePrimitivePart("Bumper_RearStrut_R", PrimitiveType.Cube, chassis, new Vector3(0.28f, 0.16f, -0.78f), Vector3.zero, new Vector3(0.045f, 0.045f, 0.28f), mats.Metal);
        }

        private static void BuildBodyworkAndAero(Transform parent, KartMaterials mats)
        {
            Transform body = CreatePivot("Bodywork", parent, Vector3.zero);

            // Nose cone / front fairing
            CreatePrimitivePart("Nose_Base", PrimitiveType.Cube, body, new Vector3(0f, 0.19f, 0.68f), new Vector3(12f, 0f, 0f), new Vector3(0.46f, 0.14f, 0.48f), mats.LiveryRed);
            CreatePrimitivePart("Nose_Tip", PrimitiveType.Cube, body, new Vector3(0f, 0.15f, 0.86f), new Vector3(18f, 0f, 0f), new Vector3(0.38f, 0.09f, 0.22f), mats.LiveryRed);
            CreatePrimitivePart("Nose_Stripe", PrimitiveType.Cube, body, new Vector3(0f, 0.258f, 0.68f), new Vector3(12f, 0f, 0f), new Vector3(0.11f, 0.015f, 0.47f), mats.White);
            CreatePrimitivePart("Nose_NumberPlate", PrimitiveType.Cube, body, new Vector3(0f, 0.34f, 0.44f), new Vector3(58f, 0f, 0f), new Vector3(0.30f, 0.03f, 0.30f), mats.LiveryRed);
            CreatePrimitivePart("Nose_NumberInset", PrimitiveType.Cube, body, new Vector3(0f, 0.355f, 0.45f), new Vector3(58f, 0f, 0f), new Vector3(0.21f, 0.012f, 0.20f), mats.White);

            // Side pods (left & right aero shrouds)
            CreateSidePod(body, "SidePod_Left", -1f, mats);
            CreateSidePod(body, "SidePod_Right", 1f, mats);

            // Rear engine shroud / aero deck
            CreatePrimitivePart("RearDeck", PrimitiveType.Cube, body, new Vector3(0f, 0.26f, -0.78f), new Vector3(-6f, 0f, 0f), new Vector3(0.58f, 0.07f, 0.28f), mats.LiveryRed);
            CreatePrimitivePart("RearDeck_Accent", PrimitiveType.Cube, body, new Vector3(0f, 0.298f, -0.78f), new Vector3(-6f, 0f, 0f), new Vector3(0.16f, 0.014f, 0.26f), mats.White);
        }

        private static void CreateSidePod(Transform parent, string name, float sideSign, KartMaterials mats)
        {
            float x = sideSign * 0.42f;
            CreatePrimitivePart(name + "_Main", PrimitiveType.Cube, parent, new Vector3(x, 0.19f, 0.02f), Vector3.zero, new Vector3(0.22f, 0.17f, 0.90f), mats.LiveryRed);
            CreatePrimitivePart(name + "_TopSlope", PrimitiveType.Cube, parent, new Vector3(x, 0.275f, -0.02f), new Vector3(0f, 0f, -sideSign * 10f), new Vector3(0.20f, 0.03f, 0.82f), mats.LiveryRed);
            CreatePrimitivePart(name + "_Stripe", PrimitiveType.Cube, parent, new Vector3(x + sideSign * 0.112f, 0.20f, 0.02f), Vector3.zero, new Vector3(0.012f, 0.045f, 0.84f), mats.White);
            CreatePrimitivePart(name + "_Intake", PrimitiveType.Cube, parent, new Vector3(x, 0.19f, 0.475f), Vector3.zero, new Vector3(0.15f, 0.11f, 0.02f), mats.Carbon);
        }

        private static void BuildSeat(Transform parent, KartMaterials mats)
        {
            Transform seat = CreatePivot("DriverSeat", parent, new Vector3(0f, 0.10f, -0.18f));

            CreatePrimitivePart("Seat_Base", PrimitiveType.Cube, seat, new Vector3(0f, 0.04f, 0.06f), new Vector3(-6f, 0f, 0f), new Vector3(0.36f, 0.06f, 0.36f), mats.Seat);
            CreatePrimitivePart("Seat_Backrest", PrimitiveType.Cube, seat, new Vector3(0f, 0.27f, -0.13f), new Vector3(-22f, 0f, 0f), new Vector3(0.36f, 0.44f, 0.06f), mats.Seat);
            CreatePrimitivePart("Seat_Bolster_L", PrimitiveType.Cube, seat, new Vector3(-0.185f, 0.18f, 0.02f), new Vector3(-10f, 0f, -8f), new Vector3(0.05f, 0.22f, 0.30f), mats.Seat);
            CreatePrimitivePart("Seat_Bolster_R", PrimitiveType.Cube, seat, new Vector3(0.185f, 0.18f, 0.02f), new Vector3(-10f, 0f, 8f), new Vector3(0.05f, 0.22f, 0.30f), mats.Seat);
        }

        private static Transform BuildSteeringAssembly(Transform parent, KartMaterials mats)
        {
            Transform assembly = CreatePivot("SteeringAssembly", parent, Vector3.zero);

            // Steering column angled back toward driver
            CreatePrimitivePart(
                "SteeringColumn",
                PrimitiveType.Cylinder,
                assembly,
                new Vector3(0f, 0.34f, 0.34f),
                new Vector3(56f, 0f, 0f),
                new Vector3(0.028f, 0.28f, 0.028f),
                mats.Metal);

            // Pivot aligned with column axis so local Z rotates the steering wheel cleanly
            Transform wheelPivot = CreatePivot("SteeringWheelPivot", assembly, new Vector3(0f, 0.50f, 0.19f));
            wheelPivot.localRotation = Quaternion.Euler(34f, 0f, 0f);

            // Wheel hub & spokes
            CreatePrimitivePart("SteeringHub", PrimitiveType.Cylinder, wheelPivot, Vector3.zero, new Vector3(90f, 0f, 0f), new Vector3(0.06f, 0.02f, 0.06f), mats.Carbon);
            CreatePrimitivePart("Spoke_L", PrimitiveType.Cube, wheelPivot, new Vector3(-0.055f, -0.01f, 0f), new Vector3(0f, 0f, 12f), new Vector3(0.11f, 0.022f, 0.016f), mats.Metal);
            CreatePrimitivePart("Spoke_R", PrimitiveType.Cube, wheelPivot, new Vector3(0.055f, -0.01f, 0f), new Vector3(0f, 0f, -12f), new Vector3(0.11f, 0.022f, 0.016f), mats.Metal);
            CreatePrimitivePart("Spoke_B", PrimitiveType.Cube, wheelPivot, new Vector3(0f, -0.06f, 0f), Vector3.zero, new Vector3(0.022f, 0.11f, 0.016f), mats.Metal);

            // Octagonal segmented wheel rim
            const int segments = 10;
            const float rimRadius = 0.125f;
            float segLength = (2f * Mathf.PI * rimRadius / segments) * 1.08f;
            for (int i = 0; i < segments; i++)
            {
                float angleDeg = i * (360f / segments);
                float rad = angleDeg * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(Mathf.Cos(rad) * rimRadius, Mathf.Sin(rad) * rimRadius, 0f);
                Material rimMat = (i == 2 || i == 3) ? mats.LiveryRed : mats.Rubber;
                CreatePrimitivePart(
                    "RimSeg_" + i,
                    PrimitiveType.Cube,
                    wheelPivot,
                    pos,
                    new Vector3(0f, 0f, angleDeg + 90f),
                    new Vector3(segLength, 0.028f, 0.028f),
                    rimMat);
            }

            return wheelPivot;
        }

        private static void BuildEngineAndExhaust(Transform parent, KartMaterials mats)
        {
            Transform engine = CreatePivot("EngineBay", parent, new Vector3(0.24f, 0.16f, -0.44f));

            // Engine block
            CreatePrimitivePart("EngineBlock", PrimitiveType.Cube, engine, Vector3.zero, Vector3.zero, new Vector3(0.22f, 0.18f, 0.24f), mats.Metal);

            // Cylinder head cooling fins
            for (int i = 0; i < 4; i++)
            {
                CreatePrimitivePart(
                    "CoolingFin_" + i,
                    PrimitiveType.Cube,
                    engine,
                    new Vector3(0f, 0.11f + i * 0.032f, 0f),
                    Vector3.zero,
                    new Vector3(0.19f, 0.014f, 0.19f),
                    mats.Carbon);
            }

            // Fuel tank forward-left of engine
            CreatePrimitivePart("FuelTank", PrimitiveType.Cube, parent, new Vector3(-0.08f, 0.18f, -0.48f), Vector3.zero, new Vector3(0.22f, 0.15f, 0.22f), mats.Carbon);

            // Exhaust header pipe & rear muffler silencer
            CreatePrimitivePart("ExhaustHeader", PrimitiveType.Cylinder, parent, new Vector3(0.28f, 0.25f, -0.64f), new Vector3(84f, 0f, 0f), new Vector3(0.048f, 0.18f, 0.048f), mats.Exhaust);
            CreatePrimitivePart("ExhaustMuffler", PrimitiveType.Cylinder, parent, new Vector3(0.28f, 0.27f, -0.82f), new Vector3(90f, 0f, 0f), new Vector3(0.095f, 0.18f, 0.095f), mats.Exhaust);
            CreatePrimitivePart("ExhaustTip", PrimitiveType.Cylinder, parent, new Vector3(0.28f, 0.27f, -0.96f), new Vector3(90f, 0f, 0f), new Vector3(0.055f, 0.04f, 0.055f), mats.Carbon);
        }

        private static Transform BuildWheel(
            string name,
            Transform parent,
            Vector3 localPosition,
            float radius,
            float width,
            KartMaterials mats)
        {
            Transform wheelPivot = CreatePivot(name, parent, localPosition);

            // Rubber tyre
            CreatePrimitivePart(
                "Tyre",
                PrimitiveType.Cylinder,
                wheelPivot,
                Vector3.zero,
                new Vector3(0f, 0f, 90f),
                new Vector3(radius * 2f, width * 0.5f, radius * 2f),
                mats.Rubber);

            // Metallic rim hub
            float rimDiameter = radius * 1.15f;
            CreatePrimitivePart(
                "Rim",
                PrimitiveType.Cylinder,
                wheelPivot,
                Vector3.zero,
                new Vector3(0f, 0f, 90f),
                new Vector3(rimDiameter, width * 0.53f, rimDiameter),
                mats.Metal);

            // Red/white axle cap
            float capDiameter = radius * 0.42f;
            CreatePrimitivePart(
                "AxleCap",
                PrimitiveType.Cylinder,
                wheelPivot,
                Vector3.zero,
                new Vector3(0f, 0f, 90f),
                new Vector3(capDiameter, width * 0.56f, capDiameter),
                mats.LiveryRed);

            return wheelPivot;
        }

        private static Transform CreatePivot(string name, Transform parent, Vector3 localPosition)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        private static GameObject CreatePrimitivePart(
            string name,
            PrimitiveType type,
            Transform parent,
            Vector3 localPosition,
            Vector3 localEulerAngles,
            Vector3 localScale,
            Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(localEulerAngles);
            go.transform.localScale = localScale;

            // Remove collider so nothing interferes with PlayerKart's root BoxCollider/Rigidbody.
            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                Object.DestroyImmediate(col);
            }

            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        private static void DestroyChildIfExists(Transform parent, string childName)
        {
            Transform existing = parent.Find(childName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }
        }

        private static KartMaterials LoadOrCreateMaterials()
        {
            EnsureFolder("Assets/_Project");
            EnsureFolder("Assets/_Project/Art");
            EnsureFolder(MaterialsFolder);

            KartMaterials mats = new KartMaterials
            {
                LiveryRed = GetOrCreateMaterial("Mat_Kart_LiveryRed", new Color(0.78f, 0.08f, 0.11f), 0.15f, 0.78f),
                White = GetOrCreateMaterial("Mat_Kart_White", new Color(0.93f, 0.94f, 0.96f), 0.05f, 0.65f),
                Carbon = GetOrCreateMaterial("Mat_Kart_Carbon", new Color(0.11f, 0.12f, 0.14f), 0.25f, 0.38f),
                Metal = GetOrCreateMaterial("Mat_Kart_Metal", new Color(0.72f, 0.74f, 0.78f), 0.92f, 0.68f),
                Rubber = GetOrCreateMaterial("Mat_Kart_Rubber", new Color(0.05f, 0.05f, 0.06f), 0.0f, 0.18f),
                Seat = GetOrCreateMaterial("Mat_Kart_Seat", new Color(0.16f, 0.18f, 0.21f), 0.0f, 0.24f),
                Exhaust = GetOrCreateMaterial("Mat_Kart_Exhaust", new Color(0.36f, 0.28f, 0.21f), 0.85f, 0.45f)
            };

            AssetDatabase.SaveAssets();
            return mats;
        }

        private static Material GetOrCreateMaterial(string assetName, Color color, float metallic, float smoothness)
        {
            string path = $"{MaterialsFolder}/{assetName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null)
            {
                return mat;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            mat = new Material(shader) { name = assetName };
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }
            if (mat.HasProperty("_Color"))
            {
                mat.SetColor("_Color", color);
            }
            if (mat.HasProperty("_Metallic"))
            {
                mat.SetFloat("_Metallic", metallic);
            }
            if (mat.HasProperty("_Smoothness"))
            {
                mat.SetFloat("_Smoothness", smoothness);
            }
            else if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", smoothness);
            }

            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            int lastSlash = folderPath.LastIndexOf('/');
            if (lastSlash <= 0)
            {
                return;
            }

            string parent = folderPath.Substring(0, lastSlash);
            string newFolder = folderPath.Substring(lastSlash + 1);
            AssetDatabase.CreateFolder(parent, newFolder);
        }
    }
}
#endif
