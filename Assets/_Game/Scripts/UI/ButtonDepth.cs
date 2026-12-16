using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CarMatch.UI
{
    // Bóng nằm trong 5 px cuối của ButtonFrame. Khi nhấn chỉ dịch phần vẽ,
    // giữ nguyên RectTransform nhận sự kiện, kể cả khi kéo trong ScrollRect.
    internal sealed class ButtonDepth : BaseMeshEffect, IPointerDownHandler, IPointerUpHandler
    {
        private bool pressed;

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left && GetComponent<Button>().IsInteractable())
                SetPressed(true);
        }

        public void OnPointerUp(PointerEventData data) => SetPressed(false);

        protected override void OnDisable()
        {
            SetPressed(false);
            base.OnDisable();
        }

        private void SetPressed(bool value)
        {
            if (pressed == value)
                return;
            pressed = value;
            float dy = graphic.rectTransform.rect.height * (value ? -3f : 3f) / 96f;
            foreach (RectTransform child in transform)
                child.anchoredPosition += Vector2.up * dy;
            graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!pressed || !IsActive())
                return;
            Rect rect = graphic.GetPixelAdjustedRect();
            UIVertex vertex = default;
            for (int i = 0; i < mesh.currentVertCount; i++)
            {
                mesh.PopulateUIVertex(ref vertex, i);
                if (vertex.position.y <= rect.yMin + .01f)
                    vertex.uv0.y += 3f / 96f;
                else
                    vertex.position.y -= rect.height * 3f / 96f;
                mesh.SetUIVertex(vertex, i);
            }
        }
    }
}
