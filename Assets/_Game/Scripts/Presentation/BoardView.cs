using System;
using System.Collections.Generic;
using CarMatch.Domain;
using CarMatch.Application;
using UnityEngine;

namespace CarMatch.Presentation
{
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField] private BoardCameraFit cameraFit;
        [SerializeField] private Transform crossTrafficPrefab;
        [SerializeField] private Transform rim;
        [SerializeField] private Transform roadBase;
        [SerializeField] private Transform roadPrefab;
        [SerializeField] private Transform wallPrefab;
        [SerializeField] private CarView carPrefab;
        [Tooltip("Theo thứ tự CarColor (Red, Blue, Green, Yellow, Purple)")]
        [SerializeField] private Material[] bodyColors;

        private readonly Dictionary<int, CarView> cars = new Dictionary<int, CarView>();
        private readonly List<CarView> ready = new List<CarView>();
        private readonly HashSet<int> legal = new HashSet<int>();
        private float engineAngle;
        private Transform content;
        private Transform crossing;
        private Bounds laneBounds;
        private CrossingClip crossingClip;
        private int width;
        internal Camera BoardCamera => cameraFit.GetComponent<Camera>();

        internal void BuildTraffic()
        {
            crossing = Instantiate(crossTrafficPrefab, Vector3.zero, Quaternion.LookRotation(Vector3.right), content);
            crossing.gameObject.SetActive(false);
            crossingClip = new CrossingClip(crossing, laneBounds);
            Bay.BuildStopLine(width);
        }

        internal void RenderTraffic(TrafficPhase phase, float progress)
        {
            bool visible = phase == TrafficPhase.Crossing;
            Bay.SetStopLine(visible || phase == TrafficPhase.Draining);
            if (visible)
            {
                // Mũi ở mép trái lúc vào, đuôi ra khỏi mép phải khi kết thúc.
                float half = (float)CarView.HalfLength;
                float x = -.5f - half + progress * (width + 2 * half);
                crossing.position = new Vector3(x, 0f, 1f);
                crossingClip.Move(x);
            }
            if (crossing.gameObject.activeSelf != visible)
                crossing.gameObject.SetActive(visible);
        }

        internal event Action<int> CarPressed;

        internal static Vector3 World(Cell cell) => new Vector3(cell.X, 0f, cell.Y);
        internal CarView GetCar(int id) => cars[id];
        internal ParkingBayView Bay { get; private set; }

#if UNITY_EDITOR
        internal bool IsReady(int id) => legal.Contains(id);
#endif

        internal void RefreshReady(LevelDefinition level, PuzzleState state)
        {
            legal.Clear();
            legal.UnionWith(Pathfinder.GetLegalMoves(level, state));
            ready.Clear();
            foreach (var pair in cars)
            {
                bool available = legal.Contains(pair.Key);
                pair.Value.SetReady(available);
                if (available)
                    ready.Add(pair.Value);
            }
        }

        internal void AnimateReady(float delta)
        {
            const float cycle = 2f * Mathf.PI;
            engineAngle = (engineAngle + delta * 2.5f * cycle) % cycle;
            foreach (CarView car in ready)
                car.Vibrate(engineAngle, delta);
        }

        internal void SetPlayback(bool paused, float speed)
        {
            foreach (CarView car in cars.Values)
                car.SetPlayback(paused, speed);
        }

        internal void RemoveCar(int id)
        {
            CarView car = cars[id];
            car.ClearEffects();
            cars.Remove(id);
            car.gameObject.SetActive(false);
            Destroy(car.gameObject);
        }

        private void OnDestroy() => crossingClip?.Release();

        internal void Clear()
        {
            crossingClip?.Release();
            crossingClip = null;
            foreach (CarView car in cars.Values)
                if (car != null)
                    car.ClearEffects();
            ready.Clear();
            legal.Clear();
            engineAngle = 0;
            if (content)
            {
                // Destroy chỉ có hiệu lực cuối frame. Tắt collider cũ ngay khi đổi bàn.
                content.gameObject.SetActive(false);
                Destroy(content.gameObject);
            }
            cars.Clear();
            Bay = null;
            crossing = null;
            content = null;
        }

        internal void Build(LevelDefinition level, PuzzleState state)
        {
            Clear();
            content = new GameObject("BoardContent").transform;
            content.SetParent(transform, false);

            var layout = new ParkingLayout(level.Width, level.Height);
            width = layout.Width;
            int height = layout.Height;
            cameraFit.Fit(width, height);
            ResizeBase(rim, width, height, 0.28f);
            ResizeBase(roadBase, width, height, 0.04f);

            Cell origin = layout.ToDisplay(new Cell(0, 0));
            int firstSlot = layout.Slot(0).X;
            int lastSlot = layout.Slot(ParkingBayView.Capacity - 1).X;
            // Làn ngang liền mặt, không có khe lưới hoặc collider cản xe.
            int laneY = origin.Y - 1;
            var lane = Instantiate(roadPrefab, new Vector3((width - 1) * .5f, 0f, laneY),
                Quaternion.identity, content);
            lane.localScale = new Vector3(width - .024f, 1f, .976f);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (y == laneY)
                    continue;
                Vector3 position = World(new Cell(x, y));
                var tile = Instantiate(roadPrefab, position, Quaternion.identity, content);
                tile.localScale = new Vector3(0.976f, 1f, 0.976f);
                bool padding = y >= origin.Y && (x < origin.X || x >= origin.X + level.Width
                    || y >= origin.Y + level.Height);
                if (padding || (y == 0 && (x < firstSlot || x > lastSlot)))
                    Instantiate(wallPrefab, position, Quaternion.identity, content);
            }

            foreach (Cell wall in level.Walls)
                Instantiate(wallPrefab, World(layout.ToDisplay(wall)), Quaternion.identity, content);

            Bay = content.gameObject.AddComponent<ParkingBayView>();
            var surface = lane.GetComponentInChildren<MeshRenderer>();
            laneBounds = surface.bounds;
            Bay.Build(layout, surface);

            foreach (int id in state.RemainingCarIds)
            {
                CarDefinition car = level.GetCar(id);
                CarView view = Instantiate(carPrefab, content);
                view.Bind(id, layout.ToDisplay(car.Position), bodyColors[(int)car.Color], OnCarPressed);
                cars.Add(id, view);
            }
            RefreshReady(level, state);
            Physics.SyncTransforms();
        }

        private void OnCarPressed(int id) => CarPressed?.Invoke(id);

        private static void ResizeBase(Transform part, int width, int height, float border)
        {
            part.position = new Vector3((width - 1) * 0.5f, part.position.y, (height - 1) * 0.5f);
            part.localScale = new Vector3(width + border, part.localScale.y, height + border);
        }
    }
}
