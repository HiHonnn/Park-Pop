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
        private const float ParkScale = .82f;
        internal int Id { get; private set; }

        internal void Bind(int id, Cell start, Material color, Action<int> pressed)
        {
            Id = id;
            body.sharedMaterial = color;
            onPressed = pressed;
            transform.position = BoardView.World(start);
        }

        internal void DisableSelection()
        {
            onPressed = null;
            GetComponent<BoxCollider>().enabled = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                onPressed?.Invoke(Id);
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
            // Đường hiển thị gồm cả ô xuất phát. Chỉ thu nhỏ ở đoạn vào ô đỗ.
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
                    if (i == path.Count - 1)
                        transform.localScale = Vector3.one * Mathf.Lerp(ParkScale, 1f,
                            Vector3.Distance(transform.position, target));
                    yield return null;
                }
                transform.position = target;
            }
            transform.localScale = Vector3.one * ParkScale;
        }

        private MaterialPropertyBlock pulse;

        internal void Pulse(float t)
        {
            pulse ??= new MaterialPropertyBlock();
            float flash = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 2f));
            pulse.SetColor("_BaseColor", Color.Lerp(body.sharedMaterial.color, Color.white, flash * .9f));
            body.SetPropertyBlock(pulse);
            float scale = ParkScale * (1f + .12f * flash) * Mathf.SmoothStep(1f, 0f, t * 2f - 1f);
            transform.localScale = Vector3.one * scale;
        }
    }
}
