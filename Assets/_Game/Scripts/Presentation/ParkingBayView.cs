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
        // Tọa độ X theo phần triệu ô, giữ chính xác khi đổi đích giữa hai frame.
        private readonly Dictionary<int, long> parkedX = new Dictionary<int, long>();
        private const int SlideSpeed = 6;
        private readonly Dictionary<int, Slide> slides = new Dictionary<int, Slide>();

        // parkedX giữ lịch dồn. Nối đường cong từ vị trí và vận tốc thực
        // khi lệnh mới đổi đích, không bắt đầu lại từ tâm ô cũ.
        private struct Slide
        {
            internal long End;
            private long span;
            private double start, tangent, velocity;

            internal float Sample(long from, long to, long end, float currentX)
            {
                if (span == 0 || end != End)
                {
                    start = currentX * 1000000d;
                    End = end;
                    span = System.Math.Abs(end - from);
                    tangent = velocity * span;
                }
                double t = 1d - System.Math.Abs(end - to) / (double)span;
                double distance = End - start;
                velocity = (1 - t) * (6 * t * distance + (1 - 3 * t) * tangent) / span;
                return (float)((start + distance * t * t * (3 - 2 * t)
                    + tangent * t * (1 - t) * (1 - t)) / 1000000d);
            }
        }
        private MaterialPropertyBlock tint;
        private Material surface;
        private Mesh outline, signal, lanePaint, stopPaint;
        private GameObject stopLine;

        internal void BuildStopLine(int width)
        {
            stopPaint = StripedLine(width - .08f);
            var mark = AddSurface(transform, "StopLine", .018f);
            mark.transform.position = new Vector3((width - 1) * .5f, .018f, 1.47f);
            mark.sharedMesh = stopPaint;
            var renderer = mark.GetComponent<MeshRenderer>();
            renderer.sharedMaterials = new[] { surface, surface };
            tint.SetColor("_BaseColor", new Color32(233, 77, 72, 255));
            renderer.SetPropertyBlock(tint, 0);
            tint.SetColor("_BaseColor", new Color32(255, 249, 237, 255));
            renderer.SetPropertyBlock(tint, 1);
            stopLine = mark.gameObject;
            stopLine.SetActive(false);
        }

        internal void SetStopLine(bool closed)
        {
            if (stopLine.activeSelf != closed)
                stopLine.SetActive(closed);
        }

        internal void Build(ParkingLayout layout, MeshRenderer lane)
        {
            tint = new MaterialPropertyBlock();
            surface = lane.sharedMaterial;
            outline = Mark(false);
            signal = Mark(true);
            tint.SetColor("_BaseColor", new Color32(57, 67, 94, 255));
            lane.SetPropertyBlock(tint);
            lanePaint = LaneMark(layout.Width);
            var guide = AddSurface(transform, "LaneMark", .012f);
            guide.transform.position = lane.transform.position + Vector3.up * .012f;
            guide.sharedMesh = lanePaint;
            SetColor(guide, new Color32(166, 180, 193, 255));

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
            Destroy(lanePaint);
            Destroy(stopPaint);
        }

        internal Vector3 Target(int id) => anchors[reservations[id]].position;
        internal int ReservedIndex(int id) => reservations.TryGetValue(id, out int slot) ? slot : -1;
        internal bool IsParked(int id) => parked.ContainsKey(id);

        internal void Reserve(IReadOnlyList<int> order)
        {
            reservations.Clear();
            for (int i = 0; i < order.Count; i++)
                reservations.Add(order[i], i);

            ShowReservations(order);
        }

        internal void ShowReservations(IReadOnlyList<int> order)
        {
            for (int i = 0; i < Capacity; i++)
                ShowMark(i, i < order.Count && !parked.ContainsKey(order[i]));
        }

        internal void Arrive(CarView car, int physicalSlot)
        {
            parked.Add(car.Id, physicalSlot);
            parkedX.Add(car.Id, (long)anchors[physicalSlot].position.x * 1000000);
            ShowMark(reservations[car.Id], false);
            // Dùng lại bóng bo góc của CarVisual. Chỉ đổi bóng của instance đã đỗ.
            var source = car.transform.Find("VisualRoot/CarVisual/ContactShadow");
            var contact = AddSurface(car.transform, "ParkingShadow", .003f);
            contact.sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            contact.transform.localScale = new Vector3(1.10f, 1f, 1.06f);
            contact.transform.localPosition += Vector3.back * .035f;
            SetColor(contact, new Color32(32, 41, 61, 255));
            source.gameObject.SetActive(false);
        }

        // Lịch dịch dùng đơn vị phần triệu ô, không cộng dồn sai số theo frame.
        internal long SlideTimeUs()
        {
            long farthest = 0;
            foreach (var pair in parkedX)
            {
                long target = (long)Target(pair.Key).x * 1000000;
                farthest = System.Math.Max(farthest, System.Math.Abs(target - pair.Value));
            }
            return (farthest + SlideSpeed - 1) / SlideSpeed;
        }

        internal void AlignParked(BoardView board, long deltaUs, HashSet<int> moving)
        {
            foreach (var pair in reservations)
            {
                if (!parkedX.TryGetValue(pair.Key, out long x))
                    continue;
                Vector3 target = Target(pair.Key);
                long end = (long)target.x * 1000000;
                if (x == end)
                    continue;
                moving.Add(pair.Key);
                long from = x;
                long distance = deltaUs * SlideSpeed;
                x += System.Math.Sign(end - x) * System.Math.Min(System.Math.Abs(end - x), distance);
                parkedX[pair.Key] = x;
                Transform car = board.GetCar(pair.Key).transform;
                if (x == end)
                {
                    parked[pair.Key] = pair.Value;
                    slides.Remove(pair.Key);
                }
                else
                {
                    slides.TryGetValue(pair.Key, out Slide slide);
                    target.x = slide.Sample(from, x, end, car.position.x);
                    slides[pair.Key] = slide;
                }
                car.position = target;
            }
        }

        internal void RemoveMatch(BoardView board, IReadOnlyList<int> ids)
        {
            foreach (int id in ids)
            {
                parked.Remove(id);
                parkedX.Remove(id);
                slides.Remove(id);
                board.RemoveCar(id);
            }
        }

        private void ShowMark(int index, bool reserved)
        {
            MeshFilter mark = marks[index];
            mark.sharedMesh = reserved ? signal : outline;
            SetColor(mark, reserved ? new Color32(255, 194, 40, 255) : new Color32(251, 235, 196, 255));
        }

        private MeshFilter AddSurface(Transform parent, string label, float height)
        {
            var part = new GameObject(label, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.transform.localPosition = Vector3.up * height;
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = surface;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return part.GetComponent<MeshFilter>();
        }

        private void SetColor(MeshFilter filter, Color color)
        {
            tint.SetColor("_BaseColor", color);
            filter.GetComponent<MeshRenderer>().SetPropertyBlock(tint);
        }

        private static Mesh StripedLine(float length)
        {
            const float halfDepth = .07f;
            int bands = 2 * Mathf.RoundToInt(length / .85f);
            var vertices = new Vector3[2 * (bands + 1)];
            var red = new List<int>(bands * 3);
            var ivory = new List<int>(bands * 3);

            // Hai sọc kề nhau dùng chung cạnh chéo. Chỉ hai đầu ngoài cắt thẳng.
            for (int i = 0; i <= bands; i++)
            {
                float x = length * (i / (float)bands - .5f);
                float skew = i == 0 || i == bands ? 0f : halfDepth;
                int v = i * 2;
                vertices[v] = new Vector3(x - skew, 0f, -halfDepth);
                vertices[v + 1] = new Vector3(x + skew, 0f, halfDepth);
                if (i == bands)
                    break;

                var indices = i % 2 == 0 ? red : ivory;
                indices.AddRange(new[] { v, v + 1, v + 3, v, v + 3, v + 2 });
            }

            var mesh = new Mesh { name = "StopLine", vertices = vertices, subMeshCount = 2 };
            mesh.SetTriangles(red, 0);
            mesh.SetTriangles(ivory, 1);
            mesh.RecalculateNormals();
            return mesh;
        }

        private static Mesh LaneMark(int width)
        {
            var paint = new Paint();
            int half = width / 2;
            for (int x = -half; x <= half; x++)
                paint.Strip(x, 0f, .42f, .065f);
            return paint.Finish("Lane");
        }

        private static Mesh Mark(bool reserved)
        {
            var paint = new Paint();
            paint.Strip(0f, -.417f, .89f, .078f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * .41f;
                paint.Strip(side * .34f, .36f, .215f, .08f);
                if (reserved)
                {
                    for (int i = 0; i < 3; i++)
                        paint.Strip(x, -.30f + .29f * i, .095f, .19f);
                    for (int i = 0; i < 2; i++)
                        paint.Strip(side * .11f, -.11f + .25f * i, .34f, .11f, side * 36f);
                }
                else
                    paint.Strip(x, -.01f, .075f, .80f);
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
