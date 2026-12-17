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
        internal const float TurnStart = .58f;
        internal const float ParkScale = .82f;
        internal const double HalfLength = .41; // CarBody theo trục +Z, ô rộng 1.
        private bool shaking;
        private bool waiting;
        private float waitingTime;
        private bool inTransit;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private MeshRenderer headLeft, headRight, tailLeft, tailRight;
        private MaterialPropertyBlock lampTint;
        private bool isReady;
        private float brightness, brake;
        private float smokeDistance;
        private Quaternion entryHeading;
        private MaterialPropertyBlock pulse;
        private Transform chassis;
        private Vector3 restPosition;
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
            // Quầng cũ chỉ để so sánh trong Prefab Mode, kể cả khi đã lưu ở trạng thái bật.
            chassis.Find("ReadyLights").gameObject.SetActive(false);
            headLeft = chassis.Find("HeadlightLeft").GetComponent<MeshRenderer>();
            headRight = chassis.Find("HeadlightRight").GetComponent<MeshRenderer>();
            tailLeft = chassis.Find("TailLightLeft").GetComponent<MeshRenderer>();
            tailRight = chassis.Find("TailLightRight").GetComponent<MeshRenderer>();
            lampTint = new MaterialPropertyBlock();
            isReady = false;
            brightness = -1f;
            SetLights(0f, 0f);
            visualRoot.rotation = Quaternion.LookRotation(Vector3.back);
            exhaust = visualRoot.Find("CarVisual/Exhaust").GetComponent<ParticleSystem>();
            // Phát theo chiều dài đường của tâm xe, không theo chuyển động
            // của ống xả lúc xoay, rung hoặc dồn ô.
            var emission = exhaust.emission;
            emission.rateOverTime = 0;
            emission.rateOverDistance = 0;
            phaseOffset = (id % 997) * 2.399963f;
        }

        internal void SetReady(bool ready)
        {
            if (inTransit || isReady == ready)
                return;
            isReady = ready;
            SetLights(ready ? .12f : 0f, 0f);
            if (ready && shaking)
                visualRoot.localPosition = Vector3.zero;
            if (!ready)
                chassis.localPosition = restPosition;
        }

        private void SetLights(float intensity, float braking)
        {
            // Trong Editor cho phép tinh chỉnh HDR ngay khi đang xem xe chạy.
            // Player chỉ cập nhật các đèn có cường độ thay đổi.
            bool updateHead = UnityEngine.Application.isEditor || intensity != brightness;
            if (!updateHead && braking == brake)
                return;
            if (updateHead)
            {
                SetEmission(headLeft, intensity);
                SetEmission(headRight, intensity);
            }
            float tail = intensity * Mathf.Lerp(.2f, 1f, braking);
            SetEmission(tailLeft, tail);
            SetEmission(tailRight, tail);
            brightness = intensity;
            brake = braking;
        }

        private void SetEmission(MeshRenderer lens, float strength)
        {
            // Màu HDR của vật liệu là mức tối đa. Giữ giá trị tuyến tính và chỉ
            // thay cường độ trên từng renderer, không ghi vào material dùng chung.
            Color color = lens.sharedMaterial.GetColor(EmissionColor) * strength;
            color.a = 1f;
            lampTint.SetVector(EmissionColor, color);
            lens.SetPropertyBlock(lampTint);
        }

        internal void Vibrate(float angle, float delta)
        {
            SetLights(Mathf.MoveTowards(brightness, 1f, delta * 10f), 0f);
            Idle(angle);
        }

        private void Idle(float angle)
        {
            chassis.localPosition = restPosition + Vector3.right * (.004f * Mathf.Sin(angle + phaseOffset));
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
            inTransit = false;
            SetReady(false);
            emitting = false;
            exhaust.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        internal void DisableSelection()
        {
            // Giữ nguyên đèn qua RefreshReady ngay trong khung nhận lệnh.
            SetReady(true);
            inTransit = true;
            chassis.localPosition = restPosition;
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
            while (now() - began < duration && onPressed != null && !isReady)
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
            if (value)
            {
                Emit(false);
                waitingTime += delta;
                Idle(waitingTime * (5f * Mathf.PI));
            }
            else if (waiting)
            {
                waitingTime = 0;
                chassis.localPosition = restPosition;
            }
            waiting = value;
            SetLights(Mathf.MoveTowards(brightness, 1f, delta * 10f),
                Mathf.MoveTowards(brake, value ? 1f : 0f, delta * 10f));
        }

        internal void BeginEdge() => entryHeading = visualRoot.rotation;

        internal void Advance(Cell origin, Cell destination, Cell following, float fraction, bool stopping)
        {
            Vector3 target = BoardView.World(destination);
            Vector3 direction = target - BoardView.World(origin);
            Quaternion tangent = Quaternion.LookRotation(direction);
            // Giữ tâm xe trên đường đã cấp. Chia góc quay cho hai phía đỉnh,
            // lấy hướng thực ở đầu cạnh cả khi đích vừa đổi hoặc vừa nhả phanh.
            Quaternion heading = Quaternion.Slerp(entryHeading, tangent, Mathf.Clamp01(fraction / (1f - TurnStart)));
            if (following != destination && fraction > TurnStart)
            {
                Quaternion outgoing = Quaternion.LookRotation(BoardView.World(following) - target);
                // Thẳng đầu xe trước khi tới vạch, kể cả đường vào từ bên hông.
                float turn = stopping || (destination.Y == 2 && following.Y == 1) ? 1f : .5f;
                heading = Quaternion.Slerp(tangent, outgoing, turn * ((fraction - TurnStart) / (1f - TurnStart)));
            }
            visualRoot.rotation = heading;
            Vector3 after = target - direction * (1f - fraction);
            float distance = (after - transform.position).magnitude;
            transform.position = after;
            if (destination.Y == 0)
                transform.localScale = Vector3.one * Mathf.Lerp(ParkScale, 1f, after.z);

            if (destination.Y == 0 && fraction >= 1f)
            {
                emitting = false;
                exhaust.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                inTransit = false;
                SetReady(false);
                return;
            }
            if (distance > 0f)
            {
                Emit(true);
                smokeDistance += distance;
                const float spacing = .38f;
                int count = (int)(smokeDistance / spacing);
                if (count > 0)
                {
                    smokeDistance -= count * spacing;
                    exhaust.Emit(count);
                }
            }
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
