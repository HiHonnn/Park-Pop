using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CarMatch.Presentation
{
    // Làn chạy theo X, camera trực giao chỉ nghiêng quanh X. Đổi aspect và
    // orthographicSize không đổi hai mặt phẳng qua mép trong mặt đường.
    internal sealed class CrossingClip
    {
        private readonly Part[] parts;
        private readonly float left, right;
        private readonly Dictionary<Material, Material> edgeMaterials = new Dictionary<Material, Material>();

        internal CrossingClip(Transform car, Bounds lane)
        {
            left = lane.min.x;
            right = lane.max.x;
            var filters = car.GetComponentsInChildren<MeshFilter>(true);
            parts = new Part[filters.Length];
            var light = RenderSettings.sun;
            Vector3 ray = light ? light.transform.forward : Vector3.down;
            float slope = ray.y < -.01f ? ray.x / -ray.y : 0;
            for (int i = 0; i < filters.Length; i++)
            {
                var filter = filters[i];
                var material = filter.GetComponent<MeshRenderer>().sharedMaterial;
                if (!edgeMaterials.TryGetValue(material, out Material edge))
                {
                    // URP tạo SSAO từ DepthNormals trước khi tô màu. Loại riêng
                    // xe ở mép khỏi pass đó để bóng mềm không lan lên viền.
                    edge = new Material(material);
                    edge.SetShaderPassEnabled("DepthNormals", false);
                    edgeMaterials.Add(material, edge);
                }
                parts[i] = new Part(filter, car.position.x, edge, slope);
            }
        }

        internal void Move(float x)
        {
            foreach (Part part in parts)
                part.Show(left - x, right - x);
        }

        internal void Release()
        {
            foreach (Part part in parts)
                part.Release();
            foreach (Material material in edgeMaterials.Values)
                Object.Destroy(material);
        }

        // CrossTrafficVisual là cụm cứng, mỗi phần chỉ có một submesh.
        // Chiếu sẵn đỉnh lên trục làn, chỉ sinh tam giác khi biên đi qua phần đó.
        private sealed class Part
        {
            private readonly MeshFilter filter;
            private readonly Mesh source;
            private readonly Vector3[] positions, normals;
            private readonly Vector2[] uv;
            private readonly int[] indices;
            private readonly float[] along;
            private readonly float min, max;
            private Mesh cut;
            private List<Vector3> points, directions;
            private List<Vector2> coords;
            private List<int> triangles;

            private readonly MeshRenderer renderer;
            private readonly Material original, edgeMaterial;
            // SSAO của PC có bán kính 0,30. Chừa thêm 0,05 cho bộ lọc.
            private const float OcclusionMargin = .35f;
            // Chỉ lùi bóng chiếu. Với shadow map Mobile 1024, mức 0,08
            // còn chạm viền khoảng 3 px ở 52 px/ô trong tư thế nắng xiên.
            private const float ShadowMargin = .15f;
            private readonly Part shadow;
            private readonly bool projectsLeft;
            private bool atEdge;

            internal Part(MeshFilter filter, float origin, Material edgeMaterial, float slope)
                : this(filter, origin, 0f, null)
            {
                original = renderer.sharedMaterial;
                this.edgeMaterial = edgeMaterial;
                if (renderer.shadowCastingMode != ShadowCastingMode.On)
                    return;

                // Chỉ thay caster trong đoạn bóng có thể chiếu ra ngoài làn.
                // Phần nhìn và bóng tiếp xúc luôn cắt theo phương camera.
                projectsLeft = slope < 0;
                var caster = new GameObject("LaneShadow").AddComponent<MeshFilter>();
                caster.transform.SetParent(filter.transform, false);
                caster.sharedMesh = source;
                var proxy = caster.gameObject.AddComponent<MeshRenderer>();
                proxy.sharedMaterial = original;
                proxy.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                proxy.enabled = false;
                shadow = new Part(caster, origin, slope, this);
            }

            private Part(MeshFilter filter, float origin, float slope, Part geometry)
            {
                this.filter = filter;
                renderer = filter.GetComponent<MeshRenderer>();
                source = filter.sharedMesh;
                if (geometry != null)
                {
                    positions = geometry.positions;
                    normals = geometry.normals;
                    uv = geometry.uv;
                    indices = geometry.indices;
                }
                else if (source.isReadable)
                {
                    positions = source.vertices;
                    normals = source.normals;
                    uv = source.uv;
                    indices = source.triangles;
                }
                else
                {
                    Primitive(source.bounds.size.y > 1.5f, out positions, out normals, out indices);
                    uv = System.Array.Empty<Vector2>();
                }
                along = new float[positions.Length];
                min = float.PositiveInfinity;
                max = float.NegativeInfinity;
                for (int i = 0; i < positions.Length; i++)
                {
                    var p = filter.transform.TransformPoint(positions[i]);
                    along[i] = p.x - origin + slope * p.y;
                    min = Mathf.Min(min, along[i]);
                    max = Mathf.Max(max, along[i]);
                }
            }

            // Một số player không giữ bản CPU của primitive dựng sẵn. Hai sọc
            // hộp và bốn bánh trụ dùng màu phẳng, dựng lại đúng tiết diện khi cắt.
            private static void Primitive(bool wheel, out Vector3[] vertices,
                out Vector3[] normals, out int[] indices)
            {
                int sides = wheel ? 20 : 4;
                float radius = wheel ? .5f : Mathf.Sqrt(.5f);
                Vector3 up = Vector3.up * (wheel ? 1f : .5f);
                var points = new Vector3[sides * 12];
                var directions = new Vector3[points.Length];
                int n = 0;
                void Emit(Vector3 point, Vector3 normal)
                {
                    points[n] = point;
                    directions[n++] = normal;
                }
                Vector3 Point(int i)
                {
                    float angle = (i + (wheel ? 0 : .5f)) * (2 * Mathf.PI / sides);
                    return new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
                }
                for (int i = 0; i < sides; i++)
                {
                    Vector3 a = Point(i), b = Point(i + 1);
                    Vector3 na = (wheel ? a : a + b).normalized;
                    Vector3 nb = wheel ? b.normalized : na;
                    Emit(a - up, na);
                    Emit(a + up, na);
                    Emit(b - up, nb);
                    Emit(a + up, na);
                    Emit(b + up, nb);
                    Emit(b - up, nb);
                    Emit(-up, Vector3.down);
                    Emit(a - up, Vector3.down);
                    Emit(b - up, Vector3.down);
                    Emit(up, Vector3.up);
                    Emit(b + up, Vector3.up);
                    Emit(a + up, Vector3.up);
                }
                vertices = points;
                normals = directions;
                indices = new int[n];
                for (int i = 0; i < indices.Length; i++)
                    indices[i] = i;
            }

            internal void Show(float left, float right)
            {
                bool near = min < left + OcclusionMargin || max > right - OcclusionMargin;
                if (!near && !atEdge)
                    return;
                if (near != atEdge)
                {
                    atEdge = near;
                    renderer.sharedMaterial = near ? edgeMaterial : original;
                }
                if (shadow != null)
                {
                    bool guard = projectsLeft ? shadow.min < left + ShadowMargin
                        : shadow.max > right - ShadowMargin;
                    if (guard != shadow.renderer.enabled)
                    {
                        shadow.renderer.enabled = guard;
                        renderer.shadowCastingMode = guard ? ShadowCastingMode.Off : ShadowCastingMode.On;
                    }
                    if (guard)
                        shadow.Slice(left + ShadowMargin, right - ShadowMargin);
                }
                Slice(left, right);
            }

            private void Slice(float left, float right)
            {
                if (max <= left || min >= right)
                {
                    if (filter.sharedMesh)
                        filter.sharedMesh = null;
                    return;
                }
                if (min >= left && max <= right)
                {
                    if (filter.sharedMesh != source)
                        filter.sharedMesh = source;
                    return;
                }

                // Làn rộng hơn cả xe nên chỉ một biên có thể cắt tại một thời điểm.
                bool entering = min < left;
                float edge = entering ? left : right;
                if (!cut)
                {
                    cut = new Mesh { name = "Crossing slice" };
                    cut.MarkDynamic();
                    int capacity = indices.Length / 3 * 4;
                    points = new List<Vector3>(capacity);
                    directions = new List<Vector3>(capacity);
                    coords = new List<Vector2>(capacity);
                    triangles = new List<int>(indices.Length * 2);
                }
                points.Clear();
                directions.Clear();
                coords.Clear();
                triangles.Clear();
                for (int i = 0; i < indices.Length; i += 3)
                {
                    int start = points.Count;
                    int prev = indices[i + 2];
                    for (int j = i; j < i + 3; j++)
                    {
                        int next = indices[j];
                        float a = along[prev] - edge;
                        float b = along[next] - edge;
                        if (a * b < 0)
                            Add(prev, next, a / (a - b));
                        if (entering ? b >= 0 : b <= 0)
                            Add(next, next, 0);
                        prev = next;
                    }
                    for (int j = start + 2; j < points.Count; j++)
                    {
                        triangles.Add(start);
                        triangles.Add(j - 1);
                        triangles.Add(j);
                    }
                }

                cut.Clear();
                cut.SetVertices(points);
                cut.SetNormals(directions);
                if (coords.Count != 0)
                    cut.SetUVs(0, coords);
                cut.SetTriangles(triangles, 0, false);
                cut.bounds = source.bounds;
                if (filter.sharedMesh != cut)
                    filter.sharedMesh = cut;
            }

            private void Add(int i, int j, float t)
            {
                points.Add(Vector3.LerpUnclamped(positions[i], positions[j], t));
                directions.Add(Vector3.LerpUnclamped(normals[i], normals[j], t));
                if (uv.Length != 0)
                    coords.Add(Vector2.LerpUnclamped(uv[i], uv[j], t));
            }

            internal void Release()
            {
                shadow?.Release();
                if (cut)
                    Object.Destroy(cut);
            }
        }
    }
}
