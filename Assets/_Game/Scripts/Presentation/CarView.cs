using System;
using System.Collections;
using CarMatch.Domain;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace CarMatch.Presentation
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CarView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField] private MeshRenderer body;

        private Action<int> onPressed;
        private const float ParkScale = .82f;
        private bool shaking;
        private bool waiting;
        private float waitingTime;
        private MaterialPropertyBlock pulse;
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
            visualRoot.localPosition = Vector3.zero;
            GetComponent<BoxCollider>().enabled = false;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal", EntryPoint = "CarMatch_TakeMousePress")]
        internal static extern int TakeMousePress();
#endif

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;
            // EventSystem đã chọn raycast trên cùng. Loại chuột mô phỏng từ touch.
            if (eventData is ExtendedPointerEventData pointer && pointer.device is Mouse mouse)
            {
                var touch = Touchscreen.current;
                if (!mouse.leftButton.wasPressedThisFrame || (touch != null &&
                    (touch.press.isPressed || touch.press.wasReleasedThisFrame)))
                    return;
#if UNITY_WEBGL && !UNITY_EDITOR
                // Sau đổi tab, Unity có thể báo nhấn dù DOM chỉ nhận mousemove.
                if (TakeMousePress() == 0)
                    return;
#endif
            }
            onPressed?.Invoke(Id);
        }

        internal IEnumerator Shake(Func<bool> paused)
        {
            if (shaking)
                yield break;
            shaking = true;
            const float duration = 0.26f;
            Vector3 start = visualRoot.localPosition;
            for (float elapsed = 0; elapsed < duration && onPressed != null; elapsed += Time.deltaTime)
            {
                float t = elapsed / duration;
                float offset = 0.09f * (1f - t) * Mathf.Sin(4f * Mathf.PI * t);
                visualRoot.localPosition = start + Vector3.right * offset;
                yield return null;
                while (paused())
                    yield return null;
            }
            visualRoot.localPosition = start;
            shaking = false;
        }

        internal void ShowWaiting(bool value)
        {
            if (!waiting && !value)
                return;
            waiting = value;
            if (!value)
            {
                waitingTime = 0;
                body.SetPropertyBlock(null);
                return;
            }
            waitingTime += Time.deltaTime;
            Tint(.3f + .18f * Mathf.Sin(waitingTime * 8f));
        }

        internal bool Advance(Cell destination, float distance)
        {
            Vector3 target = BoardView.World(destination);
            visualRoot.rotation = Quaternion.LookRotation(target - transform.position);
            transform.position = Vector3.MoveTowards(transform.position, target, distance);
            if (destination.Y == 0)
                transform.localScale = Vector3.one * Mathf.Lerp(ParkScale, 1f, transform.position.z);
            return transform.position.Equals(target);
        }

        private void Tint(float amount)
        {
            pulse ??= new MaterialPropertyBlock();
            pulse.SetColor("_BaseColor", Color.Lerp(body.sharedMaterial.color, Color.white, amount));
            body.SetPropertyBlock(pulse);
        }

        internal void Pulse(float t)
        {
            float flash = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 2f));
            Tint(flash * .9f);
            float scale = ParkScale * (1f + .12f * flash) * Mathf.SmoothStep(1f, 0f, t * 2f - 1f);
            transform.localScale = Vector3.one * scale;
        }
    }
}
