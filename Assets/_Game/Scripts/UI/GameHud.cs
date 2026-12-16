using System.Collections.Generic;
using CarMatch.Application;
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

        [SerializeField] private Sprite warningSign, stopSign, warningRing;
        private Camera roadCamera;
        private Image sign, ring;
        private Text notice;
        private string trafficHint;
        private readonly HashSet<string> introduced = new HashSet<string>();
        private bool teachTraffic;

        internal void StartTraffic(Camera camera, string id)
        {
            roadCamera = camera;
            teachTraffic = introduced.Add(id);
            if (!sign)
            {
                sign = HudElements.Rect(transform, "TrafficSign", 60, 60).gameObject.AddComponent<Image>();
                sign.raycastTarget = false;
                sign.transform.SetSiblingIndex(header.transform.GetSiblingIndex());
                ring = HudElements.Rect(sign.transform, "Ring", 64, 64).gameObject.AddComponent<Image>();
                ring.sprite = warningRing;
                ring.color = HudElements.Ink;
                ring.raycastTarget = false;
                ring.type = Image.Type.Filled;
                ring.fillMethod = Image.FillMethod.Radial360;
            }
            sign.gameObject.SetActive(false);
            if (teachTraffic)
                ShowNotice("Chờ khi xe chạy ngang");
        }

        internal void ShowTraffic(TrafficPhase phase, float progress, long round, bool ready)
        {
            bool warning = phase == TrafficPhase.Warning;
            bool visible = warning || phase == TrafficPhase.Draining;
            if (sign.gameObject.activeSelf != visible)
                sign.gameObject.SetActive(visible);
            if (visible)
            {
                sign.sprite = warning ? warningSign : stopSign;
                ring.fillAmount = warning ? 1f - progress : 0;
            }
            if (!ready)
                ShowNotice(teachTraffic && warning && round == 1 ? "Sắp có xe chạy ngang" : null);
        }

        private void ShowNotice(string hint)
        {
            trafficHint = hint;
            string text = busyTime > 0 ? "Đợi hàng xe di chuyển" : hint;
            if (notice.text == (text ?? ""))
                return;
            notice.text = text ?? "";
            remaining.gameObject.SetActive(text == null);
            level.gameObject.SetActive(text == null || wide != true);
        }

        private Canvas canvas;
        private Text[] labels;
        private float layoutScale = 1f;
        private float busyTime;
        private LobbyView lobby;
        private System.Action<int> chooseLevel;
        private Button back, resume, leave, resultLobby;
        private GameObject confirmPanel;
        private Text steps, goal;
        private RectTransform background, shadow;
        private RectTransform resultCard, resultShadow;
        private GameObject starRow;
        private readonly HudIcon[] rating = new HudIcon[3];
        private Text record;
        private bool? wide;
        private GameObject focusCover;

        internal void ClearTraffic()
        {
            if (sign)
                sign.gameObject.SetActive(false);
            roadCamera = null;
        }

        internal void CoverBoard(bool visible)
        {
            if (!focusCover && visible)
            {
                var ui = new HudElements(level.font, retry.image.sprite);
                var cover = ui.Panel(transform, "FocusCover", HudElements.Ink, 0, 0);
                // Không giữ lần nhấn thật đầu khi quay lại iframe.
                cover.raycastTarget = false;
                focusCover = cover.gameObject;
                ui.Label(cover.transform, "Pause", "Tạm dừng", 38, 370, 0, 0, Color.white);
            }
            if (focusCover)
                focusCover.SetActive(visible);
        }

#if UNITY_EDITOR
        private RectTransform demoBar;
        private Text demoLevel, demoSteps, demoTarget;
        private int demoCount;

        internal void ShowDemo(int order, int count)
        {
            if (!demoBar)
            {
                var ui = new HudElements(level.font, retry.image.sprite);
                demoBar = ui.Panel(transform, "DemoHUD", HudElements.Ink, 552, 82).rectTransform;
                demoBar.anchorMin = demoBar.anchorMax = new Vector2(.5f, 1f);
                demoLevel = ui.Label(demoBar, "Level", "", 26, 142, -190, 0, HudElements.Mint);
                demoSteps = ui.Label(demoBar, "Steps", "", 29, 210, -12, 0, Color.white);
                var target = ui.Panel(demoBar, "Highlight", HudElements.Gold, 162, 56, 180, 0);
                demoTarget = ui.Label(target.transform, "Target", "", 26, 154, 0, 0);
                demoTarget.resizeTextForBestFit = true;
                demoTarget.resizeTextMinSize = 24;
                demoTarget.resizeTextMaxSize = 52;
            }
            ShowStart();
            startPanel.SetActive(false);
            busyTime = 0f;
            demoCount = count;
            demoLevel.text = $"Màn {order}";
            demoBar.gameObject.SetActive(true);
            ShowSteps(0);
            ShowDemoTarget(-1);
            FitLabels();
        }

        internal void ShowDemoTarget(int id) => demoTarget.text = id < 0 ? "Trình diễn" : $"Xe {id}";

        internal void HideDemo()
        {
            if (demoBar)
                demoBar.gameObject.SetActive(false);
        }
#endif

        private void EnsureControls()
        {
            if (lobby != null)
                return;
            canvas = GetComponent<Canvas>();
            labels = GetComponentsInChildren<Text>(true);
            var ui = new HudElements(level.font, retry.image.sprite);
            lobby = new LobbyView(transform, ui, Choose);

            Transform bar = header.transform;
            background = (RectTransform)bar.Find("Background");
            shadow = (RectTransform)bar.Find("Shadow");
            foreach (Transform child in bar)
                if (child.name == "Stripe" || child.name == "Divider")
                    child.gameObject.SetActive(false);

            back = ui.ActionButton(bar, "BackToLobby", null, HudElements.Mint, 146, 62, 0, 0);
            HudElements.Icon(back.transform, HudIcon.Shape.Back, 26, -47, 0, HudElements.Ink);
            ui.Label(back.transform, "Label", "Sảnh", 27, 96, 14, 1);
            notice = ui.Label(bar, "Notice", "", 24, 284, 0, 0, HudElements.Ink);
            notice.resizeTextForBestFit = true;
            notice.resizeTextMinSize = 34;
            notice.resizeTextMaxSize = 48;
            steps = ui.Label(bar, "Steps", "", 26, 138, 0, 0);
            goal = ui.Label(bar, "Goal", "Ghép 3 xe", 24, 146, 0, 0);

            var card = (RectTransform)title.transform.parent;
            resultCard = card;
            resultShadow = (RectTransform)resultPanel.transform.Find("Shadow");
            starRow = ui.Panel(card, "Rating", HudElements.Ink, 230, 66, 0, 104).gameObject;
            for (int i = 0; i < rating.Length; i++)
                rating[i] = HudElements.Icon(starRow.transform, HudIcon.Shape.Star, 53, (i - 1) * 66, 1, HudElements.Gold);
            record = ui.Label(card, "Record", "", 24, 480, 0, -3);
            message.supportRichText = false;
            resultLobby = ui.ActionButton(card, "ResultLobby", "Về sảnh", HudElements.Mint, 422, 62, 0, -119);

            confirmPanel = ui.Panel(transform, "ConfirmExit", new Color(0.1f, .14f, .24f, .96f), 0, 0).gameObject;
            var dialog = ui.Panel(confirmPanel.transform, "Dialog", HudElements.Cream, 542, 260);
            ui.Label(dialog.transform, "Question", "Về sảnh và bỏ lượt này?", 36, 515, 0, 55);
            resume = ui.ActionButton(dialog.transform, "Resume", "Tiếp tục chơi", HudElements.Gold, 264, 84, -110, -52);
            leave = ui.ActionButton(dialog.transform, "Leave", "Về sảnh", HudElements.Mint, 192, 84, 146, -52);
            confirmPanel.SetActive(false);
        }

        private void Choose(int index) => chooseLevel?.Invoke(index);

        private void FitHeader(float width, float scale)
        {
            bool singleRow = width >= 960;
            float factor = singleRow ? Mathf.Min(scale, Mathf.Min(width / 960, 1.6f))
                : Mathf.Min(scale, Mathf.Min(1.1f, width / 578));
            header.transform.localScale = Vector3.one * factor;
            if (singleRow == wide)
                return;
            wide = singleRow;
            notice.rectTransform.anchoredPosition = singleRow ? new Vector2(-150, 1) : new Vector2(-108, -35);
            level.gameObject.SetActive(!singleRow || notice.text.Length == 0);
            background.sizeDelta = shadow.sizeDelta = ((RectTransform)header.transform).sizeDelta =
                singleRow ? new Vector2(934, 86) : new Vector2(552, 130);
            ((RectTransform)back.transform).anchoredPosition = singleRow ? new Vector2(-381, 0) : new Vector2(-189, 25);
            ((RectTransform)restart.transform).anchoredPosition = singleRow ? new Vector2(377, 0) : new Vector2(185, 25);
            level.rectTransform.anchoredPosition = singleRow ? new Vector2(-227, 1) : new Vector2(0, 25);
            remaining.rectTransform.anchoredPosition = singleRow ? new Vector2(-73, 1) : new Vector2(-130, -35);
            steps.rectTransform.anchoredPosition = singleRow ? new Vector2(74, 1) : new Vector2(130, -35);
            goal.gameObject.SetActive(singleRow);
            goal.rectTransform.anchoredPosition = new Vector2(219, 1);
        }

        private void OnEnable() => Canvas.preWillRenderCanvases += FitLabels;
        private void OnDisable() => Canvas.preWillRenderCanvases -= FitLabels;

        private void FitLabels()
        {
            // CanvasScaler thu cả bàn theo chiều cao. Dùng phần ngang còn trống
            // để chữ 24–27 đơn vị vẫn đạt khoảng 14 px trên màn hình thấp.
            const float targetScale = 0.57f;
            if (lobby == null)
                return;
            Vector2 size = ((RectTransform)transform).rect.size;
            if (sign && sign.gameObject.activeSelf && roadCamera)
            {
                Vector3 point = roadCamera.WorldToViewportPoint(new Vector3(-.5f, 0, 1));
                float unit = size.y / (2 * roadCamera.orthographicSize);
                float diameter = .82f * unit;
                float left = Mathf.Max(diameter * .55f, point.x * size.x - diameter * .55f);
                sign.rectTransform.localScale = Vector3.one * (diameter / 60);
                sign.rectTransform.anchoredPosition = new Vector2(left - size.x * .5f, (point.y - .5f) * size.y);
            }
            float available = size.x / 600f;
            float scale = Mathf.Max(1f, Mathf.Min(targetScale / canvas.scaleFactor, available));
            lobby.Fit(size, scale);
            FitHeader(size.x, scale);
#if UNITY_EDITOR
            if (demoBar && demoBar.gameObject.activeSelf)
            {
                demoBar.localScale = Vector3.one * Mathf.Min(scale, 1.6f);
                demoBar.anchoredPosition = ((RectTransform)header.transform).anchoredPosition;
            }
#endif
            if (Mathf.Approximately(scale, layoutScale))
                return;

            confirmPanel.transform.localScale = Vector3.one * Mathf.Min(scale, 1.8f);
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

        internal void Bind(UnityAction onPlay, UnityAction onRestart, UnityAction onNext,
            UnityAction onBack, UnityAction onResume, UnityAction onLeave, System.Action<int> onChoose)
        {
            EnsureControls();
            chooseLevel = onChoose;
            back.onClick.AddListener(onBack);
            resume.onClick.AddListener(onResume);
            leave.onClick.AddListener(onLeave);
            resultLobby.onClick.AddListener(onLeave);
            play.onClick.AddListener(onPlay);
            restart.onClick.AddListener(onRestart);
            retry.onClick.AddListener(onRestart);
            next.onClick.AddListener(onNext);
        }

        internal void Unbind(UnityAction onPlay, UnityAction onRestart, UnityAction onNext,
            UnityAction onBack, UnityAction onResume, UnityAction onLeave)
        {
            chooseLevel = null;
            back.onClick.RemoveListener(onBack);
            resume.onClick.RemoveListener(onResume);
            leave.onClick.RemoveListener(onLeave);
            resultLobby.onClick.RemoveListener(onLeave);
            play.onClick.RemoveListener(onPlay);
            restart.onClick.RemoveListener(onRestart);
            retry.onClick.RemoveListener(onRestart);
            next.onClick.RemoveListener(onNext);
        }

        internal void ShowStart()
        {
            lobby.Root.SetActive(false);
            confirmPanel.SetActive(false);
            header.SetActive(false);
            resultPanel.SetActive(false);
            startPanel.SetActive(true);
        }

        internal void ShowLobby(IReadOnlyList<LevelDefinition> levels, LevelProgress progress)
        {
            header.SetActive(false);
            confirmPanel.SetActive(false);
            resultPanel.SetActive(false);
            startPanel.SetActive(false);
            lobby.Show(levels, progress);
            FitLabels();
        }

        internal void ConfirmExit(bool show)
        {
            header.SetActive(!show);
            confirmPanel.SetActive(show);
        }

        internal void LockExit() => back.interactable = false;
#if UNITY_EDITOR
        internal void ShowSteps(int count) => demoSteps.text = $"Bước {count}/{demoCount}";
#endif
        internal void ShowTime(int seconds) => steps.text = $"{seconds / 60:00}:{seconds % 60:00}";

        private static string FormatTime(long cs) => $"{cs / 6000:00}:{cs / 100 % 60:00},{cs % 100:00}";

        internal void ShowLevel(int number, int count)
        {
            lobby.Root.SetActive(false);
            confirmPanel.SetActive(false);
            back.interactable = true;
            ShowTime(0);
            busyTime = 0f;
            ShowNotice(null);
            startPanel.SetActive(false);
            resultPanel.SetActive(false);
            header.SetActive(true);
            level.text = $"Màn {number}/{count}";
        }

        internal void ShowBusy()
        {
            busyTime = .9f;
            ShowNotice(trafficHint);
        }

        private void Update()
        {
            if (busyTime <= 0f || !header.activeSelf)
                return;
            busyTime -= Time.unscaledDeltaTime;
            if (busyTime <= 0f)
                ShowNotice(trafficHint);
        }

        internal void ShowRemaining(int count) => remaining.text = $"Còn {count} xe";

        internal void ShowLoadError(string reason, bool canLeave = false)
        {
            string detail = reason.Length <= 90 ? reason : reason.Substring(0, 87) + "...";
            ShowResult("Không thể tải màn", detail, false, "Thử lại", canLeave);
        }

        internal void ShowWin(int number, int count, long scoreCs, int stars,
            int best, long? bestTime, string warning)
        {
            string detail = stars == 0 ? "Không ghi kỷ lục" : FormatTime(scoreCs);
            record.text = best > stars ? "Đã giữ thành tích trước đây" :
                bestTime.HasValue ? $"Kỷ lục {FormatTime(bestTime.Value)}" : "Chưa có kỷ lục thời gian";
            if (!string.IsNullOrEmpty(warning))
                record.text = warning;
            for (int i = 0; i < rating.Length; i++)
                rating[i].color = i < stars ? HudElements.Gold : Color.gray;
            ShowResult(number == count ? "Hoàn thành!" : $"Qua màn {number}!", detail, number < count,
                "Chơi lại", won: true);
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

        private void ShowResult(string heading, string detail, bool canAdvance, string action,
            bool canLeave = true, bool won = false)
        {
            lobby.Root.SetActive(false);
            confirmPanel.SetActive(false);
            resultLobby.gameObject.SetActive(canLeave);
            starRow.SetActive(won);
            record.gameObject.SetActive(won);
            resultCard.sizeDelta = resultShadow.sizeDelta = new Vector2(506, won ? 450 : 370);
            title.rectTransform.anchoredPosition = Vector2.up * (won ? 178 : 124);
            message.rectTransform.anchoredPosition = Vector2.up * (won ? 42 : 50);
            ((RectTransform)resultLobby.transform).anchoredPosition = Vector2.down * (won ? 162 : 119);
            startPanel.SetActive(false);
            title.text = heading;
            message.text = detail;
            header.SetActive(false);
            retryLabel.text = action;
            next.gameObject.SetActive(canAdvance);
            float y = won ? -84f : canLeave ? -41f : -82f;
            ((RectTransform)next.transform).anchoredPosition = new Vector2(112, y);
            ((RectTransform)retry.transform).anchoredPosition = new Vector2(canAdvance ? -112f : 0f, y);
            resultPanel.SetActive(true);
        }
    }
}
