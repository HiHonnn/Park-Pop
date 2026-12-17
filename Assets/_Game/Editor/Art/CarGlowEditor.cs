using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace CarMatch.Editor.Art
{
    // Hai quad trên mỗi mesh. RearLights quay 180 độ quanh Y nên đảo cả X và Z
    // để các ô nhập và tay nắm luôn theo hệ tọa độ của Body.
    internal struct CarGlow
    {
        public Vector3 center;
        public float width, length, intensity;

        public static CarGlow Default(bool rear, bool right) => new()
        {
            center = new Vector3(right ? .162f : -.162f, rear ? .296f : .287f, rear ? -.3305f : .373f),
            width = rear ? .248f : .244f, length = rear ? .157f : .074f, intensity = 1f
        };

        private static Vector3 Convert(Vector3 point, bool rear) =>
            rear ? new Vector3(-point.x, point.y, -point.z) : point;

        public static CarGlow Read(Vector3[] vertices, Color[] colors, bool rear, bool right)
        {
            int i = right == rear ? 0 : 4;
            Color tint = colors.Length == 0 ? Color.white : colors[i];
            return new CarGlow
            {
                center = Convert((vertices[i] + vertices[i + 2]) * .5f, rear),
                width = vertices[i + 2].x - vertices[i].x,
                length = vertices[i + 2].z - vertices[i].z,
                intensity = tint.a * tint.r
            };
        }

        public void Write(Vector3[] vertices, Color[] colors, bool rear, bool right)
        {
            int i = right == rear ? 0 : 4;
            Vector3 origin = Convert(center, rear);
            Vector3 x = Vector3.right * (.5f * width);
            Vector3 z = Vector3.forward * (.5f * length);
            vertices[i] = origin - x - z;
            vertices[i + 1] = origin - x + z;
            vertices[i + 2] = origin + x + z;
            vertices[i + 3] = origin + x - z;
            // Dưới 1 giảm độ phủ, trên 1 tăng độ sáng vùng rìa. CarView vẫn
            // điều khiển _BaseColor cho từng xe khi khởi động và phanh.
            float gain = Mathf.Max(1f, intensity);
            var tint = new Color(gain, gain, gain, Mathf.Clamp01(intensity));
            for (int j = i; j < i + 4; j++) colors[j] = tint;
        }
    }

    [InitializeOnLoad]
    internal sealed class CarGlowEditor : EditorWindow
    {
        const string Prefab = "Assets/_Game/Prefabs/Art/CarVisual.prefab";
        const string Art = "Assets/_Game/Art/Generated/";
        const string VertexShader = "Universal Render Pipeline/Particles/Unlit";
        const string UndoLabel = "Chỉnh quầng đèn xe";
        static readonly string[] Sides = { "Đối xứng", "Trái", "Phải" };
        static int side;

        static CarGlowEditor()
        {
            UnityEditor.Editor.finishedDefaultHeaderGUI += DrawInspector;
            SceneView.duringSceneGui += DrawHandles;
        }

        [MenuItem("Tools/Park & Pop/Art/Chỉnh quầng đèn")]
        static void Open()
        {
            var window = GetWindow<CarGlowEditor>("Quầng đèn xe");
            window.minSize = new Vector2(310, 310);
        }

        void OnSelectionChange() => Repaint();
        void OnInspectorUpdate() => Repaint();

        // Giới hạn trong đúng Prefab Mode. Không ghi lên xe runtime, bản sao hoặc mesh tùy chỉnh.
        static bool Target(GameObject obj, out Mesh mesh, out Material material, out bool rear)
        {
            mesh = null;
            material = null;
            rear = false;
            if (!obj || EditorApplication.isPlayingOrWillChangePlaymode) return false;
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage == null || stage.assetPath != Prefab || !stage.prefabContentsRoot) return false;
            var front = stage.prefabContentsRoot.transform.Find("Body/ReadyLights");
            if (!front) return false;
            rear = obj.transform == front.Find("RearLights");
            if (!rear && obj.transform != front) return false;
            if (!obj.TryGetComponent<MeshFilter>(out var filter) ||
                !obj.TryGetComponent<MeshRenderer>(out var renderer)) return false;
            mesh = filter.sharedMesh;
            material = renderer.sharedMaterial;
            string name = rear ? "RearLights" : "ReadyLights";
            return mesh && mesh.isReadable && mesh.vertexCount == 8 && material &&
                AssetDatabase.GetAssetPath(mesh) == Art + "Meshes/" + name + ".asset" &&
                AssetDatabase.GetAssetPath(material) == Art + "Materials/" + name + ".mat" &&
                (material.shader.name == "Universal Render Pipeline/Unlit" || material.shader.name == VertexShader);
        }

        static void DrawInspector(UnityEditor.Editor editor)
        {
            if (editor.targets.Length != 1 || editor.target is not GameObject obj) return;
            if (Target(obj, out var mesh, out var material, out bool rear))
                DrawPanel(obj, mesh, material, rear);
        }

        void OnGUI()
        {
            var obj = Selection.activeGameObject;
            if (Target(obj, out var mesh, out var material, out bool rear))
                DrawPanel(obj, mesh, material, rear);
            else
                EditorGUILayout.HelpBox("Ngoài Play Mode, mở CarVisual.prefab và chọn Body → ReadyLights hoặc RearLights với mesh và vật liệu gốc.", MessageType.Info);
        }

        static void DrawPanel(GameObject obj, Mesh mesh, Material material, bool rear)
        {
            using var panel = new EditorGUILayout.VerticalScope(EditorStyles.helpBox);
            EditorGUILayout.LabelField(rear ? "Quầng đèn sau" : "Quầng đèn trước", EditorStyles.boldLabel);
            if (!obj.activeInHierarchy)
                EditorGUILayout.HelpBox("Bật ReadyLights để xem. Tắt lại sau khi chỉnh.", MessageType.Info);
            int next = GUILayout.Toolbar(side, Sides);
            if (next != side)
            {
                side = next;
                GUI.FocusControl(null);
                SceneView.RepaintAll();
            }
            bool right = side != 1;
            var glow = CarGlow.Read(mesh.vertices, mesh.colors, rear, right);
            EditorGUI.BeginChangeCheck();
            glow.center = EditorGUILayout.Vector3Field("Vị trí theo Body", glow.center);
            glow.width = EditorGUILayout.Slider("Chiều rộng X", glow.width, .005f, .5f);
            glow.length = EditorGUILayout.Slider("Chiều dài Z", glow.length, .005f, .5f);
            glow.intensity = EditorGUILayout.Slider("Độ sáng", glow.intensity, 0f, 2f);
            if (EditorGUI.EndChangeCheck()) Apply(mesh, material, rear, right, glow);
            if (side == 0)
                EditorGUILayout.LabelField("Lấy bên phải làm mẫu, phản chiếu qua X = 0.", EditorStyles.miniLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Mặc định U4"))
                    Apply(mesh, material, rear, right, CarGlow.Default(rear, right));
                if (GUILayout.Button("Lưu quầng đèn"))
                {
                    AssetDatabase.SaveAssetIfDirty(mesh);
                    AssetDatabase.SaveAssetIfDirty(material);
                }
            }
            EditorGUILayout.HelpBox("Áp dụng cho mọi màu xe. Kéo chấm trong Scene để di chuyển trên XZ. Ctrl+Z để hoàn tác.", MessageType.None);
        }

        static void DrawHandles(SceneView view)
        {
            var obj = Selection.activeGameObject;
            if (!obj || !obj.activeInHierarchy || !Target(obj, out var mesh, out var mat, out bool rear)) return;
            var vertices = mesh.vertices;
            var colors = mesh.colors;
            using var scope = new Handles.DrawingScope(PrefabStageUtility.GetCurrentPrefabStage()
                .prefabContentsRoot.transform.Find("Body").localToWorldMatrix);
            for (int i = 1; i <= 2; i++)
            {
                if (side != 0 && side != i) continue;
                bool right = i == 2;
                var glow = CarGlow.Read(vertices, colors, rear, right);
                float radius = HandleUtility.GetHandleSize(glow.center) * .07f;
                using var tint = new Handles.DrawingScope(Color.cyan);
                EditorGUI.BeginChangeCheck();
                glow.center = Handles.Slider2D(glow.center, Vector3.up, Vector3.right,
                    Vector3.forward, radius, Handles.DotHandleCap, Vector2.zero);
                if (EditorGUI.EndChangeCheck()) Apply(mesh, mat, rear, right, glow);
            }
        }

        static void Apply(Mesh mesh, Material material, bool rear, bool right, CarGlow glow)
        {
            var vertices = mesh.vertices;
            var colors = mesh.colors;
            bool needsColor = colors.Length != 0 || glow.intensity != 1f;
            var shader = needsColor ? Shader.Find(VertexShader) : null;
            if (needsColor && !shader)
            {
                Debug.LogError("Thiếu shader " + VertexShader);
                return;
            }
            if (colors.Length == 0)
            {
                colors = new Color[8];
                System.Array.Fill(colors, Color.white);
            }
            if (side == 0) glow.center.x = (right ? 1f : -1f) * Mathf.Abs(glow.center.x);
            glow.Write(vertices, colors, rear, right);
            if (side == 0)
            {
                glow.center.x *= -1f;
                glow.Write(vertices, colors, rear, !right);
            }

            Undo.RegisterCompleteObjectUndo(mesh, UndoLabel);
            mesh.vertices = vertices;
            if (needsColor) mesh.colors = colors;
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            if (needsColor && material.shader != shader)
            {
                // Shader URP Unlit thường bỏ qua màu đỉnh. Biến thể này nhân
                // màu đỉnh với cùng texture và _BaseColor, không cần thêm renderer.
                Undo.RegisterCompleteObjectUndo(material, UndoLabel);
                material.shader = shader;
                material.SetFloat("_ColorMode", 0f);
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_ZWrite", 0f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetOverrideTag("RenderType", "Transparent");
                material.renderQueue = (int)RenderQueue.Transparent;
                material.SetShaderPassEnabled("ShadowCaster", false);
                EditorUtility.SetDirty(material);
            }
            SceneView.RepaintAll();
        }
    }
}
