using System;
using System.Collections.Generic;
using CarMatch.Domain;
using UnityEngine;

namespace CarMatch.Presentation
{
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField] private BoardCameraFit cameraFit;
        [SerializeField] private Transform rim;
        [SerializeField] private Transform roadBase;
        [SerializeField] private Transform roadPrefab;
        [SerializeField] private Transform wallPrefab;
        [SerializeField] private Transform exitPrefab;
        [SerializeField] private CarView carPrefab;
        [Tooltip("Theo thứ tự CarColor (Red, Blue, Green, Yellow, Purple)")]
        [SerializeField] private Material[] bodyColors;

        private readonly Dictionary<int, CarView> cars = new Dictionary<int, CarView>();
        private Transform content;

        internal event Action<int> CarPressed;

        internal static Vector3 World(Cell cell) => new Vector3(cell.X, 0f, cell.Y);
        internal CarView GetCar(int id) => cars[id];
        internal Color BodyColor(CarColor color) => bodyColors[(int)color].color;

        internal void RemoveCar(int id)
        {
            CarView car = cars[id];
            cars.Remove(id);
            car.gameObject.SetActive(false);
            Destroy(car.gameObject);
        }

        internal void Build(LevelDefinition level, PuzzleState state)
        {
            if (content)
            {
                // Destroy chỉ có hiệu lực cuối frame. Tắt collider cũ ngay khi đổi bàn.
                content.gameObject.SetActive(false);
                Destroy(content.gameObject);
            }
            cars.Clear();
            content = new GameObject("BoardContent").transform;
            content.SetParent(transform, false);

            int width = level.Width;
            int height = level.Height;
            cameraFit.Fit(width, height);
            ResizeBase(rim, width, height, 0.28f);
            ResizeBase(roadBase, width, height, 0.04f);

            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var tile = Instantiate(roadPrefab, World(new Cell(x, y)), Quaternion.identity, content);
                tile.localScale = new Vector3(0.976f, 1f, 0.976f);
            }

            foreach (Cell wall in level.Walls)
                Instantiate(wallPrefab, World(wall), Quaternion.identity, content);

            foreach (Cell exit in level.Exits)
            {
                float yaw = exit.Y == 0 ? 180f : exit.Y == height - 1 ? 0f :
                    exit.X == 0 ? -90f : 90f;
                Instantiate(exitPrefab, World(exit), Quaternion.Euler(0f, yaw, 0f), content);
            }

            foreach (int id in state.RemainingCarIds)
            {
                CarDefinition car = level.GetCar(id);
                CarView view = Instantiate(carPrefab, content);
                view.Bind(car, bodyColors[(int)car.Color], OnCarPressed);
                cars.Add(id, view);
            }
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
