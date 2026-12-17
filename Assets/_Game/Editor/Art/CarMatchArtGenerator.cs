using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CarMatch.Editor.Art
{
    public static class CarMatchArtGenerator
    {
        private const string Generated = "Assets/_Game/Art/Generated";
        private const string Prefabs = "Assets/_Game/Prefabs/Art";
        private const string ShaderName = "Universal Render Pipeline/Lit";

        [MenuItem("Tools/Park & Pop/Art/Generate Base Assets")]
        public static void GenerateBaseAssets()
        {
            var shader = Shader.Find(ShaderName);
            if (!shader)
                throw new InvalidOperationException($"Không tìm thấy shader {ShaderName}. Kiểm tra URP của dự án.");

            EnsureFolder("Materials");
            EnsureFolder("Meshes");
            EnsureFolder("Textures");
            EnsureFolder("Sprites");
            TrafficSprites.Generate(Generated + "/Sprites", RequireFreePath);

            Material Paint(string name, Color32 color, Color? emission = null) =>
                LoadOrCreate($"{Generated}/Materials/{name}.mat", () =>
                {
                    var material = new Material(shader) { name = name };
                    material.SetColor("_BaseColor", color);
                    material.SetFloat("_Smoothness", 0.28f);
                    if (emission.HasValue)
                    {
                        // URP 17 kiểm tra AnyEmissive khi nhập lại material.
                        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                        material.EnableKeyword("_EMISSION");
                        material.SetColor("_EmissionColor", emission.Value);
                    }
                    return material;
                });

            var red = Paint("CarBody_Red", new Color32(239, 83, 80, 255));
            Paint("CarBody_Blue", new Color32(66, 133, 233, 255));
            Paint("CarBody_Green", new Color32(101, 198, 93, 255));
            Paint("CarBody_Yellow", new Color32(255, 211, 78, 255));
            Paint("CarBody_Purple", new Color32(172, 112, 229, 255));
            var glass = Paint("Glass", new Color32(220, 232, 243, 255));
            // Kính khi tắt cần tối hơn lõi trắng ngay cả khi mỗi đèn chỉ còn vài pixel.
            var headlightLens = Paint("HeadlightLens", new Color32(105, 135, 164, 255), Color.white);
            var brakeLens = Paint("BrakeLens", new Color32(183, 37, 55, 255), new Color(1f, .11f, .055f));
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
            var readyMesh = LoadOrCreate($"{Generated}/Meshes/ReadyLights.asset", () => BuildReadyLights(lamp));
            // Trước đây hai đầu dùng chung mesh. Giữ nguyên kích thước và vị trí quầng đỏ.
            var rearMesh = LoadOrCreate($"{Generated}/Meshes/RearLights.asset", () =>
                BuildLampPair("RearLights", .162f, .296f, .124f, .252f, .409f));
            var ready = EffectMaterial("ReadyLights", Effect.Headlights);
            var tail = EffectMaterial("RearLights", Effect.TailLights);
            var ivory = Paint("TrafficIvory", new Color32(255, 245, 217, 255));
            var smoke = EffectMaterial("ExhaustSmoke", Effect.Smoke);
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
            if (!cube || !cylinder)
                throw new InvalidOperationException("Thiếu mesh Cube hoặc Cylinder tích hợp của Unity.");

            void AddWheels(Transform root)
            {
                const float radius = .11f;
                var extents = cylinder.bounds.extents;
                var scale = new Vector3(radius / extents.x, .05f / extents.y, radius / extents.z);
                foreach (int side in new[] { -1, 1 })
                foreach (int end in new[] { -1, 1 })
                {
                    string name = (end < 0 ? "Rear" : "Front") + "Wheel" + (side < 0 ? "Left" : "Right");
                    Part(root, name, cylinder, tire, new(side * .30f, radius, end * .228f), scale)
                        .localRotation = Quaternion.Euler(0, 0, 90);
                }
            }

            CreatePrefab("CrossTrafficVisual", root =>
            {
                // Xe ngà với cặp sọc đua xanh đậm. Mũi +Z giống CarVisual.
                Part(root, "Shell", body, ivory, Vector3.zero, Vector3.one);
                Part(root, "CabinGlass", cabin, windows, Vector3.zero, Vector3.one);
                var contact = Part(root, "ContactShadow", shadow, tire, Vector3.zero, Vector3.one);
                contact.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                AddWheels(root);
                foreach (int side in new[] { -1, 1 })
                {
                    string suffix = side < 0 ? "Left" : "Right";
                    Part(root, "Stripe" + suffix, cube, windows,
                        new(side * .062f, .452f, -.062f), new(.075f, .008f, .244f));
                    Part(root, "Headlight" + suffix, lamp, glass,
                        new(side * .162f, .214f, .373f), Vector3.one);
                    Part(root, "TailLight" + suffix, lamp, rear,
                        new(side * .173f, .21f, -.378f), new(.86f, 1, .86f));
                }
            });
            CreatePrefab("CarVisual", root =>
            {
                // Body là neo rung của phần thân. Bánh, bóng và bô giữ nguyên theo gốc.
                var chassis = Part(root, "Body", body, red, Vector3.zero, Vector3.one);
                Part(chassis, "CabinGlass", cabin, windows, Vector3.zero, Vector3.one);
                var lights = Part(chassis, "ReadyLights", readyMesh, ready, Vector3.zero, Vector3.one);
                var glow = lights.GetComponent<MeshRenderer>();
                glow.shadowCastingMode = ShadowCastingMode.Off;
                glow.receiveShadows = false;
                AddRearLights(lights, rearMesh, tail);
                lights.gameObject.SetActive(false);
                AddExhaust(root, smoke);
                var contact = Part(root, "ContactShadow", shadow, tire, Vector3.zero, Vector3.one);
                var renderer = contact.GetComponent<MeshRenderer>();
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                AddWheels(root);
                foreach (int side in new[] { -1, 1 })
                {
                    string suffix = side < 0 ? "Left" : "Right";
                    Part(chassis, "Headlight" + suffix, lamp, headlightLens, HeadlightPosition(side), Vector3.one);
                    Part(chassis, "TailLight" + suffix, lamp, brakeLens,
                        new(side * .173f, .21f, -.378f), new(.86f, 1, .86f));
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
            Debug.Log("Park & Pop hoàn tất. Chỉ tạo asset còn thiếu, giữ nguyên các file đã có.");
        }

        private static void AddRearLights(Transform lights, Mesh mesh, Material tail)
        {
            var rear = Part(lights, "RearLights", mesh, tail, Vector3.zero, Vector3.one);
            rear.localRotation = Quaternion.Euler(0, 180, 0);
            var renderer = rear.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static Vector3 HeadlightPosition(int side) => new(side * .162f, .214f, .373f);

        private static Mesh BuildReadyLights(Mesh lamp)
        {
            // Cùng neo với kính trên Body. Tâm UV nằm ngay trên mặt trên, cách 0,002 để tránh z-fighting.
            var right = HeadlightPosition(1);
            var bounds = lamp.bounds;
            return BuildLampPair("ReadyLights", right.x, right.y + bounds.max.y + .002f,
                .122f, right.z + bounds.min.z, right.z + bounds.max.z);
        }

        private static Mesh BuildLampPair(string name, float offset, float y, float halfWidth,
            float minZ, float maxZ)
        {
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            foreach (float x in new[] { -offset, offset })
            {
                vertices.Add(new(x - halfWidth, y, minZ));
                vertices.Add(new(x - halfWidth, y, maxZ));
                vertices.Add(new(x + halfWidth, y, maxZ));
                vertices.Add(new(x + halfWidth, y, minZ));
                uv.AddRange(new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right });
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7 }, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private enum Effect { Headlights, TailLights, Smoke }

        private static Texture2D BuildEffectTexture(string name, Effect effect)
        {
            const int size = 32;
            var mask = new Texture2D(size, size, TextureFormat.RGBA32, false)
                { name = name, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float r = new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f;
                var color = effect switch
                {
                    Effect.Headlights => Color.Lerp(Color.white, new Color32(242, 247, 255, 255),
                        Mathf.InverseLerp(.33f, .60f, r)),
                    Effect.TailLights => Color.Lerp(new Color(1, .88f, .82f), new Color(1, .035f, .09f),
                        Mathf.InverseLerp(.19f, .48f, r)),
                    _ => Color.white
                };
                float inner = effect == Effect.Headlights ? .62f : .6f;
                color.a = Mathf.SmoothStep(1, 0, Mathf.InverseLerp(inner, 1, r));
                mask.SetPixel(x, y, color);
            }
            mask.Apply(false);
            return mask;
        }

        private static Material EffectMaterial(string name, Effect effect)
        {
            string shaderName = effect == Effect.Smoke
                ? "Universal Render Pipeline/Particles/Unlit" : "Universal Render Pipeline/Unlit";
            var shader = Shader.Find(shaderName);
            if (!shader) throw new InvalidOperationException($"Thiếu shader {shaderName}.");
            var texture = LoadOrCreate($"{Generated}/Textures/{name}.asset", () => BuildEffectTexture(name, effect));
            return LoadOrCreate($"{Generated}/Materials/{name}.mat", () =>
            {
                var material = new Material(shader) { name = name, renderQueue = (int)RenderQueue.Transparent };
                material.SetTexture("_BaseMap", texture);
                // 03 tăng alpha lên 1 bằng MaterialPropertyBlock khi phanh.
                if (effect == Effect.TailLights) material.SetColor("_BaseColor", new Color(1, 1, 1, .64f));
                material.SetOverrideTag("RenderType", "Transparent");
                material.SetFloat("_Surface", 1);
                material.SetFloat("_ZWrite", 0);
                material.SetFloat("_SrcBlend", (int)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_DstBlendAlpha", (int)BlendMode.OneMinusSrcAlpha);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetShaderPassEnabled("ShadowCaster", false);
                return material;
            });
        }

        private static void AddExhaust(Transform root, Material smoke)
        {
            var nozzle = new GameObject("Exhaust").transform;
            nozzle.SetParent(root, false);
            nozzle.localPosition = new(.115f, .115f, -.41f);
            nozzle.localRotation = Quaternion.Euler(0, 180, 0);
            var particles = nozzle.gameObject.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = true;
            main.maxParticles = 6;
            main.startLifetime = .24f;
            main.startSpeed = .52f;
            main.startSize = new ParticleSystem.MinMaxCurve(.12f, .19f);
            main.startColor = (Color)new Color32(228, 239, 246, 185);
            // Hạt cũ ở lại đường khi xe rẽ. Chỉ hạt mới đi theo hướng bô.
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.radius = .018f;
            shape.angle = 12f;
            var emission = particles.emission;
            emission.rateOverTime = 18f;
            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.65f, .45f), new GradientAlphaKey(0, 1) });
            fade.color = gradient;
            var renderer = nozzle.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = smoke;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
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
