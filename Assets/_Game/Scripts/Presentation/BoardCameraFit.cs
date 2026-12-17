using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.Presentation
{
    [ExecuteAlways, RequireComponent(typeof(Camera))]
    public sealed class BoardCameraFit : MonoBehaviour
    {
        [Header("Căn sân tự động")]
        [Tooltip("Lề thêm mỗi bên, tính theo ô. Tăng để thu nhỏ sân trong khung. Đặt 0 để xem lớn nhất mà vẫn giữ lề an toàn.")]
        [SerializeField, Range(0f, 2f)] private float extraPadding;
        [Tooltip("Khoảng cách dọc hướng nhìn, tính theo ô. Tăng để camera lùi xa. Với phép chiếu trực giao, chỉnh Extra Padding để thu phóng.")]
        [SerializeField, Range(16f, 26f)] private float distance = 20f;

        [Header("Tham chiếu bố cục")]
        [Tooltip("Nguồn kích thước tham chiếu của giao diện. Giữ chế độ Expand.")]
        [SerializeField] private CanvasScaler canvasScaler;
        [Tooltip("Vùng sân dưới HUD. Giảm chiều rộng hoặc chiều cao vùng này sẽ tăng lề tương ứng.")]
        [SerializeField] private RectTransform boardArea;
        [Tooltip("Thanh HUD được đặt trong khoảng trống phía trên sân.")]
        [SerializeField] private RectTransform header;
        [SerializeField, HideInInspector] private Vector2Int gridSize = new Vector2Int(5, 5);

        private Camera boardCamera;

        internal void Fit(int width, int height)
        {
            gridSize = new Vector2Int(width, height);
            LateUpdate();
        }

        private void OnEnable()
        {
            boardCamera = GetComponent<Camera>();
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (!boardCamera || !canvasScaler || !boardArea || boardCamera.aspect <= 0f)
                return;

            // BoardArea giãn theo Canvas (Expand), trừ vùng HUD và lề an toàn.
            Vector2 reference = canvasScaler.referenceResolution;
            float canvasHeight = Mathf.Max(reference.y, reference.x / boardCamera.aspect);
            Vector2 area = new Vector2(canvasHeight * boardCamera.aspect, canvasHeight)
                + boardArea.sizeDelta;

            // Bao trọn cả đáy viền và đỉnh xe ở hai hàng biên khi nhìn nghiêng.
            float border = .32f + Mathf.Max(0f, extraPadding) * 2f;
            const float baseDepth = 0.30f;
            const float carHeight = 0.55f;
            float width = gridSize.x + border;
            float height = (gridSize.y + border) * transform.up.z
                + (carHeight + baseDepth) * transform.up.y;
            float size = 0.5f * canvasHeight * Mathf.Max(width / area.x, height / area.y);
            if (!Mathf.Approximately(boardCamera.orthographicSize, size))
                boardCamera.orthographicSize = size;

            // Khi chiều ngang giới hạn bàn, thu bớt khoảng trống giữa HUD và sân.
            // Giữ lề trên và phép chiếu của bàn độc lập với cỡ chữ.
            if (header && UnityEngine.Application.isPlaying)
            {
                float topInset = -boardArea.sizeDelta.y * .5f - boardArea.anchoredPosition.y;
                float spare = Mathf.Max(0f, area.y - height * canvasHeight / (2f * size));
                header.anchoredPosition = Vector2.down * (topInset * .5f + spare * .4f);
            }

            Vector3 center = new Vector3((gridSize.x - 1) * 0.5f,
                (carHeight - baseDepth) * 0.5f, (gridSize.y - 1) * 0.5f);
            Vector3 position = center - transform.forward * distance
                - transform.up * (boardArea.anchoredPosition.y * 2f * size / canvasHeight);
            if (transform.position != position)
                transform.position = position;
        }
    }
}
