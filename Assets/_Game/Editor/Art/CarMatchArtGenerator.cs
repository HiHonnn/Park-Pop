using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CarMatch.Editor.Art
{
    public static class CarMatchArtGenerator
    {
        private const string Generated = "Assets/_Game/Art/Generated";
        private const string Prefabs = "Assets/_Game/Prefabs/Art";
        private const string ShaderName = "Universal Render Pipeline/Lit";

        [MenuItem("Tools/Car Match/Art/Generate Base Assets")]
        public static void GenerateBaseAssets()
        {
            var shader = Shader.Find(ShaderName);
            if (!shader)
                throw new InvalidOperationException($"Không tìm thấy shader {ShaderName}. Kiểm tra URP của dự án.");

            EnsureFolder("Materials");
            EnsureFolder("Meshes");

            Material Paint(string name, Color32 color) =>
                LoadOrCreate($"{Generated}/Materials/{name}.mat", () =>
                {
                    var material = new Material(shader) { name = name };
                    material.SetColor("_BaseColor", color);
                    material.SetFloat("_Smoothness", 0.28f);
                    return material;
                });

            var red = Paint("CarBody_Red", new Color32(239, 83, 80, 255));
            Paint("CarBody_Blue", new Color32(66, 133, 233, 255));
            Paint("CarBody_Green", new Color32(101, 198, 93, 255));
            Paint("CarBody_Yellow", new Color32(255, 211, 78, 255));
            Paint("CarBody_Purple", new Color32(172, 112, 229, 255));
            var glass = Paint("Glass", new Color32(220, 232, 243, 255));
            var tire = Paint("Tire", new Color32(52, 59, 81, 255));
            var road = Paint("Road", new Color32(75, 82, 106, 255));
            var wall = Paint("Wall", new Color32(240, 225, 201, 255));
            var body = LoadOrCreate($"{Generated}/Meshes/CarBody.asset", BuildBody);
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
            if (!cube || !cylinder)
                throw new InvalidOperationException("Thiếu mesh Cube hoặc Cylinder tích hợp của Unity.");

            CreatePrefab("CarVisual", root =>
            {
                Part(root, "Body", body, red, Vector3.zero, Vector3.one);
                Part(root, "CabinGlass", cube, glass, new(0, .34f, -.055f), new(.46f, .16f, .44f));
                // Chuẩn hóa theo mesh tích hợp trước khi xoay trục bánh từ Y sang X.
                const float radius = .11f;
                var extents = cylinder.bounds.extents;
                var wheelScale = new Vector3(radius / extents.x, .05f / extents.y, radius / extents.z);
                foreach (int side in new[] { -1, 1 })
                {
                    string suffix = side < 0 ? "Left" : "Right";
                    Part(root, "Headlight" + suffix, cube, glass,
                        new(side * .18f, .2675f, .375f), new(.11f, .065f, .07f));
                    foreach (int end in new[] { -1, 1 })
                    {
                        string axle = end < 0 ? "Rear" : "Front";
                        Part(root, axle + "Wheel" + suffix, cylinder, tire,
                            new(side * .30f, radius, end * .24f), wheelScale)
                            .localRotation = Quaternion.Euler(0, 0, 90);
                    }
                }
            });
            CreatePrefab("RoadTile", root =>
                Part(root, "Surface", cube, road, new(0, -.025f, 0), new(1, .05f, 1)));
            CreatePrefab("WallVisual", root =>
                Part(root, "Block", cube, wall, new(0, .15f, 0), new(.94f, .30f, .94f)));
            CreatePrefab("ExitVisual", root =>
            {
                // Đặt trên RoadTile, đỉnh chữ V hướng +Z.
                Part(root, "Left", cube, glass, new(-.12f, .012f, 0), new(.46f, .02f, .12f))
                    .localRotation = Quaternion.Euler(0, -45, 0);
                Part(root, "Right", cube, glass, new(.1624f, .012f, -.0424f), new(.34f, .02f, .12f))
                    .localRotation = Quaternion.Euler(0, 45, 0);
            });
            CreatePrefab("HolderSlotVisual", root =>
            {
                var rect = (RectTransform)root;
                rect.pivot = new(.5f, .5f);
                rect.sizeDelta = new(80, 80);
                var image = root.gameObject.AddComponent<Image>();
                image.color = new Color32(52, 59, 81, 255);
                image.raycastTarget = false;
            }, ui: true);
            Debug.Log("Car Match A01 hoàn tất. Chỉ tạo asset còn thiếu, giữ nguyên các file đã có.");
        }

        private static void EnsureFolder(string name)
        {
            string path = $"{Generated}/{name}";
            if (AssetDatabase.IsValidFolder(path)) return;
            RequireFreePath(path);
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(Generated, name)))
                throw new IOException($"Không tạo được thư mục {path}.");
        }

        private static void RequireFreePath(string path)
        {
            // Không thay thế cả file lỗi import hoặc .meta còn sót lại.
            if (File.Exists(path) || Directory.Exists(path) || File.Exists(path + ".meta"))
                throw new IOException($"Đường dẫn đã có dữ liệu, giữ nguyên để kiểm tra: {path}");
        }

        private static T LoadOrCreate<T>(string path, Func<T> create) where T : UnityEngine.Object
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing) return existing;
            RequireFreePath(path);
            var asset = create();
            AssetDatabase.CreateAsset(asset, path);
            if (!AssetDatabase.Contains(asset)) throw new IOException($"Không lưu được {path}.");
            return asset;
        }

        private static void CreatePrefab(string name, Action<Transform> build, bool ui = false)
        {
            string path = $"{Prefabs}/{name}.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path)) return;
            RequireFreePath(path);
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = ui ? new GameObject(name, typeof(RectTransform)) : new GameObject(name);
                SceneManager.MoveGameObjectToScene(root, scene);
                build(root.transform);
                PrefabUtility.SaveAsPrefabAsset(root, path, out bool saved);
                if (!saved) throw new IOException($"Không lưu được {path}.");
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static Transform Part(Transform parent, string name, Mesh mesh, Material material,
            Vector3 position, Vector3 scale)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }

        // Hai khối vát góc chung một submesh để đổi màu cả thân và nóc qua Body.
        private static Mesh BuildBody()
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            void Face(params Vector3[] points)
            {
                int start = vertices.Count;
                vertices.AddRange(points);
                for (int i = 2; i < points.Length; i++)
                {
                    triangles.Add(start);
                    triangles.Add(start + i - 1);
                    triangles.Add(start + i);
                }
            }

            void Shell(float x, float z, float centerZ, float bottom, float top, float corner, float bevel)
            {
                Vector3[] Ring(float y, float inset)
                {
                    float w = x - inset, d = z - inset;
                    float back = centerZ - d, front = centerZ + d;
                    return new Vector3[]
                    {
                        new(-w, y, back + corner), new(-w, y, front - corner),
                        new(-w + corner, y, front), new(w - corner, y, front),
                        new(w, y, front - corner), new(w, y, back + corner),
                        new(w - corner, y, back), new(-w + corner, y, back)
                    };
                }

                var low = Ring(bottom, 0);
                var rim = Ring(top - bevel, 0);
                var high = Ring(top, bevel);
                for (int i = 0; i < low.Length; i++)
                {
                    int j = (i + 1) % low.Length;
                    Face(low[i], low[j], rim[j], rim[i]);
                    Face(rim[i], rim[j], high[j], high[i]);
                }
                Face(high);
                Array.Reverse(low);
                Face(low);
            }

            Shell(.31f, .41f, 0, .085f, .29f, .085f, .035f);
            Shell(.245f, .15f, -.085f, .40f, .45f, .04f, .025f);
            var mesh = new Mesh { name = "CarBody" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
