using CarMatch.Domain;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CarMatch.UI
{
    public sealed class GameHud : MonoBehaviour
    {
        [SerializeField] private GameObject startPanel;
        [SerializeField] private Button play;
        [SerializeField] private GameObject header;
        [SerializeField] private Text level;
        [SerializeField] private Text remaining;
        [SerializeField] private Button restart;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text title;
        [SerializeField] private Text message;
        [SerializeField] private Button retry;
        [SerializeField] private Text retryLabel;
        [SerializeField] private Button next;

        private Canvas canvas;
        private Text[] labels;
        private float layoutScale = 1f;
        private string levelLabel;
        private float busyUntil;

        private void Awake()
        {
            canvas = GetComponent<Canvas>();
            labels = GetComponentsInChildren<Text>(true);
        }

        private void OnEnable() => Canvas.preWillRenderCanvases += FitLabels;
        private void OnDisable() => Canvas.preWillRenderCanvases -= FitLabels;

        private void FitLabels()
        {
            // CanvasScaler thu cả bàn theo chiều cao. Dùng phần ngang còn trống
            // để chữ 24–27 đơn vị vẫn đạt khoảng 14 px trên màn hình thấp.
            const float targetScale = 0.57f;
            const float maxHeaderScale = 1.5f; // Chừa khoảng cách tới BoardArea và mép trên.
            float available = ((RectTransform)transform).rect.width / 600f;
            float scale = Mathf.Max(1f, Mathf.Min(targetScale / canvas.scaleFactor, available));
            if (Mathf.Approximately(scale, layoutScale))
                return;

            header.transform.localScale = Vector3.one * Mathf.Min(scale, maxHeaderScale);
            resultPanel.transform.localScale = Vector3.one * Mathf.Min(scale, 1.8f);

            // UGUI Text raster hóa theo Canvas, không theo scale của cha.
            // Tăng gấp đôi độ phân giải nét chữ và giữ nguyên khung bố cục.
            if ((scale > 1f) != (layoutScale > 1f))
            {
                float factor = scale > 1f ? 2f : 0.5f;
                foreach (Text label in labels)
                {
                    label.rectTransform.sizeDelta *= factor;
                    label.rectTransform.localScale /= factor;
                    label.fontSize = Mathf.RoundToInt(label.fontSize * factor);
                    label.resizeTextMaxSize = Mathf.RoundToInt(label.resizeTextMaxSize * factor);
                    label.resizeTextMinSize = Mathf.RoundToInt(label.resizeTextMinSize * factor);
                }
            }
            layoutScale = scale;
        }

        internal void Bind(UnityAction onPlay, UnityAction onRestart, UnityAction onNext)
        {
            play.onClick.AddListener(onPlay);
            restart.onClick.AddListener(onRestart);
            retry.onClick.AddListener(onRestart);
            next.onClick.AddListener(onNext);
        }

        internal void Unbind(UnityAction onPlay, UnityAction onRestart, UnityAction onNext)
        {
            play.onClick.RemoveListener(onPlay);
            restart.onClick.RemoveListener(onRestart);
            retry.onClick.RemoveListener(onRestart);
            next.onClick.RemoveListener(onNext);
        }

        internal void ShowStart()
        {
            header.SetActive(false);
            resultPanel.SetActive(false);
            startPanel.SetActive(true);
        }

        internal void ShowLevel(int number, int count)
        {
            busyUntil = 0f;
            startPanel.SetActive(false);
            resultPanel.SetActive(false);
            header.SetActive(true);
            level.text = levelLabel = $"Màn {number}/{count}";
        }

        internal void ShowBusy()
        {
            level.text = "Đang bận";
            busyUntil = Time.unscaledTime + .55f;
        }

        private void Update()
        {
            if (busyUntil > 0f && Time.unscaledTime >= busyUntil)
            {
                busyUntil = 0f;
                level.text = levelLabel;
            }
        }

        internal void ShowRemaining(int count) => remaining.text = $"Còn {count} xe";

        internal void ShowLoadError(string reason)
        {
            string detail = reason.Length <= 90 ? reason : reason.Substring(0, 87) + "...";
            ShowResult("Không thể tải màn", detail, false, "Thử lại");
        }

        internal void ShowWin(int number, int count)
        {
            if (number == count)
                ShowResult("Hoàn thành!", $"Bạn đã vượt qua cả {count} màn.", false, "Chơi lại");
            else
                ShowResult($"Qua màn {number}!", "Bạn đã dọn hết xe.", true, "Chơi lại");
        }

        internal void ShowLoss(LoseReason reason)
        {
            string detail = reason switch
            {
                LoseReason.HolderFull => "Bãi đỗ đã đầy.",
                LoseReason.Deadlock => "Không còn xe nào có đường ra.",
                _ => "Hết xe trên sân nhưng bãi đỗ vẫn còn xe."
            };
            ShowResult("Thua rồi!", detail, false, "Chơi lại");
        }

        private void ShowResult(string heading, string detail, bool canAdvance, string action)
        {
            startPanel.SetActive(false);
            title.text = heading;
            message.text = detail;
            header.SetActive(false);
            retryLabel.text = action;
            next.gameObject.SetActive(canAdvance);
            ((RectTransform)retry.transform).anchoredPosition = new Vector2(canAdvance ? -112f : 0f, -78f);
            resultPanel.SetActive(true);
        }
    }
}
