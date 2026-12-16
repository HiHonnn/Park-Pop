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
        internal const float ParkScale = .82f;
        internal const double HalfLength = .41; // CarBody theo trục +Z, ô rộng 1.
        private bool shaking;
        private bool waiting;
        private float waitingTime;
        private MaterialPropertyBlock pulse;
        private Transform chassis;
        private Vector3 restPosition;
        private GameObject readyLights;
        private ParticleSystem exhaust;
        private bool emitting;
        private bool paused;
        private float phaseOffset;
        internal int Id { get; private set; }

        internal void Bind(int id, Cell start, Material color, Action<int> pressed)
        {
            Id = id;
            body.sharedMaterial = color;
            onPressed = pressed;
            transform.position = BoardView.World(start);
            chassis = body.transform;
            restPosition = chassis.localPosition;
            readyLights = chassis.Find("ReadyLights").gameObject;
            exhaust = visualRoot.Find("CarVisual/Exhaust").GetComponent<ParticleSystem>();
            phaseOffset = (id % 997) * 2.399963f;
        }

        internal void SetReady(bool ready)
        {
            if (readyLights.activeSelf == ready)
                return;
            readyLights.SetActive(ready);
            if (ready && shaking)
                visualRoot.localPosition = Vector3.zero;
            if (!ready)
                chassis.localPosition = restPosition;
        }

        internal void Vibrate(float angle)
        {
            chassis.localPosition = restPosition + Vector3.right * (.005f * Mathf.Sin(angle + phaseOffset));
        }

        private void Emit(bool value)
        {
            if (emitting == value)
                return;
            emitting = value;
            if (value)
                exhaust.Play(false);
            else
                exhaust.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        internal void SetPlayback(bool pause, float rate)
        {
            var main = exhaust.main;
            main.simulationSpeed = rate;
            if (paused == pause)
                return;
            paused = pause;
            if (pause)
            {
                if (emitting || exhaust.particleCount > 0)
                    exhaust.Pause(false);
            }
            else if (exhaust.isPaused)
            {
                exhaust.Play(false);
                // Khi chỉ còn hạt cũ, tiếp tục tuổi thọ nhưng không phát thêm.
                if (!emitting)
                    exhaust.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        internal void ClearEffects()
        {
            onPressed = null;
            SetReady(false);
            emitting = false;
            exhaust.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        internal void DisableSelection()
        {
            SetReady(false);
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

        internal IEnumerator Shake(Func<long> now)
        {
            if (shaking)
                yield break;
            shaking = true;
            const long duration = 260000;
            long began = now();
            Vector3 start = visualRoot.localPosition;
            while (now() - began < duration && onPressed != null && !readyLights.activeSelf)
            {
                float t = (now() - began) / (float)duration;
                float offset = 0.09f * (1f - t) * Mathf.Sin(4f * Mathf.PI * t);
                visualRoot.localPosition = start + Vector3.right * offset;
                yield return null;
                while (paused)
                    yield return null;
            }
            visualRoot.localPosition = start;
            shaking = false;
        }

        internal void ShowWaiting(bool value, float delta)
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
            Emit(false);
            waitingTime += delta;
            Tint(.3f + .18f * Mathf.Sin(waitingTime * 8f));
        }

        internal void Advance(Cell origin, Cell destination, float fraction)
        {
            Vector3 target = BoardView.World(destination);
            Vector3 before = BoardView.World(origin);
            visualRoot.rotation = Quaternion.LookRotation(target - before);
            Vector3 after = fraction >= 1f ? target : before + (target - before) * fraction;
            transform.position = after;
            bool reached = after.Equals(target);
            // Chỉ đường vào bãi gọi Advance. Dịch xe đã đỗ không bật lại khói.
            Emit(!before.Equals(after) && !(reached && destination.Y == 0));
            if (destination.Y == 0)
                transform.localScale = Vector3.one * Mathf.Lerp(ParkScale, 1f, after.z);
        }

#if UNITY_EDITOR
        internal void Highlight(bool value)
        {
            if (value)
                Tint(.48f);
            else
                body.SetPropertyBlock(null);
        }
#endif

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
