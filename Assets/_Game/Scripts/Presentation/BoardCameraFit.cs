using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.Presentation
{
    [ExecuteAlways, RequireComponent(typeof(Camera))]
    public sealed class BoardCameraFit : MonoBehaviour
    {
        [SerializeField] private CanvasScaler canvasScaler;
        [SerializeField] private RectTransform boardArea;
        [SerializeField] private Vector2Int gridSize = new Vector2Int(5, 5);

        private Camera boardCamera;

        private void OnEnable()
        {
            boardCamera = GetComponent<Camera>();
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (!canvasScaler || !boardArea || boardCamera.aspect <= 0f)
                return;

            // CanvasScaler ở chế độ Expand. BoardArea nằm giữa HUD và khay.
            Vector2 reference = canvasScaler.referenceResolution;
            float canvasHeight = Mathf.Max(reference.y, reference.x / boardCamera.aspect);
            Vector2 area = boardArea.rect.size;

            // Chừa viền bàn và phần nhô lên của xe ở hàng xa nhất.
            const float border = 0.32f;
            const float carHeight = 0.45f;
            float width = gridSize.x + border;
            float height = (gridSize.y + border) * transform.up.z + carHeight * transform.up.y;
            float size = 0.5f * canvasHeight * Mathf.Max(width / area.x, height / area.y);
            if (!Mathf.Approximately(boardCamera.orthographicSize, size))
                boardCamera.orthographicSize = size;

            Vector3 center = new Vector3((gridSize.x - 1) * 0.5f, 0f, (gridSize.y - 1) * 0.5f);
            Vector3 position = center - transform.forward * 20f;
            if (transform.position != position)
                transform.position = position;
        }
    }
}
