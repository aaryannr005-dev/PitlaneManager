#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace PitlaneManager.Editor
{
    /// <summary>
    /// Idempotent Editor utility that builds the outdoor club karting circuit,
    /// trackside safety barriers, pit garage area, vegetation, and late-morning lighting
    /// under a single CircuitEnvironment root while preserving Ground physics.
    /// Menu: Pitlane Manager -> Build Karting Circuit Only
    /// </summary>
    public static class CircuitEnvironmentBuilder
    {
        private const string RootName = "CircuitEnvironment";
        private const string GroundName = "Ground";
        private const string MaterialsFolder = "Assets/_Project/Art/Materials";
        private const string MeshesFolder = "Assets/_Project/Art/Meshes";
        private const string TrackMeshPath = MeshesFolder + "/Mesh_TrackAsphalt.asset";
        private const string TrackEdgeMeshPath = MeshesFolder + "/Mesh_TrackEdgeLines.asset";

        private const float TrackWidth = 9.0f;
        private const float TrackHalfWidth = TrackWidth * 0.5f;
        private const float TrackSurfaceY = 0.01f;
        private const float MarkingSurfaceY = 0.015f;
        private const float BarrierOffsetFromCenter = TrackHalfWidth + 2.5f; // 7.0m

        // Pit area layout on the -X (left) side of the main straight
        private const float PitPadXMin = -15.0f;
        private const float PitPadXMax = -4.5f;
        private const float PitPadZMin = -24.0f;
        private const float PitPadZMax = 28.0f;
        private const float PitOpeningEntryZ = -10.0f;
        private const float PitOpeningExitZ = 18.0f;

        private struct TrackSample
        {
            public Vector3 Position;
            public Vector3 Tangent;
            public Vector3 Right;
            public bool IsCorner;
            public int CornerIndex;
            public int TurnSign; // +1 = right turn, -1 = left turn, 0 = straight
            public float CornerT; // 0..1 progress along corner arc
        }

        private struct CornerArc
        {
            public int Index;
            public Vector3 Center;
            public float Radius;
            public float StartAngleRad;
            public float SweepAngleRad;
            public int TurnSign; // +1 = right, -1 = left
            public Vector3 EntryPoint;
            public Vector3 ExitPoint;
        }

        private sealed class MaterialPalette
        {
            public Material Grass;
            public Material Asphalt;
            public Material LineWhite;
            public Material KerbRed;
            public Material KerbWhite;
            public Material BarrierWhite;
            public Material BarrierRed;
            public Material FenceMetal;
            public Material TreeTrunk;
            public Material FoliageA;
            public Material FoliageB;
            public Material PitRoof;
        }

        [MenuItem("Pitlane Manager/Build Karting Circuit Only")]
        public static void BuildCircuitAndEnvironment()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (!activeScene.IsValid())
            {
                Debug.LogError("[CircuitEnvironmentBuilder] No active scene is loaded.");
                return;
            }

            EnsureAssetFolders();
            MaterialPalette palette = CreateOrUpdateMaterials();

            CleanupExistingRoot(activeScene);
            GameObject root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Create CircuitEnvironment");

            SetupGround(palette.Grass);

            List<TrackSample> centerline = BuildCircuitCenterline(out List<CornerArc> corners);

            BuildAsphaltTrack(root.transform, centerline, palette);
            BuildStartFinishAndGrid(root.transform, palette);
            BuildPitArea(root.transform, palette);
            BuildCornerKerbs(root.transform, corners, palette);
            BuildSafetyBarriers(root.transform, centerline, palette);
            BuildCatchFencing(root.transform, palette);
            BuildTreesAndVegetation(root.transform, centerline, palette);
            ConfigureSkyAndLighting();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(activeScene);

            Debug.Log(
                $"[CircuitEnvironmentBuilder] Built '{RootName}' in '{activeScene.path}' " +
                $"({centerline.Count} track sections, {corners.Count} corners).");
        }

        #region Folders & Materials

        private static void EnsureAssetFolders()
        {
            EnsureFolder("Assets", "_Project");
            EnsureFolder("Assets/_Project", "Art");
            EnsureFolder("Assets/_Project/Art", "Materials");
            EnsureFolder("Assets/_Project/Art", "Meshes");
        }

        private static void EnsureFolder(string parent, string folderName)
        {
            string combined = parent + "/" + folderName;
            if (!AssetDatabase.IsValidFolder(combined))
            {
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }

        private static MaterialPalette CreateOrUpdateMaterials()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            return new MaterialPalette
            {
                Grass = CreateOrUpdateMaterial("Mat_Env_Grass", shader, new Color(0.24f, 0.43f, 0.19f), 0f, 0.06f),
                Asphalt = CreateOrUpdateMaterial("Mat_Env_Asphalt", shader, new Color(0.16f, 0.17f, 0.19f), 0f, 0.18f),
                LineWhite = CreateOrUpdateMaterial("Mat_Env_LineWhite", shader, new Color(0.93f, 0.94f, 0.95f), 0f, 0.12f),
                KerbRed = CreateOrUpdateMaterial("Mat_Env_KerbRed", shader, new Color(0.78f, 0.13f, 0.13f), 0f, 0.25f),
                KerbWhite = CreateOrUpdateMaterial("Mat_Env_KerbWhite", shader, new Color(0.92f, 0.92f, 0.90f), 0f, 0.25f),
                BarrierWhite = CreateOrUpdateMaterial("Mat_Env_BarrierWhite", shader, new Color(0.88f, 0.88f, 0.85f), 0f, 0.22f),
                BarrierRed = CreateOrUpdateMaterial("Mat_Env_BarrierRed", shader, new Color(0.80f, 0.14f, 0.14f), 0f, 0.28f),
                FenceMetal = CreateOrUpdateMaterial("Mat_Env_FenceMetal", shader, new Color(0.46f, 0.49f, 0.53f), 0.65f, 0.45f),
                TreeTrunk = CreateOrUpdateMaterial("Mat_Env_TreeTrunk", shader, new Color(0.36f, 0.24f, 0.15f), 0f, 0.05f),
                FoliageA = CreateOrUpdateMaterial("Mat_Env_FoliageA", shader, new Color(0.18f, 0.37f, 0.16f), 0f, 0.08f),
                FoliageB = CreateOrUpdateMaterial("Mat_Env_FoliageB", shader, new Color(0.26f, 0.47f, 0.20f), 0f, 0.08f),
                PitRoof = CreateOrUpdateMaterial("Mat_Env_PitRoof", shader, new Color(0.23f, 0.29f, 0.36f), 0.35f, 0.38f)
            };
        }

        private static Material CreateOrUpdateMaterial(
            string matName,
            Shader shader,
            Color baseColor,
            float metallic,
            float smoothness)
        {
            string path = $"{MaterialsFolder}/{matName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool isNew = mat == null;

            if (isNew)
            {
                mat = new Material(shader) { name = matName };
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", baseColor);
            }
            if (mat.HasProperty("_Color"))
            {
                mat.SetColor("_Color", baseColor);
            }
            if (mat.HasProperty("_Metallic"))
            {
                mat.SetFloat("_Metallic", metallic);
            }
            if (mat.HasProperty("_Smoothness"))
            {
                mat.SetFloat("_Smoothness", smoothness);
            }
            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", smoothness);
            }

            if (isNew)
            {
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                EditorUtility.SetDirty(mat);
            }

            return mat;
        }

        #endregion

        #region Scene Cleanup & Ground

        private static void CleanupExistingRoot(Scene activeScene)
        {
            GameObject[] roots = activeScene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i] != null && roots[i].name == RootName)
                {
                    UnityEngine.Object.DestroyImmediate(roots[i]);
                }
            }

            GameObject stray = GameObject.Find(RootName);
            while (stray != null)
            {
                UnityEngine.Object.DestroyImmediate(stray);
                stray = GameObject.Find(RootName);
            }
        }

        private static void SetupGround(Material grassMaterial)
        {
            GameObject ground = GameObject.Find(GroundName);
            if (ground == null)
            {
                ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = GroundName;
                Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
            }

            ground.transform.position = Vector3.zero;
            ground.transform.rotation = Quaternion.identity;
            ground.transform.localScale = new Vector3(24f, 1f, 24f); // 240m x 240m

            MeshCollider meshCollider = ground.GetComponent<MeshCollider>();
            if (meshCollider == null)
            {
                meshCollider = ground.AddComponent<MeshCollider>();
            }
            meshCollider.enabled = true;
            meshCollider.isTrigger = false;

            MeshRenderer renderer = ground.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = grassMaterial;
                renderer.receiveShadows = true;
            }
        }

        #endregion

        #region Circuit Centerline Geometry

        private static List<TrackSample> BuildCircuitCenterline(out List<CornerArc> corners)
        {
            // Clockwise club karting circuit in XZ plane.
            // Edge 0 -> 1 is the main start/finish straight along X = 0 facing +Z,
            // so PlayerKart at (0, 0.5, 0) spawns squarely on the starting grid.
            Vector2[] controlPoints =
            {
                new Vector2(0f, -48f),   // C0: Final corner onto main straight
                new Vector2(0f, 56f),    // C1: Turn 1 (fast right-hander)
                new Vector2(56f, 56f),   // C2: North sweeper entry
                new Vector2(70f, 14f),   // C3: East hairpin entry
                new Vector2(36f, 0f),    // C4: Infield left-hand bend
                new Vector2(62f, -32f),  // C5: South-East corner
                new Vector2(36f, -54f)   // C6: Penultimate corner
            };

            float[] radii = { 16f, 16f, 16f, 14f, 13f, 14f, 15f };

            int count = controlPoints.Length;
            corners = new List<CornerArc>(count);

            for (int i = 0; i < count; i++)
            {
                Vector2 prev = controlPoints[(i - 1 + count) % count];
                Vector2 curr = controlPoints[i];
                Vector2 next = controlPoints[(i + 1) % count];

                Vector2 u1 = (prev - curr).normalized; // back toward incoming edge
                Vector2 u2 = (next - curr).normalized; // forward along outgoing edge

                float dot = Mathf.Clamp(Vector2.Dot(u1, u2), -0.9999f, 0.9999f);
                float interiorAngle = Mathf.Acos(dot);
                float radius = radii[i];
                float trim = radius / Mathf.Tan(interiorAngle * 0.5f);

                Vector2 entry2D = curr + u1 * trim;
                Vector2 exit2D = curr + u2 * trim;

                float cross = u1.x * u2.y - u1.y * u2.x;
                int turnSign = cross >= 0f ? 1 : -1; // +1 = right, -1 = left

                // Center lies along the interior angle bisector at distance R / sin(interiorAngle / 2)
                Vector2 bisector = (u1 + u2).normalized;
                float centerDist = radius / Mathf.Sin(interiorAngle * 0.5f);
                Vector2 center2D = curr + bisector * centerDist;

                Vector2 relEntry = entry2D - center2D;
                Vector2 relExit = exit2D - center2D;

                float startAngle = Mathf.Atan2(relEntry.y, relEntry.x);
                float endAngle = Mathf.Atan2(relExit.y, relExit.x);

                // In XZ where +Z is up on 2D map, right turn (clockwise) decreases polar angle,
                // while left turn (counter-clockwise) increases polar angle.
                float sweep = endAngle - startAngle;
                if (turnSign > 0)
                {
                    while (sweep > 0f) sweep -= Mathf.PI * 2f;
                    while (sweep < -Mathf.PI * 2f) sweep += Mathf.PI * 2f;
                }
                else
                {
                    while (sweep < 0f) sweep += Mathf.PI * 2f;
                    while (sweep > Mathf.PI * 2f) sweep -= Mathf.PI * 2f;
                }

                corners.Add(new CornerArc
                {
                    Index = i,
                    Center = new Vector3(center2D.x, 0f, center2D.y),
                    Radius = radius,
                    StartAngleRad = startAngle,
                    SweepAngleRad = sweep,
                    TurnSign = turnSign,
                    EntryPoint = new Vector3(entry2D.x, 0f, entry2D.y),
                    ExitPoint = new Vector3(exit2D.x, 0f, exit2D.y)
                });
            }

            List<TrackSample> samples = new List<TrackSample>(160);
            const float straightStepMeters = 6.0f;
            const float arcStepDegrees = 6.0f;

            for (int i = 0; i < count; i++)
            {
                CornerArc arc = corners[i];
                CornerArc nextArc = corners[(i + 1) % count];

                // 1. Sample corner arc
                float arcDegrees = Mathf.Abs(arc.SweepAngleRad) * Mathf.Rad2Deg;
                int arcSteps = Mathf.Max(6, Mathf.CeilToInt(arcDegrees / arcStepDegrees));
                for (int s = 0; s < arcSteps; s++)
                {
                    float t = (float)s / arcSteps;
                    float ang = arc.StartAngleRad + arc.SweepAngleRad * t;
                    Vector3 radial = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                    Vector3 pos = arc.Center + radial * arc.Radius;

                    // Derivative of (cos, sin) wrt angle * sign(sweep) gives forward tangent
                    float sweepSign = Mathf.Sign(arc.SweepAngleRad);
                    Vector3 tangent = new Vector3(-Mathf.Sin(ang) * sweepSign, 0f, Mathf.Cos(ang) * sweepSign).normalized;
                    Vector3 right = new Vector3(tangent.z, 0f, -tangent.x);

                    samples.Add(new TrackSample
                    {
                        Position = pos,
                        Tangent = tangent,
                        Right = right,
                        IsCorner = true,
                        CornerIndex = arc.Index,
                        TurnSign = arc.TurnSign,
                        CornerT = t
                    });
                }

                // 2. Sample straight segment from arc.ExitPoint to nextArc.EntryPoint
                Vector3 straightDelta = nextArc.EntryPoint - arc.ExitPoint;
                float straightLen = straightDelta.magnitude;
                if (straightLen > 0.25f)
                {
                    Vector3 tangent = straightDelta / straightLen;
                    Vector3 right = new Vector3(tangent.z, 0f, -tangent.x);
                    int straightSteps = Mathf.Max(2, Mathf.CeilToInt(straightLen / straightStepMeters));

                    for (int s = 0; s < straightSteps; s++)
                    {
                        float t = (float)s / straightSteps;
                        samples.Add(new TrackSample
                        {
                            Position = Vector3.Lerp(arc.ExitPoint, nextArc.EntryPoint, t),
                            Tangent = tangent,
                            Right = right,
                            IsCorner = false,
                            CornerIndex = -1,
                            TurnSign = 0,
                            CornerT = 0f
                        });
                    }
                }
            }

            return samples;
        }

        #endregion

        #region Asphalt Track & Markings

        private static void BuildAsphaltTrack(
            Transform parent,
            List<TrackSample> centerline,
            MaterialPalette palette)
        {
            Mesh asphaltMesh = BuildClosedRibbonMesh(
                "Mesh_TrackAsphalt",
                TrackMeshPath,
                centerline,
                -TrackHalfWidth,
                TrackHalfWidth,
                TrackSurfaceY);

            GameObject trackGo = new GameObject("TrackAsphalt");
            trackGo.transform.SetParent(parent, false);
            MeshFilter mf = trackGo.AddComponent<MeshFilter>();
            mf.sharedMesh = asphaltMesh;
            MeshRenderer mr = trackGo.AddComponent<MeshRenderer>();
            mr.sharedMaterial = palette.Asphalt;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = true;

            // Crisp thin white track-edge border strips (inner & outer edges) at Y = 0.015f
            Mesh edgeMesh = BuildTrackEdgeLinesMesh(centerline);
            GameObject edgeGo = new GameObject("TrackEdgeLines");
            edgeGo.transform.SetParent(parent, false);
            MeshFilter edgeMf = edgeGo.AddComponent<MeshFilter>();
            edgeMf.sharedMesh = edgeMesh;
            MeshRenderer edgeMr = edgeGo.AddComponent<MeshRenderer>();
            edgeMr.sharedMaterial = palette.LineWhite;
            edgeMr.shadowCastingMode = ShadowCastingMode.Off;
            edgeMr.receiveShadows = true;
        }

        private static Mesh BuildClosedRibbonMesh(
            string meshName,
            string assetPath,
            List<TrackSample> centerline,
            float leftOffset,
            float rightOffset,
            float yHeight)
        {
            int n = centerline.Count;
            int ringCount = n + 1; // duplicate seam vertex for clean UV wrapping
            Vector3[] vertices = new Vector3[ringCount * 2];
            Vector3[] normals = new Vector3[ringCount * 2];
            Vector2[] uvs = new Vector2[ringCount * 2];
            int[] triangles = new int[n * 6];

            float accumDist = 0f;
            float ribbonWidth = Mathf.Abs(rightOffset - leftOffset);

            for (int i = 0; i < ringCount; i++)
            {
                int idx = i % n;
                if (i > 0)
                {
                    int prevIdx = (i - 1) % n;
                    accumDist += Vector3.Distance(centerline[prevIdx].Position, centerline[idx].Position);
                }

                TrackSample s = centerline[idx];
                Vector3 leftPos = s.Position + s.Right * leftOffset;
                Vector3 rightPos = s.Position + s.Right * rightOffset;
                leftPos.y = yHeight;
                rightPos.y = yHeight;

                int vIdx = i * 2;
                vertices[vIdx] = leftPos;
                vertices[vIdx + 1] = rightPos;
                normals[vIdx] = Vector3.up;
                normals[vIdx + 1] = Vector3.up;

                float vCoord = accumDist / Mathf.Max(1f, ribbonWidth);
                uvs[vIdx] = new Vector2(0f, vCoord);
                uvs[vIdx + 1] = new Vector2(1f, vCoord);
            }

            for (int i = 0; i < n; i++)
            {
                int v00 = i * 2;
                int v01 = v00 + 1;
                int v10 = (i + 1) * 2;
                int v11 = v10 + 1;

                int tIdx = i * 6;
                triangles[tIdx] = v00;
                triangles[tIdx + 1] = v10;
                triangles[tIdx + 2] = v11;
                triangles[tIdx + 3] = v00;
                triangles[tIdx + 4] = v11;
                triangles[tIdx + 5] = v01;
            }

            return SaveOrUpdateMeshAsset(meshName, assetPath, vertices, triangles, normals, uvs);
        }

        private static Mesh BuildTrackEdgeLinesMesh(List<TrackSample> centerline)
        {
            const float lineWidth = 0.16f;
            const float edgeInset = 0.22f;
            int n = centerline.Count;
            int ringCount = n + 1;

            // 2 ribbons (left edge & right edge) => 4 vertices per ring
            Vector3[] vertices = new Vector3[ringCount * 4];
            Vector3[] normals = new Vector3[ringCount * 4];
            Vector2[] uvs = new Vector2[ringCount * 4];
            int[] triangles = new int[n * 12];

            float leftOuter = -TrackHalfWidth + edgeInset;
            float leftInner = leftOuter + lineWidth;
            float rightOuter = TrackHalfWidth - edgeInset;
            float rightInner = rightOuter - lineWidth;

            for (int i = 0; i < ringCount; i++)
            {
                int idx = i % n;
                TrackSample s = centerline[idx];
                int baseV = i * 4;

                Vector3 l0 = s.Position + s.Right * leftOuter;
                Vector3 l1 = s.Position + s.Right * leftInner;
                Vector3 r0 = s.Position + s.Right * rightInner;
                Vector3 r1 = s.Position + s.Right * rightOuter;

                l0.y = l1.y = r0.y = r1.y = MarkingSurfaceY;

                // Omit left edge white line across pit entry/exit opening so pit merge looks natural
                bool inPitMergeZone =
                    !s.IsCorner &&
                    Mathf.Abs(s.Position.x) < 1.0f &&
                    s.Position.z >= PitPadZMin &&
                    s.Position.z <= PitPadZMax;

                if (inPitMergeZone)
                {
                    l1 = l0; // collapse left edge strip cleanly inside pit merge
                }

                vertices[baseV] = l0;
                vertices[baseV + 1] = l1;
                vertices[baseV + 2] = r0;
                vertices[baseV + 3] = r1;

                for (int k = 0; k < 4; k++)
                {
                    normals[baseV + k] = Vector3.up;
                    uvs[baseV + k] = new Vector2(k % 2, i);
                }
            }

            for (int i = 0; i < n; i++)
            {
                int a = i * 4;
                int b = (i + 1) * 4;
                int t = i * 12;

                // Left edge strip
                triangles[t] = a;
                triangles[t + 1] = b;
                triangles[t + 2] = b + 1;
                triangles[t + 3] = a;
                triangles[t + 4] = b + 1;
                triangles[t + 5] = a + 1;

                // Right edge strip
                triangles[t + 6] = a + 2;
                triangles[t + 7] = b + 2;
                triangles[t + 8] = b + 3;
                triangles[t + 9] = a + 2;
                triangles[t + 10] = b + 3;
                triangles[t + 11] = a + 3;
            }

            return SaveOrUpdateMeshAsset("Mesh_TrackEdgeLines", TrackEdgeMeshPath, vertices, triangles, normals, uvs);
        }

        private static Mesh SaveOrUpdateMeshAsset(
            string meshName,
            string assetPath,
            Vector3[] vertices,
            int[] triangles,
            Vector3[] normals,
            Vector2[] uvs)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            bool isNew = mesh == null;

            if (isNew)
            {
                mesh = new Mesh { name = meshName };
            }
            else
            {
                mesh.Clear();
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.RecalculateBounds();

            if (isNew)
            {
                AssetDatabase.CreateAsset(mesh, assetPath);
            }
            else
            {
                EditorUtility.SetDirty(mesh);
            }

            return mesh;
        }

        private static void BuildStartFinishAndGrid(Transform parent, MaterialPalette palette)
        {
            GameObject markingsRoot = new GameObject("StartFinishMarkings");
            markingsRoot.transform.SetParent(parent, false);

            // Start/Finish checkered line right in front of the spawn point (Z = 4.0m)
            const float sfZ = 4.0f;
            const int cols = 12;
            const int rows = 2;
            float usableWidth = TrackWidth - 0.8f;
            float cellW = usableWidth / cols;
            float cellL = 0.65f;
            float startX = -usableWidth * 0.5f + cellW * 0.5f;

            for (int r = 0; r < rows; r++)
            {
                float z = sfZ + (r - 0.5f) * cellL;
                for (int c = 0; c < cols; c++)
                {
                    // Asphalt shows through for dark cells; create white tiles for checkerboard
                    if ((r + c) % 2 == 0)
                    {
                        float x = startX + c * cellW;
                        CreateFlatBox(
                            markingsRoot.transform,
                            $"SF_Check_{r}_{c}",
                            new Vector3(x, MarkingSurfaceY + 0.002f, z),
                            new Vector3(cellW, 0.004f, cellL),
                            Quaternion.identity,
                            palette.LineWhite,
                            withCollider: false);
                    }
                }
            }

            // Crisp white framing bars before and after the checkered band
            CreateFlatBox(
                markingsRoot.transform,
                "SF_BorderBack",
                new Vector3(0f, MarkingSurfaceY + 0.002f, sfZ - cellL - 0.12f),
                new Vector3(usableWidth, 0.004f, 0.16f),
                Quaternion.identity,
                palette.LineWhite,
                withCollider: false);

            CreateFlatBox(
                markingsRoot.transform,
                "SF_BorderFront",
                new Vector3(0f, MarkingSurfaceY + 0.002f, sfZ + cellL + 0.12f),
                new Vector3(usableWidth, 0.004f, 0.16f),
                Quaternion.identity,
                palette.LineWhite,
                withCollider: false);

            // Starting grid boxes (P1 centered around (0, 0, 0) where PlayerKart spawns)
            Vector3[] gridCenters =
            {
                new Vector3(0f, 0f, 0.6f),     // P1 (PlayerKart spawn)
                new Vector3(-2.1f, 0f, -3.2f), // P2
                new Vector3(2.1f, 0f, -6.2f),  // P3
                new Vector3(-2.1f, 0f, -9.2f)  // P4
            };

            for (int i = 0; i < gridCenters.Length; i++)
            {
                Vector3 gc = gridCenters[i];
                // Front bar of grid slot
                CreateFlatBox(
                    markingsRoot.transform,
                    $"GridSlot_{i + 1}_Front",
                    new Vector3(gc.x, MarkingSurfaceY + 0.001f, gc.z + 1.0f),
                    new Vector3(1.6f, 0.004f, 0.14f),
                    Quaternion.identity,
                    palette.LineWhite,
                    withCollider: false);

                // Side ticks of grid slot
                CreateFlatBox(
                    markingsRoot.transform,
                    $"GridSlot_{i + 1}_Left",
                    new Vector3(gc.x - 0.73f, MarkingSurfaceY + 0.001f, gc.z + 0.45f),
                    new Vector3(0.14f, 0.004f, 1.1f),
                    Quaternion.identity,
                    palette.LineWhite,
                    withCollider: false);

                CreateFlatBox(
                    markingsRoot.transform,
                    $"GridSlot_{i + 1}_Right",
                    new Vector3(gc.x + 0.73f, MarkingSurfaceY + 0.001f, gc.z + 0.45f),
                    new Vector3(0.14f, 0.004f, 1.1f),
                    Quaternion.identity,
                    palette.LineWhite,
                    withCollider: false);
            }
        }

        #endregion

        #region Pit Area & Garage Canopy

        private static void BuildPitArea(Transform parent, MaterialPalette palette)
        {
            GameObject pitRoot = new GameObject("PitArea");
            pitRoot.transform.SetParent(parent, false);

            // 1. Pit Lane Asphalt Pad (butts cleanly against X = -4.5 without overlapping TrackAsphalt)
            float pitWidth = PitPadXMax - PitPadXMin;   // 10.5m
            float pitLength = PitPadZMax - PitPadZMin;  // 52.0m
            float pitCenterX = (PitPadXMin + PitPadXMax) * 0.5f;
            float pitCenterZ = (PitPadZMin + PitPadZMax) * 0.5f;

            CreateFlatBox(
                pitRoot.transform,
                "PitLanePad",
                new Vector3(pitCenterX, TrackSurfaceY - 0.002f, pitCenterZ),
                new Vector3(pitWidth, 0.004f, pitLength),
                Quaternion.identity,
                palette.Asphalt,
                withCollider: false);

            // 2. White pit lane lane-guide & box markings
            CreateFlatBox(
                pitRoot.transform,
                "PitLaneGuideLine",
                new Vector3(-11.2f, MarkingSurfaceY, pitCenterZ),
                new Vector3(0.16f, 0.004f, pitLength - 6f),
                Quaternion.identity,
                palette.LineWhite,
                withCollider: false);

            // Dashed pit entry / exit boundary along X = -4.65
            for (float z = PitPadZMin + 1.5f; z < PitOpeningEntryZ - 0.5f; z += 3.2f)
            {
                CreateFlatBox(
                    pitRoot.transform,
                    $"PitEntryDash_{z:F0}",
                    new Vector3(-4.65f, MarkingSurfaceY, z),
                    new Vector3(0.16f, 0.004f, 1.8f),
                    Quaternion.identity,
                    palette.LineWhite,
                    withCollider: false);
            }

            for (float z = PitOpeningExitZ + 1.5f; z < PitPadZMax - 1.5f; z += 3.2f)
            {
                CreateFlatBox(
                    pitRoot.transform,
                    $"PitExitDash_{z:F0}",
                    new Vector3(-4.65f, MarkingSurfaceY, z),
                    new Vector3(0.16f, 0.004f, 1.8f),
                    Quaternion.identity,
                    palette.LineWhite,
                    withCollider: false);
            }

            // 3. Low Pit Wall dividing the main straight from the pit lane (with BoxColliders)
            float pitWallSegLen = 3.5f;
            int wallIdx = 0;
            for (float z = PitOpeningEntryZ; z < PitOpeningExitZ - 0.1f; z += pitWallSegLen)
            {
                float segEnd = Mathf.Min(z + pitWallSegLen, PitOpeningExitZ);
                float segLen = segEnd - z;
                Material mat = (wallIdx % 2 == 0) ? palette.BarrierWhite : palette.BarrierRed;

                CreateFlatBox(
                    pitRoot.transform,
                    $"PitWall_{wallIdx}",
                    new Vector3(-4.95f, 0.325f, (z + segEnd) * 0.5f),
                    new Vector3(0.55f, 0.65f, segLen + 0.05f),
                    Quaternion.identity,
                    mat,
                    withCollider: true);

                wallIdx++;
            }

            // 4. Pit Garage Canopy / Roof with Support Pillars (X = -21.5 to -13.8, Z = -10 to +14)
            GameObject canopyRoot = new GameObject("PitGarageCanopy");
            canopyRoot.transform.SetParent(pitRoot.transform, false);

            const float roofCenterX = -17.6f;
            const float roofCenterZ = 2.0f;
            const float roofWidth = 8.0f;
            const float roofLength = 26.0f;
            const float roofHeight = 3.65f;

            // Concrete garage floor apron behind the pit apron barrier
            CreateFlatBox(
                canopyRoot.transform,
                "PitGarageApron",
                new Vector3(-18.2f, TrackSurfaceY - 0.001f, roofCenterZ),
                new Vector3(6.4f, 0.004f, roofLength),
                Quaternion.identity,
                palette.BarrierWhite,
                withCollider: false);

            // Industrial slate blue-grey canopy roof
            CreateFlatBox(
                canopyRoot.transform,
                "CanopyRoof",
                new Vector3(roofCenterX, roofHeight, roofCenterZ),
                new Vector3(roofWidth, 0.24f, roofLength),
                Quaternion.identity,
                palette.PitRoof,
                withCollider: false);

            // Track-facing fascia accent stripe
            CreateFlatBox(
                canopyRoot.transform,
                "CanopyFascia",
                new Vector3(roofCenterX + roofWidth * 0.5f + 0.04f, roofHeight - 0.04f, roofCenterZ),
                new Vector3(0.12f, 0.32f, roofLength + 0.04f),
                Quaternion.identity,
                palette.KerbRed,
                withCollider: false);

            // Support pillars (2 rows x 4 columns, safely behind the pit apron barrier)
            float[] pillarX = { -16.1f, -20.8f };
            float[] pillarZ = { -9.5f, -1.8f, 5.8f, 13.5f };

            for (int ix = 0; ix < pillarX.Length; ix++)
            {
                for (int iz = 0; iz < pillarZ.Length; iz++)
                {
                    CreateFlatBox(
                        canopyRoot.transform,
                        $"PitPillar_{ix}_{iz}",
                        new Vector3(pillarX[ix], roofHeight * 0.5f, pillarZ[iz]),
                        new Vector3(0.30f, roofHeight, 0.30f),
                        Quaternion.identity,
                        palette.FenceMetal,
                        withCollider: true);
                }
            }

            // Low back service wall along the rear of the pit bays
            CreateFlatBox(
                canopyRoot.transform,
                "PitGarageBackWall",
                new Vector3(-21.1f, 1.0f, roofCenterZ),
                new Vector3(0.28f, 2.0f, roofLength - 0.6f),
                Quaternion.identity,
                palette.BarrierWhite,
                withCollider: true);
        }

        #endregion

        #region Corner Kerbs

        private static void BuildCornerKerbs(
            Transform parent,
            List<CornerArc> corners,
            MaterialPalette palette)
        {
            GameObject kerbsRoot = new GameObject("CornerKerbs");
            kerbsRoot.transform.SetParent(parent, false);

            const float kerbWidth = 0.85f;
            const float kerbHeight = 0.05f;
            const float kerbBlockLen = 1.45f;
            const float kerbRadialOffset = TrackHalfWidth + kerbWidth * 0.45f;

            for (int c = 0; c < corners.Count; c++)
            {
                CornerArc arc = corners[c];

                // Inner apex kerb along the full corner arc
                float innerRadius = arc.Radius - kerbRadialOffset;
                PlaceKerbArc(
                    kerbsRoot.transform,
                    $"Kerb_C{c}_Inner",
                    arc.Center,
                    innerRadius,
                    arc.StartAngleRad,
                    arc.SweepAngleRad,
                    kerbBlockLen,
                    kerbWidth,
                    kerbHeight,
                    palette);

                // Outer exit kerb along the second half + slight exit extension
                float outerRadius = arc.Radius + kerbRadialOffset;
                float exitStartAngle = arc.StartAngleRad + arc.SweepAngleRad * 0.45f;
                float exitSweep = arc.SweepAngleRad * 0.60f;
                PlaceKerbArc(
                    kerbsRoot.transform,
                    $"Kerb_C{c}_OuterExit",
                    arc.Center,
                    outerRadius,
                    exitStartAngle,
                    exitSweep,
                    kerbBlockLen,
                    kerbWidth,
                    kerbHeight,
                    palette);
            }
        }

        private static void PlaceKerbArc(
            Transform parent,
            string prefix,
            Vector3 center,
            float radius,
            float startAngleRad,
            float sweepAngleRad,
            float blockLength,
            float blockWidth,
            float blockHeight,
            MaterialPalette palette)
        {
            if (radius <= 1f)
            {
                return;
            }

            float arcLength = radius * Mathf.Abs(sweepAngleRad);
            int segmentCount = Mathf.Max(4, Mathf.RoundToInt(arcLength / blockLength));
            float actualLen = arcLength / segmentCount;
            float sweepSign = Mathf.Sign(sweepAngleRad);

            for (int i = 0; i < segmentCount; i++)
            {
                float t = (i + 0.5f) / segmentCount;
                float ang = startAngleRad + sweepAngleRad * t;
                Vector3 radial = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                Vector3 tangent = new Vector3(-Mathf.Sin(ang) * sweepSign, 0f, Mathf.Cos(ang) * sweepSign).normalized;

                Vector3 pos = center + radial * radius;
                pos.y = TrackSurfaceY + blockHeight * 0.5f;

                Quaternion rot = Quaternion.LookRotation(tangent, Vector3.up);
                Material mat = (i % 2 == 0) ? palette.KerbRed : palette.KerbWhite;

                CreateFlatBox(
                    parent,
                    $"{prefix}_{i}",
                    pos,
                    new Vector3(blockWidth, blockHeight, actualLen + 0.04f),
                    rot,
                    mat,
                    withCollider: false);
            }
        }

        #endregion

        #region Safety Barriers

        private static void BuildSafetyBarriers(
            Transform parent,
            List<TrackSample> centerline,
            MaterialPalette palette)
        {
            GameObject barriersRoot = new GameObject("SafetyBarriers");
            barriersRoot.transform.SetParent(parent, false);

            List<Vector3> innerLoop = new List<Vector3>(centerline.Count);
            List<Vector3> outerLoop = new List<Vector3>(centerline.Count);
            bool pitWrapInserted = false;

            for (int i = 0; i < centerline.Count; i++)
            {
                TrackSample s = centerline[i];
                // Clockwise loop: +Right points inward, -Right points outward
                innerLoop.Add(s.Position + s.Right * BarrierOffsetFromCenter);

                // On the main straight (-X side), skip the standard outer barrier across the pit lane
                // and route the outer perimeter cleanly around the pit lane pad instead.
                bool isMainStraightPitOpening =
                    !s.IsCorner &&
                    Mathf.Abs(s.Position.x) < 1.0f &&
                    s.Position.z >= PitPadZMin - 2.0f &&
                    s.Position.z <= PitPadZMax + 2.0f;

                if (!isMainStraightPitOpening)
                {
                    outerLoop.Add(s.Position - s.Right * BarrierOffsetFromCenter);
                }
                else if (!pitWrapInserted)
                {
                    // Insert the pit-side wrap-around waypoints once as we cross the pit opening
                    outerLoop.Add(new Vector3(-7.0f, 0f, PitPadZMin - 2.0f));
                    outerLoop.Add(new Vector3(-15.4f, 0f, PitPadZMin + 2.0f));
                    outerLoop.Add(new Vector3(-15.4f, 0f, PitPadZMax - 2.0f));
                    outerLoop.Add(new Vector3(-7.0f, 0f, PitPadZMax + 2.0f));
                    pitWrapInserted = true;
                }
            }

            PlaceBarrierPolyline(barriersRoot.transform, "InnerBarrier", innerLoop, palette);
            PlaceBarrierPolyline(barriersRoot.transform, "OuterBarrier", outerLoop, palette);
        }

        private static void PlaceBarrierPolyline(
            Transform parent,
            string prefix,
            List<Vector3> points,
            MaterialPalette palette)
        {
            const float targetSegmentLength = 3.2f;
            const float barrierWidth = 0.55f;
            const float barrierHeight = 0.85f;

            int colorIndex = 0;
            int n = points.Count;

            for (int i = 0; i < n; i++)
            {
                Vector3 a = points[i];
                Vector3 b = points[(i + 1) % n];
                Vector3 delta = b - a;
                delta.y = 0f;

                float dist = delta.magnitude;
                if (dist < 0.25f)
                {
                    continue;
                }

                Vector3 dir = delta / dist;
                Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
                int subCount = Mathf.Max(1, Mathf.RoundToInt(dist / targetSegmentLength));
                float segLen = dist / subCount;

                for (int s = 0; s < subCount; s++)
                {
                    float t = (s + 0.5f) / subCount;
                    Vector3 pos = Vector3.Lerp(a, b, t);
                    pos.y = barrierHeight * 0.5f;

                    Material mat = (colorIndex % 2 == 0) ? palette.BarrierRed : palette.BarrierWhite;
                    CreateFlatBox(
                        parent,
                        $"{prefix}_{colorIndex}",
                        pos,
                        new Vector3(barrierWidth, barrierHeight, segLen + 0.16f),
                        rot,
                        mat,
                        withCollider: true);

                    colorIndex++;
                }
            }
        }

        #endregion

        #region Catch Fencing

        private static void BuildCatchFencing(Transform parent, MaterialPalette palette)
        {
            GameObject fenceRoot = new GameObject("CatchFencing");
            fenceRoot.transform.SetParent(parent, false);

            // Lightweight catch fence directly behind the pit garage & main straight
            const float fenceX = -22.5f;
            const float zStart = -26.0f;
            const float zEnd = 32.0f;
            const float postSpacing = 4.0f;
            const float fenceHeight = 2.6f;

            float totalLen = zEnd - zStart;
            float centerZ = (zStart + zEnd) * 0.5f;

            int postCount = Mathf.FloorToInt(totalLen / postSpacing) + 1;
            for (int i = 0; i < postCount; i++)
            {
                float z = zStart + i * postSpacing;
                CreateFlatBox(
                    fenceRoot.transform,
                    $"FencePost_{i}",
                    new Vector3(fenceX, fenceHeight * 0.5f, z),
                    new Vector3(0.10f, fenceHeight, 0.10f),
                    Quaternion.identity,
                    palette.FenceMetal,
                    withCollider: false);
            }

            // Three horizontal tension rails
            float[] railHeights = { 1.0f, 1.75f, 2.48f };
            for (int r = 0; r < railHeights.Length; r++)
            {
                CreateFlatBox(
                    fenceRoot.transform,
                    $"FenceRail_{r}",
                    new Vector3(fenceX, railHeights[r], centerZ),
                    new Vector3(0.06f, 0.06f, totalLen),
                    Quaternion.identity,
                    palette.FenceMetal,
                    withCollider: false);
            }
        }

        #endregion

        #region Trees & Vegetation

        private static void BuildTreesAndVegetation(
            Transform parent,
            List<TrackSample> centerline,
            MaterialPalette palette)
        {
            GameObject vegRoot = new GameObject("TreesAndVegetation");
            vegRoot.transform.SetParent(parent, false);

            System.Random rng = new System.Random(202604);

            // Scatter trees and shrubs well outside the outer circuit perimeter
            const float minTrackClearance = 15.5f;
            const float minTreeSpacingSqr = 6.5f * 6.5f;
            const float groundBound = 108.0f;

            List<Vector2> placedTreeCoords = new List<Vector2>(48);
            int placedTrees = 0;
            int targetTrees = 44;
            int attempts = 0;

            while (placedTrees < targetTrees && attempts < 600)
            {
                attempts++;
                float x = NextRange(rng, -groundBound, groundBound);
                float z = NextRange(rng, -groundBound, groundBound);

                if (!IsOutsideCircuitAndPit(x, z, centerline, minTrackClearance))
                {
                    continue;
                }

                bool tooCloseToTree = false;
                for (int t = 0; t < placedTreeCoords.Count; t++)
                {
                    Vector2 prev = placedTreeCoords[t];
                    float dx = x - prev.x;
                    float dz = z - prev.y;
                    if (dx * dx + dz * dz < minTreeSpacingSqr)
                    {
                        tooCloseToTree = true;
                        break;
                    }
                }
                if (tooCloseToTree)
                {
                    continue;
                }

                float scale = NextRange(rng, 0.85f, 1.45f);
                BuildProceduralTree(vegRoot.transform, $"Tree_{placedTrees}", new Vector3(x, 0f, z), scale, rng, palette);
                placedTreeCoords.Add(new Vector2(x, z));
                placedTrees++;
            }

            int placedShrubs = 0;
            int targetShrubs = 30;
            attempts = 0;

            while (placedShrubs < targetShrubs && attempts < 500)
            {
                attempts++;
                float x = NextRange(rng, -groundBound, groundBound);
                float z = NextRange(rng, -groundBound, groundBound);

                if (!IsOutsideCircuitAndPit(x, z, centerline, 12.5f))
                {
                    continue;
                }

                float radius = NextRange(rng, 1.0f, 1.8f);
                Material foliageMat = (placedShrubs % 2 == 0) ? palette.FoliageA : palette.FoliageB;
                CreateFoliageSphere(
                    vegRoot.transform,
                    $"Shrub_{placedShrubs}",
                    new Vector3(x, radius * 0.32f, z),
                    new Vector3(radius * 1.25f, radius * 0.7f, radius * 1.25f),
                    foliageMat);

                placedShrubs++;
            }
        }

        private static bool IsOutsideCircuitAndPit(
            float x,
            float z,
            List<TrackSample> centerline,
            float minClearance)
        {
            // Keep clear of the pit lane & garage zone on -X
            if (x >= -26.5f && x <= 4.0f && z >= -30.0f && z <= 36.0f)
            {
                return false;
            }

            // Reject points inside the enclosed circuit bounding interior
            if (x > -6.0f && x < 74.0f && z > -58.0f && z < 60.0f)
            {
                // Keep infield open grass clean so sightlines across the circuit stay crisp
                return false;
            }

            Vector3 candidate = new Vector3(x, 0f, z);
            float minSqr = minClearance * minClearance;

            for (int i = 0; i < centerline.Count; i++)
            {
                if ((centerline[i].Position - candidate).sqrMagnitude < minSqr)
                {
                    return false;
                }
            }

            return true;
        }

        private static void BuildProceduralTree(
            Transform parent,
            string treeName,
            Vector3 worldPos,
            float scale,
            System.Random rng,
            MaterialPalette palette)
        {
            GameObject tree = new GameObject(treeName);
            tree.transform.SetParent(parent, false);
            tree.transform.position = worldPos;

            float trunkHeight = 1.6f * scale;
            float trunkRadius = 0.24f * scale;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, trunkHeight, 0f);
            trunk.transform.localScale = new Vector3(trunkRadius * 2f, trunkHeight, trunkRadius * 2f);
            RemoveCollider(trunk);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = palette.TreeTrunk;

            // 3 layered foliage spheres for natural silhouette without high poly count
            int layers = 3;
            for (int i = 0; i < layers; i++)
            {
                float yOffset = trunkHeight * 1.45f + i * 0.95f * scale;
                float xzOffset = (i == 1) ? 0.35f * scale : (i == 2 ? -0.25f * scale : 0f);
                float zOffset = (i == 1) ? -0.25f * scale : (i == 2 ? 0.20f * scale : 0f);
                float canopySize = (2.6f - i * 0.45f) * scale;

                Material mat = ((i + rng.Next(2)) % 2 == 0) ? palette.FoliageA : palette.FoliageB;
                CreateFoliageSphere(
                    tree.transform,
                    $"Foliage_{i}",
                    new Vector3(xzOffset, yOffset, zOffset),
                    new Vector3(canopySize, canopySize * 0.82f, canopySize),
                    mat);
            }
        }

        private static void CreateFoliageSphere(
            Transform parent,
            string name,
            Vector3 localPos,
            Vector3 localScale,
            Material material)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = name;
            sphere.transform.SetParent(parent, false);
            sphere.transform.localPosition = localPos;
            sphere.transform.localScale = localScale;
            RemoveCollider(sphere);

            MeshRenderer mr = sphere.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = material;
            }
        }

        #endregion

        #region Sky & Lighting

        private static void ConfigureSkyAndLighting()
        {
            Light directionalLight = null;
            GameObject dirGo = GameObject.Find("Directional Light");
            if (dirGo != null)
            {
                directionalLight = dirGo.GetComponent<Light>();
            }

            if (directionalLight == null)
            {
                Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
                for (int i = 0; i < lights.Length; i++)
                {
                    if (lights[i].type == LightType.Directional)
                    {
                        directionalLight = lights[i];
                        break;
                    }
                }
            }

            if (directionalLight != null)
            {
                directionalLight.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
                directionalLight.shadows = LightShadows.Soft;
                directionalLight.color = new Color(1.0f, 0.96f, 0.89f);
                directionalLight.intensity = 2.0f;
                directionalLight.useColorTemperature = true;
                directionalLight.colorTemperature = 5600f;
                RenderSettings.sun = directionalLight;
            }
            else
            {
                Debug.LogWarning("[CircuitEnvironmentBuilder] Directional Light not found in scene.");
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.54f, 0.68f, 0.88f);
            RenderSettings.ambientEquatorColor = new Color(0.45f, 0.52f, 0.60f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.24f, 0.19f);
            RenderSettings.ambientIntensity = 1.0f;
        }

        #endregion

        #region Helpers

        private static GameObject CreateFlatBox(
            Transform parent,
            string name,
            Vector3 localPosition,
            Vector3 localScale,
            Quaternion localRotation,
            Material material,
            bool withCollider)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPosition;
            box.transform.localRotation = localRotation;
            box.transform.localScale = localScale;

            if (!withCollider)
            {
                RemoveCollider(box);
            }

            MeshRenderer mr = box.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = material;
                if (localScale.y < 0.05f)
                {
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                }
            }

            return box;
        }

        private static void RemoveCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                UnityEngine.Object.DestroyImmediate(col);
            }
        }

        private static float NextRange(System.Random rng, float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }

        #endregion
    }
}
#endif
