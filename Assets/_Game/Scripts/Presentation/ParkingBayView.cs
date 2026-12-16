using System.Collections;
using System.Collections.Generic;
using CarMatch.Domain;
using UnityEngine;
using UnityEngine.Rendering;

namespace CarMatch.Presentation
{
    public sealed class ParkingBayView : MonoBehaviour
    {
        internal const int Capacity = 7;
        private readonly Transform[] anchors = new Transform[Capacity];
        private readonly MeshFilter[] marks = new MeshFilter[Capacity];
        private readonly Dictionary<int, int> reservations = new Dictionary<int, int>();
        private readonly Dictionary<int, int> parked = new Dictionary<int, int>();
        private MaterialPropertyBlock tint;
        private Material surface;
        private Mesh outline, signal, shadow;

        internal void Build(ParkingLayout layout, Material material)
        {
            tint = new MaterialPropertyBlock();
            surface = material;
            outline = Mark(false);
            signal = Mark(true);
            shadow = new Paint().Strip(0f, 0f, .72f, .85f).Finish("Contact");

            for (int i = 0; i < Capacity; i++)
            {
                Transform anchor = new GameObject($"ParkingSlot{i + 1}").transform;
                anchor.SetParent(transform, false);
                anchor.position = BoardView.World(layout.Slot(i));
                anchors[i] = anchor;
                marks[i] = AddSurface(anchor, "Mark", .012f);
                ShowMark(i, false);
            }
        }

        private void OnDestroy()
        {
            Destroy(outline);
            Destroy(signal);
            Destroy(shadow);
        }

        internal Vector3 Target(int id) => anchors[reservations[id]].position;

        internal void Reserve(IReadOnlyList<int> order)
        {
            reservations.Clear();
            for (int i = 0; i < order.Count; i++)
                reservations.Add(order[i], i);

            for (int i = 0; i < Capacity; i++)
                ShowMark(i, i < order.Count && !parked.ContainsKey(order[i]));
        }

        internal void Arrive(CarView car)
        {
            int slot = reservations[car.Id];
            parked.Add(car.Id, slot);
            ShowMark(slot, false);
            var contact = AddSurface(car.transform, "ParkingShadow", .006f);
            contact.sharedMesh = shadow;
            SetColor(contact, new Color32(24, 33, 51, 255));
        }

        // Cùng nội suy từ hàng đã đỗ tới thứ tự mới. Thứ tự tương đối không đổi,
        // nên khoảng cách giữa hai xe luôn ít nhất một ô kể cả khi dồn ba ô.
        internal IEnumerator AlignParked(BoardView board)
        {
            int distance = 0;
            foreach (var pair in parked)
                distance = Mathf.Max(distance, Mathf.Abs(reservations[pair.Key] - pair.Value));
            if (distance == 0)
                yield break;

            float duration = .12f + distance * .06f;
            for (float time = 0; time < duration; time += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / duration);
                foreach (var pair in parked)
                    board.GetCar(pair.Key).transform.position =
                        Vector3.Lerp(anchors[pair.Value].position, Target(pair.Key), t);
                yield return null;
            }
            foreach (var pair in reservations)
            {
                if (!parked.ContainsKey(pair.Key))
                    continue;
                parked[pair.Key] = pair.Value;
                board.GetCar(pair.Key).transform.position = Target(pair.Key);
            }
        }

        internal IEnumerator Match(BoardView board, IReadOnlyList<int> ids)
        {
            const float duration = .38f;
            for (float time = 0; time < duration; time += Time.deltaTime)
            {
                foreach (int id in ids)
                    board.GetCar(id).Pulse(time / duration);
                yield return null;
            }
            foreach (int id in ids)
            {
                parked.Remove(id);
                board.RemoveCar(id);
            }
        }

        private void ShowMark(int index, bool reserved)
        {
            MeshFilter mark = marks[index];
            mark.sharedMesh = reserved ? signal : outline;
            SetColor(mark, reserved ? new Color32(255, 191, 42, 255) : new Color32(255, 242, 201, 255));
        }

        private MeshFilter AddSurface(Transform parent, string label, float height)
        {
            var part = new GameObject(label, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.transform.localPosition = Vector3.up * height;
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = surface;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return part.GetComponent<MeshFilter>();
        }

        private void SetColor(MeshFilter filter, Color color)
        {
            tint.SetColor("_BaseColor", color);
            filter.GetComponent<MeshRenderer>().SetPropertyBlock(tint);
        }

        private static Mesh Mark(bool reserved)
        {
            var paint = new Paint();
            paint.Strip(0f, -.417f, .88f, .066f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * .41f;
                paint.Strip(side * .35f, .36f, .18f, .065f);
                if (reserved)
                {
                    for (int i = 0; i < 3; i++)
                        paint.Strip(x, -.30f + .29f * i, .08f, .20f);
                    for (int i = 0; i < 2; i++)
                        paint.Strip(side * .10f, -.11f + .23f * i, .30f, .10f, side * 36f);
                }
                else
                    paint.Strip(x, -.01f, .06f, .80f);
            }
            return paint.Finish(reserved ? "Reserved" : "Bay");
        }

        // Mỗi kiểu vạch chỉ dùng một mesh dùng chung cho cả bảy ô.
        private sealed class Paint
        {
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<int> triangles = new List<int>();

            internal Paint Strip(float x, float z, float width, float depth, float degrees = 0f)
            {
                int i = vertices.Count;
                var center = new Vector3(x, 0f, z);
                var rotation = Quaternion.Euler(0f, -degrees, 0f);
                Vector3 right = rotation * Vector3.right * (width * .5f);
                Vector3 up = rotation * Vector3.forward * (depth * .5f);
                vertices.Add(center - right - up);
                vertices.Add(center - right + up);
                vertices.Add(center + right + up);
                vertices.Add(center + right - up);
                triangles.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
                return this;
            }

            internal Mesh Finish(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
                return mesh;
            }
        }
    }
}
