#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CarMatch.Domain;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        // Lấy mẫu sau LateUpdate, gắn ảnh và tọa độ với cùng frame render.
        readonly Dictionary<int, Vector3> previous = new Dictionary<int, Vector3>();
        readonly HashSet<int> waited = new HashSet<int>();
        readonly List<string> frames = new List<string>();
        readonly HashSet<Vector2Int> walls = new HashSet<Vector2Int>();
        int previousFrame, previousSeq, concurrentFrames, renderCount;
        bool recording;
        string violation, lastStage, captureLabel, evidence;
        float closest;

        // Đo bốn mặt kính theo mức HDR của từng vật liệu. Tỉ lệ sau/trước
        // tách hiệu ứng phanh khỏi quá trình tăng sáng khi xe vừa mở đường.
        float CheckLitEnds(int id) => CheckLenses(id, true);

        float CheckLenses(int id, bool lit)
        {
            var body = Car(id).Find("VisualRoot/CarVisual/Body");
            Assert.That(body.Find("ReadyLights").gameObject.activeSelf, Is.False, "Quầng cũ phải tắt");
            var block = new MaterialPropertyBlock();
            float Intensity(string name)
            {
                var lamp = body.Find(name).GetComponent<MeshRenderer>();
                Assert.That(lamp.enabled && lamp.gameObject.activeInHierarchy, Is.True, lamp.name);
                Assert.That(lamp.sharedMaterial.IsKeywordEnabled("_EMISSION"), Is.True, name);
                Color peak = lamp.sharedMaterial.GetColor("_EmissionColor");
                Assert.That(peak.maxColorComponent, Is.Positive, name);
                lamp.GetPropertyBlock(block);
                Assert.That(block.HasVector("_EmissionColor"), Is.True, name);
                Color actual = block.GetVector("_EmissionColor");
                float strength = actual.maxColorComponent / peak.maxColorComponent;
                if (lit) Assert.That(strength, Is.Positive, name);
                else Assert.That(strength, Is.Zero, name);
                Assert.That(actual.r, Is.EqualTo(peak.r * strength).Within(.0001f), name);
                Assert.That(actual.g, Is.EqualTo(peak.g * strength).Within(.0001f), name);
                Assert.That(actual.b, Is.EqualTo(peak.b * strength).Within(.0001f), name);
                return strength;
            }

            float head = Intensity("HeadlightLeft");
            float tail = Intensity("TailLightLeft");
            Assert.That(Intensity("HeadlightRight"), Is.EqualTo(head).Within(.0001f));
            Assert.That(Intensity("TailLightRight"), Is.EqualTo(tail).Within(.0001f));
            Debug.Log($"Car {id} f={Time.frameCount} front={head:F3} rear={tail:F3}");
            return lit ? tail / head : 0f;
        }

        void StartRecording()
        {
            previous.Clear();
            waited.Clear();
            frames.Clear();
            previousFrame = -1;
            previousSeq = concurrentFrames = renderCount = 0;
            recording = false;
            violation = lastStage = captureLabel = null;
            closest = float.PositiveInfinity;
            string root = Environment.GetEnvironmentVariable("CARMATCH_QA_EVIDENCE");
            evidence = string.IsNullOrWhiteSpace(root) ? null : Path.Combine(root,
                TestContext.CurrentContext.Test.MethodName + "-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff"));
            if (evidence != null) Directory.CreateDirectory(evidence);
            RenderPipelineManager.endCameraRendering += OnRendered;
        }

        void StopRecording()
        {
            RenderPipelineManager.endCameraRendering -= OnRendered;
            recording = false;
            if (evidence == null) return;
            if (renderCount == 0) violation ??= "Missing render evidence";
            if (runTrace.Count > 0)
                File.WriteAllLines(Path.Combine(evidence, "run.csv"),
                    new[] { "generation,levelId,seq,vehicleId,activeUs,runPhase,event,queueDepth,assignedSlot,occupiedLaneCount,trafficStage,laneOwnerSeq,trafficRound" }
                        .Concat(runTrace));
            if (frames.Count == 0) return;
            frames.Insert(0, "frame\ttime\trealtime\tsession\tseq\tpresented\tstage\tid\tx\tz\tslot\tmoving\twaiting\tparked\tmatches");
            File.WriteAllLines(Path.Combine(evidence, "motion.tsv"), frames);
        }

        void Capture(string label)
        {
            captureLabel = label;
            Debug.Log($"Q1 {label} requested frame={Time.frameCount} t={Time.unscaledTimeAsDouble:F4} session={Session} seq={Seq}/{Presented}");
        }

        void OnRendered(ScriptableRenderContext context, Camera rendered)
        {
            if (rendered != camera || !target || rendered.targetTexture != target) return;
            try
            {
                if (recording && previousFrame != Time.frameCount) Sample();
                if (captureLabel == null) return;
                string label = captureLabel;
                captureLabel = null;
                if (evidence == null) return;

                var saved = RenderTexture.active;
                var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
                try
                {
                    RenderTexture.active = target;
                    image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                    string stamp = DateTime.UtcNow.ToString("yyyyMMddTHHmmss.fffZ", CultureInfo.InvariantCulture);
                    string name = $"{stamp}-f{Time.frameCount}-s{Session}-{Seq}-{label}.png";
                    File.WriteAllBytes(Path.Combine(evidence, name), image.EncodeToPNG());
                    renderCount++;
                }
                finally
                {
                    RenderTexture.active = saved;
                    UnityEngine.Object.Destroy(image);
                }
            }
            catch (Exception ex)
            {
                violation ??= ex.ToString();
                recording = false;
                captureLabel = null;
            }
        }

        void Watch()
        {
            previous.Clear();
            waited.Clear();
            previousFrame = -1;
            previousSeq = Presented;
            var layout = new ParkingLayout(Level.Width, Level.Height);
            walls.Clear();
            foreach (var wall in Level.Walls)
            {
                var cell = layout.ToDisplay(wall);
                walls.Add(new Vector2Int(cell.X, cell.Y));
            }
            lastStage = null;
            recording = true;
        }

        void Sample()
        {
            int frame = Time.frameCount;
            string stage = Stage;
            if (Presented < previousSeq || Presented > Seq || Pending != Seq - Presented || Pending > 7)
                violation ??= $"seq={Seq}/{Presented}, pending={Pending}, frame={frame}";
            previousSeq = Presented;
            if (lastStage != stage && (stage == "Matching" || stage == "Compacting" || stage == "Shifting"))
                captureLabel ??= stage;
            lastStage = stage;
            if (previousFrame >= 0 && frame != previousFrame + 1)
                violation ??= $"missing render samples: {previousFrame} -> {frame}";
            var points = new Dictionary<int, Vector3>();
            bool aMoved = false, bMoved = false;
            foreach (int id in Cars.Keys)
            {
                Vector3 p = Car(id).position;
                p.y = 0;
                if (walls.Contains(new Vector2Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.z))))
                    violation ??= $"wall id={id} frame={frame} position={p}";
                bool moving = Moving(id);
                bool waiting = Waiting(id);
                if (waiting) waited.Add(id);
                if (previousFrame == frame - 1 && previous.TryGetValue(id, out var old))
                {
                    float step = Vector3.Distance(old, p);
                    if (step > 1.01f) violation ??= $"jump id={id} frame={frame} distance={step}";
                    // Hai xe phải thực sự tiến dọc phần đường độc lập.
                    if (moving && old.z - p.z > .001f)
                    {
                        if (id == A) aMoved = true;
                        if (id == B) bMoved = true;
                    }
                }
                foreach (var pair in points)
                {
                    // Khoảng cách nhỏ nhất trên hai đoạn giữa hai mẫu, kể cả đổi chỗ ngược chiều.
                    Vector3 end = p - pair.Value;
                    float gap = end.magnitude;
                    if (previousFrame == frame - 1 && previous.TryGetValue(id, out var from)
                        && previous.TryGetValue(pair.Key, out var other))
                    {
                        Vector3 start = from - other, delta = end - start;
                        float t = delta.sqrMagnitude == 0 ? 0 :
                            Mathf.Clamp01(-Vector3.Dot(start, delta) / delta.sqrMagnitude);
                        gap = (start + delta * t).magnitude;
                    }
                    closest = Mathf.Min(closest, gap);
                    if (gap < .5f)
                        violation ??= $"overlap frame={frame} ids={pair.Key},{id} gap={gap} stage={stage}";
                }
                points.Add(id, p);
                if (evidence != null)
                    frames.Add(FormattableString.Invariant(
                        $"{frame}\t{Time.unscaledTimeAsDouble:F5}\t{Time.realtimeSinceStartupAsDouble:F5}\t{Session}\t{Seq}\t{Presented}\t{stage}\t{id}\t{p.x:F4}\t{p.z:F4}\t{Reserved(id)}\t{moving}\t{waiting}\t{Parked(id)}\t{Matches}"));
            }
            if (aMoved && bMoved)
            {
                concurrentFrames++;
                if (concurrentFrames <= 2) captureLabel ??= "parallel";
            }
            previous.Clear();
            foreach (var pair in points) previous.Add(pair.Key, pair.Value);
            previousFrame = frame;
        }

        void EndWatch()
        {
            recording = false;
            Assert.That(violation, Is.Null);
            Assert.That(previousFrame, Is.GreaterThanOrEqualTo(Time.frameCount - 2), "No recent render samples");
            Debug.Log($"Q1 observed minGap={closest:F3} parallel={concurrentFrames} waited={string.Join(",", waited)}");
        }

        void CheckTargets(params int[] order)
        {
            var active = Field<IDictionary>(Bay, "reservations");
            Assert.That(active.Count, Is.EqualTo(order.Length));
            for (int i = 0; i < order.Length; i++)
            {
                Assert.That(active[order[i]], Is.EqualTo(i));
                Assert.That(Reserved(order[i]), Is.EqualTo(i));
            }
        }
    }
}
#endif
