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
            var windows = Paint("TintedGlass", new Color32(26, 66, 91, 255));
            var rear = Paint("TailLamp", new Color32(183, 37, 55, 255));
            var tire = Paint("Tire", new Color32(52, 59, 81, 255));
            var road = Paint("Road", new Color32(75, 82, 106, 255));
            var wall = Paint("Wall", new Color32(240, 225, 201, 255));
            Mesh Shape(string name, Action<ShapeBuilder> draw) =>
                LoadOrCreate($"{Generated}/Meshes/{name}.asset", () =>
                {
                    var builder = new ShapeBuilder();
                    draw(builder);
                    return builder.Finish(name);
                });

            // Thân và mui dùng chung slot màu 0. Kính nghiêng về sau để lộ nắp ca-pô.
            var body = Shape("CarBody", mesh =>
            {
                mesh.Shell(.305f, .41f, 0, .085f, .278f, .09f, .049f);
                mesh.Shell(.219f, .145f, -.062f, .398f, .45f, .05f, .024f);
            });
            var cabin = Shape("CabinGlass", mesh =>
                mesh.Shell(.263f, .254f, -.036f, .26f, .412f, .059f, .144f, .055f, .104f, -.026f));
            var lamp = Shape("Lamp", mesh => mesh.Shell(.064f, .037f, 0, 0, .071f, .018f, .009f));
            var shadow = Shape("ContactShadow", mesh =>
                mesh.Face(ShapeBuilder.Ring(.345f, .407f, 0, .003f, .124f)));
            var tile = Shape("RoadTile", mesh => mesh.Shell(.5f, .5f, 0, -.05f, 0, .025f, .009f));
            var block = Shape("WallBlock", mesh => mesh.Shell(.47f, .47f, 0, 0, .29f, .086f, .055f));
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
            if (!cube || !cylinder)
                throw new InvalidOperationException("Thiếu mesh Cube hoặc Cylinder tích hợp của Unity.");

            CreatePrefab("CarVisual", root =>
            {
                Part(root, "Body", body, red, Vector3.zero, Vector3.one);
                Part(root, "CabinGlass", cabin, windows, Vector3.zero, Vector3.one);
                var contact = Part(root, "ContactShadow", shadow, tire, Vector3.zero, Vector3.one);
                var renderer = contact.GetComponent<MeshRenderer>();
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                // Chuẩn hóa theo mesh tích hợp trước khi xoay trục bánh từ Y sang X.
                const float radius = .11f;
                var extents = cylinder.bounds.extents;
                var wheelScale = new Vector3(radius / extents.x, .05f / extents.y, radius / extents.z);
                foreach (int side in new[] { -1, 1 })
                {
                    string suffix = side < 0 ? "Left" : "Right";
                    Part(root, "Headlight" + suffix, lamp, glass,
                        new(side * .162f, .214f, .373f), Vector3.one);
                    Part(root, "TailLight" + suffix, lamp, rear,
                        new(side * .173f, .21f, -.378f), new(.86f, 1, .86f));
                    foreach (int end in new[] { -1, 1 })
                    {
                        string axle = end < 0 ? "Rear" : "Front";
                        Part(root, axle + "Wheel" + suffix, cylinder, tire,
                            new(side * .30f, radius, end * .228f), wheelScale)
                            .localRotation = Quaternion.Euler(0, 0, 90);
                    }
                }
            });
            CreatePrefab("RoadTile", root =>
                Part(root, "Surface", tile, road, Vector3.zero, Vector3.one));
            CreatePrefab("WallVisual", root =>
                Part(root, "Block", block, wall, Vector3.zero, Vector3.one));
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
            Debug.Log("Car Match hoàn tất. Chỉ tạo asset còn thiếu, giữ nguyên các file đã có.");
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

        // Mỗi mặt có đỉnh riêng để giữ cạnh rõ khi thu nhỏ ở góc camera chơi.
        private sealed class ShapeBuilder
        {
            private readonly List<Vector3> vertices = new();
            private readonly List<int> triangles = new();

            public void Face(params Vector3[] points)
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

            public static Vector3[] Ring(float w, float d, float centerZ, float y, float corner)
            {
                float back = centerZ - d, front = centerZ + d;
                return new Vector3[]
                {
                    new(-w, y, back + corner), new(-w, y, front - corner),
                    new(-w + corner, y, front), new(w - corner, y, front),
                    new(w, y, front - corner), new(w, y, back + corner),
                    new(w - corner, y, back), new(-w + corner, y, back)
                };
            }

            public void Shell(float x, float z, float centerZ, float bottom, float top,
                float corner, float bevel, float? insetX = null, float? insetZ = null, float offsetZ = 0)
            {
                var low = Ring(x, z, centerZ, bottom, corner);
                var rim = Ring(x, z, centerZ, top - bevel, corner);
                var high = Ring(x - (insetX ?? bevel), z - (insetZ ?? bevel), centerZ + offsetZ, top, corner);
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

            public Mesh Finish(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
