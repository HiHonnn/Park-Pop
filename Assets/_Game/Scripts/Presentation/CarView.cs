using System;
using System.Collections;
using System.Collections.Generic;
using CarMatch.Domain;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CarMatch.Presentation
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CarView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField] private MeshRenderer body;

        private Action<int> onPressed;
        internal int Id { get; private set; }

        internal void Bind(CarDefinition car, Material color, Action<int> pressed)
        {
            Id = car.Id;
            body.sharedMaterial = color;
            onPressed = pressed;
            Restore(car.Position);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                onPressed?.Invoke(Id);
        }

        internal void Restore(Cell cell)
        {
            transform.position = BoardView.World(cell);
            visualRoot.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        internal IEnumerator Shake()
        {
            const float duration = 0.26f;
            Vector3 start = visualRoot.localPosition;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                float t = elapsed / duration;
                float offset = 0.09f * (1f - t) * Mathf.Sin(4f * Mathf.PI * t);
                visualRoot.localPosition = start + Vector3.right * offset;
                yield return null;
            }
            visualRoot.localPosition = start;
        }

        internal IEnumerator Follow(IReadOnlyList<Cell> path)
        {
            // C02 trả cả ô xuất phát. Hoàn tất từng đoạn trước khi rẽ.
            const float unitsPerSecond = 7f;
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 target = BoardView.World(path[i]);
                Vector3 direction = target - BoardView.World(path[i - 1]);
                visualRoot.rotation = Quaternion.LookRotation(direction);
                while (transform.position != target)
                {
                    transform.position = Vector3.MoveTowards(transform.position, target,
                        unitsPerSecond * Time.deltaTime);
                    yield return null;
                }
                transform.position = target;
            }
        }
    }
}
