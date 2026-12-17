using System.Collections.Generic;
using CarMatch.Application;
using CarMatch.Domain;
using CarMatch.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CarMatch.UI
{
    public sealed class GameHud : MonoBehaviour
    {
        [Header("Giao diện")]
        [Tooltip("Kiểu của phần giao diện sinh khi chạy. Chỉnh trước khi vào Play.")]
        [SerializeField] private HudTheme theme = new HudTheme();
        [Tooltip("Hiển thị biển báo. Lịch và thời lượng cảnh báo vẫn theo Traffic.json.")]
        [SerializeField] private TrafficSignStyle trafficSign = new TrafficSignStyle();

        [Header("Thành phần trong scene")]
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

        [Header("Hình ảnh")]
        [Tooltip("Khung nút cắt chín phần, cao 96 px gồm 5 px bóng. Đổi sai kích thước sẽ lệch hiệu ứng nhấn.")]
        [SerializeField] private Sprite buttonFrame;
        [Tooltip("Hình cảnh báo, biển dừng và vòng đếm ngược. Dùng sprite vuông, giữ phần trong suốt.")]
        [SerializeField] private Sprite warningSign, stopSign, warningRing;
        private Camera roadCamera;
        private Image sign, ring;
        private float signPulse;
        private Text notice;
        private string trafficHint;
        private readonly HashSet<string> introduced = new HashSet<string>();
        private bool teachTraffic;

        internal void StartTraffic(Camera camera, string id)
        {
            roadCamera = camera;
            // Trình diễn dùng chung biển nhưng không tiêu thụ hướng dẫn lần đầu.
#if UNITY_EDITOR
            teachTraffic = (!demoBar || !demoBar.gameObject.activeSelf) && introduced.Add(id);
#else
            teachTraffic = introduced.Add(id);
#endif
            if (!sign)
            {
                sign = HudElements.Rect(transform, "TrafficSign", 60, 60).gameObject.AddComponent<Image>();
                sign.raycastTarget = false;
                sign.transform.SetSiblingIndex(header.transform.GetSiblingIndex());
                ring = HudElements.Rect(sign.transform, "Ring", 64, 64).gameObject.AddComponent<Image>();
                ring.sprite = warningRing;
                ring.color = theme.ink;
                ring.raycastTarget = false;
                ring.type = Image.Type.Filled;
                ring.fillMethod = Image.FillMethod.Radial360;
            }
            signPulse = 0;
            sign.color = Color.white;
            sign.sprite = warningSign;
            ring.fillAmount = 0;
            sign.gameObject.SetActive(true);
            if (teachTraffic)
                ShowNotice("Xe tự đợi khi xe ngang đi qua. Bạn vẫn có thể chọn xe.");
        }

        internal void ShowTraffic(TrafficPhase phase, float progress, long round, bool ready)
        {
            bool warning = phase == TrafficPhase.Warning;
            bool visible = ready || warning || phase == TrafficPhase.Draining;
            if (sign.gameObject.activeSelf != visible)
                sign.gameObject.SetActive(visible);
            if (visible)
            {
                sign.sprite = ready || warning ? warningSign : stopSign;
                ring.fillAmount = warning ? 1f - progress : 0;
                // Dùng cùng tiến độ với vòng đếm. Nhịp dừng theo màn chơi, không có đồng hồ riêng.
                signPulse = warning && trafficSign.amplitude > 0
                    ? trafficSign.amplitude * .5f * (1f - Mathf.Cos(2f * Mathf.PI * trafficSign.pulses * progress))
                    : 0f;
                sign.color = new Color(1, 1, 1, 1f - signPulse);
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
        }

        private Sprite backing;
        private Canvas canvas;
        private Text[] labels;
        private float layoutScale = 1f;
        private float busyTime;
        private LobbyView lobby;
        private System.Action<int> chooseLevel;
        private Button back, resume, leave, resultLobby, sound;
        internal event System.Action SoundRequested;
        private GameObject confirmPanel;
        // Giữ tên steps cho phép đo của QA. Nội dung là thời gian.
        private Text steps, parkingStatus, saveWarning;
        private HudIcon clockIcon;
        private RectTransform background, shadow, boardArea;
        private RectTransform resultCard, resultShadow;
        private GameObject starRow;
        private readonly HudIcon[] rating = new HudIcon[3];
        private const float DialogWidth = 506f;
        private const float ActionHeight = 68f;
        private bool compactDialog;
        private bool? wide;
        private float headerScale;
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
                var ui = new HudElements(level.font, backing, buttonFrame, theme);
                var cover = ui.Panel(transform, "FocusCover", theme.ink, 0, 0);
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
                var ui = new HudElements(level.font, backing, buttonFrame, theme);
                demoBar = ui.Panel(transform, "DemoHUD", theme.ink, 552, 82).rectTransform;
                demoBar.anchorMin = demoBar.anchorMax = new Vector2(.5f, 1f);
                demoLevel = ui.Label(demoBar, "Level", "", 26, 142, -190, 0, theme.mint);
                demoSteps = ui.Label(demoBar, "Steps", "", 29, 210, -12, 0, Color.white);
                var target = ui.Panel(demoBar, "Highlight", theme.gold, 162, 56, 180, 0);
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
            backing = retry.image.sprite;
            var ui = new HudElements(level.font, backing, buttonFrame, theme);
            ui.Style(restart);
            ui.Style(retry);
            ui.Style(next);
            lobby = new LobbyView(transform, ui, Choose);
            sound = lobby.Sound;
            sound.onClick.AddListener(() => SoundRequested?.Invoke());

            Transform bar = header.transform;
            background = (RectTransform)bar.Find("Background");
            shadow = (RectTransform)bar.Find("Shadow");
            boardArea = (RectTransform)transform.Find("BoardArea");
            foreach (Transform child in bar)
                if (child.name == "Stripe" || child.name == "Divider")
                    child.gameObject.SetActive(false);

            back = ui.ActionButton(bar, "BackToLobby", null, theme.mint, 146, 62, 0, 0);
            ui.Icon(back.transform, HudIcon.Shape.Back, 26, -38, 2, theme.ink);
            ui.Label(back.transform, "Label", "Sảnh", 27, 88, 17, 2);
            notice = ui.Label(bar, "Notice", "", 24, 832, 0, 0);
            notice.resizeTextForBestFit = true;
            notice.resizeTextMinSize = 36;
            notice.resizeTextMaxSize = 48;
            parkingStatus = ui.Label(bar, "ParkingStatus", "", 26, 166, 0, 0, remaining.color);
            parkingStatus.gameObject.SetActive(false);
            clockIcon = ui.Icon(bar, HudIcon.Shape.Clock, 29, 0, 0, theme.ink);
            steps = ui.Label(bar, "Time", "", 28, 136, 0, 0);
            steps.resizeTextForBestFit = true;
            steps.resizeTextMinSize = 26;
            steps.resizeTextMaxSize = 56;
            steps.horizontalOverflow = HorizontalWrapMode.Wrap;
            steps.gameObject.AddComponent<ClockDigits>();

            var card = (RectTransform)title.transform.parent;
            resultCard = card;
            resultShadow = (RectTransform)resultPanel.transform.Find("Shadow");
            starRow = HudElements.Rect(card, "Rating", 230, 66, 0, 104).gameObject;
            for (int i = 0; i < rating.Length; i++)
                rating[i] = ui.Icon(starRow.transform, HudIcon.Shape.Star, theme.resultStarSize, (i - 1) * 66, 1, theme.gold);
            saveWarning = ui.Label(card, "SaveWarning", "", 24, 434, 0, -7);
            message.supportRichText = false;
            resultLobby = ui.ActionButton(card, "ResultLobby", "Về sảnh", theme.mint, 198, ActionHeight, 0, 0);

            confirmPanel = ui.Panel(transform, "ConfirmExit", theme.exitOverlay, 0, 0).gameObject;
            CopyPanel(resultShadow, "Shadow");
            var dialog = CopyPanel(resultCard, "Dialog");
            var question = ui.Label(dialog, "Question", "Về sảnh và bỏ lượt này?", 36, 446, 0, 45);
            question.resizeTextForBestFit = true;
            question.resizeTextMinSize = 54;
            question.resizeTextMaxSize = 72;
            resume = ui.ActionButton(dialog, "Resume", "Tiếp tục", theme.gold, 198, ActionHeight, 0, 0);
            leave = ui.ActionButton(dialog, "Leave", "Về sảnh", theme.mint, 198, ActionHeight, 0, 0);
            PlacePair(resume, leave, -38f);
            confirmPanel.SetActive(false);
        }

        // Chỉ sao chép diện mạo của bảng kết quả, không nhân bản các nút và callback.
        private RectTransform CopyPanel(RectTransform source, string name)
        {
            var template = source.GetComponent<Image>();
            var rect = HudElements.Rect(confirmPanel.transform, name, DialogWidth, 210);
            rect.anchoredPosition = source.anchoredPosition;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = template.sprite;
            image.type = template.type;
            image.pixelsPerUnitMultiplier = template.pixelsPerUnitMultiplier;
            image.color = template.color;
            image.material = template.material;
            image.raycastTarget = false;
            return rect;
        }

        private void PlacePair(Button left, Button right, float y)
        {
            float padding = theme.pairPadding - (compactDialog ? 12f : 0f);
            float gap = theme.pairGap - (compactDialog ? 8f : 0f);
            float width = (DialogWidth - 2f * padding - gap) / 2f;
            float offset = (width + gap) / 2f;
            PlaceButton(left, width, -offset, y);
            PlaceButton(right, width, offset, y);
        }

        private static void PlaceButton(Button button, float width, float x, float y)
        {
            var rect = (RectTransform)button.transform;
            rect.sizeDelta = new Vector2(width, ActionHeight);
            rect.anchoredPosition = new Vector2(x, y);
        }

        private void Choose(int index) => chooseLevel?.Invoke(index);

        private void FitHeader(float width, float scale)
        {
            bool singleRow = width >= 920;
            float factor = singleRow ? Mathf.Min(scale, Mathf.Min(width / 920, 1.48f))
                : Mathf.Min(scale, Mathf.Min(1.05f, width / 578));
            header.transform.localScale = Vector3.one * factor;
            if (singleRow == wide && Mathf.Approximately(factor, headerScale))
                return;

            wide = singleRow;
            headerScale = factor;
            background.sizeDelta = shadow.sizeDelta = ((RectTransform)header.transform).sizeDelta =
                singleRow ? new Vector2(886, 80) : new Vector2(552, 116);
            background.anchoredPosition = Vector2.up * 13;
            shadow.anchoredPosition = Vector2.up * 9;
            // BoardCameraFit dành ít nhất nửa lề trên cho khoảng từ tâm HUD
            // tới sân. Cả hướng dẫn và cảnh báo dùng cùng một hàng trong khe này.
            float belowShadow = -shadow.offsetMin.y;
            float available = -boardArea.offsetMax.y * .5f / factor - belowShadow;
            float halfLine = Mathf.Min(19f, available * .5f);
            notice.rectTransform.sizeDelta = new Vector2(singleRow ? 1712 : 1104, halfLine * 4f);
            notice.rectTransform.anchoredPosition = Vector2.down * (belowShadow + halfLine);
            ((RectTransform)back.transform).anchoredPosition = singleRow ? new Vector2(-358, 13) : new Vector2(-189, 33);
            ((RectTransform)restart.transform).anchoredPosition = singleRow ? new Vector2(354, 13) : new Vector2(185, 33);
            level.rectTransform.anchoredPosition = singleRow ? new Vector2(-198, 14) : new Vector2(0, 34);
            remaining.rectTransform.anchoredPosition = singleRow ? new Vector2(-31, 14) : new Vector2(-128, -20);
            parkingStatus.rectTransform.anchoredPosition = remaining.rectTransform.anchoredPosition;
            clockIcon.rectTransform.anchoredPosition = singleRow ? new Vector2(91, 14) : new Vector2(70, -20);
            steps.rectTransform.anchoredPosition = singleRow ? new Vector2(176, 14) : new Vector2(155, -20);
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
                float diameter = trafficSign.diameter * unit;
                float left = Mathf.Max(diameter * .55f, point.x * size.x - diameter * .55f);
                sign.rectTransform.localScale = Vector3.one * (diameter / 60 * (1f - .5f * signPulse));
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
            bool compact = canvas.pixelRect.width < 520f || canvas.pixelRect.height < 360f;
            if (compact != compactDialog)
            {
                compactDialog = compact;
                PlacePair(resume, leave, -38f);
                if (resultPanel.activeSelf && resultLobby.gameObject.activeSelf && !starRow.activeSelf)
                    PlacePair(retry, resultLobby, ((RectTransform)retry.transform).anchoredPosition.y);
            }
            if (Mathf.Approximately(scale, layoutScale))
                return;

            confirmPanel.transform.localScale = resultPanel.transform.localScale =
                Vector3.one * Mathf.Min(scale, 1.54f);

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

        internal void SetSound(bool enabled) => lobby.SetSound(enabled);

        internal void ShowStart()
        {
            lobby.Root.SetActive(false);
            confirmPanel.SetActive(false);
            header.SetActive(false);
            resultPanel.SetActive(false);
            startPanel.SetActive(true);
        }

        internal void ShowLobby(IReadOnlyList<LevelDefinition> levels, LevelProgress progress, LevelRulesCatalog catalog)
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

        internal static string FormatTime(long cs) => $"{cs / 6000:00}:{cs / 100 % 60:00},{cs % 100:00}";

        internal void ShowLevel(int number, int count, LevelRules rules)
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
            busyTime = theme.busySeconds;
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

        internal void ShowRemaining(int count)
        {
            parkingStatus.gameObject.SetActive(false);
            remaining.gameObject.SetActive(true);
            remaining.text = $"Còn {count} xe";
            ShowNotice(null);
        }

        internal void ShowParking(bool held)
        {
            if (!parkingStatus.gameObject.activeSelf)
            {
                remaining.gameObject.SetActive(false);
                parkingStatus.gameObject.SetActive(true);
            }
            parkingStatus.text = held ? "Đợi xe qua" : "Đang đỗ…";
        }

        internal void ShowLoadError(string reason, bool canLeave = false)
        {
            string detail = reason.Length <= 90 ? reason : reason.Substring(0, 87) + "...";
            ShowResult("Không thể tải màn", detail, false, "Thử lại", canLeave, loadError: true);
        }

        internal void ShowWin(int number, int count, long scoreCs, int stars, string warning)
        {
            for (int i = 0; i < rating.Length; i++)
                rating[i].SetRating(i < stars);
            ShowResult(number == count ? "Hoàn thành!" : $"Qua màn {number}!", FormatTime(scoreCs), number < count,
                "Chơi lại", won: true, warning: warning);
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
            bool canLeave = true, bool won = false, string warning = null, bool loadError = false)
        {
            lobby.Root.SetActive(false);
            confirmPanel.SetActive(false);
            resultLobby.gameObject.SetActive(canLeave);
            starRow.SetActive(won);
            saveWarning.text = warning ?? "";
            saveWarning.gameObject.SetActive(saveWarning.text.Length > 0);
            // Chỉ nới chiều cao khi cần thông báo lỗi lưu. Thời gian luôn của lượt vừa chơi.
            float extra = saveWarning.gameObject.activeSelf ? 22f : 0f;
            float height = won ? 390f + extra * 2 : loadError ? 300f : 264f;
            resultCard.sizeDelta = resultShadow.sizeDelta = new Vector2(DialogWidth, height);
            ((RectTransform)starRow.transform).anchoredPosition = Vector2.up * (75f + extra);
            title.rectTransform.anchoredPosition = Vector2.up * (won ? 142f + extra : height / 2f - 48f);
            message.rectTransform.anchoredPosition = Vector2.up * (won ? 18f + extra : 15f);
            message.resizeTextMaxSize = message.fontSize = (won ? theme.timeSize : theme.detailSize) * (layoutScale > 1f ? 2 : 1);
            startPanel.SetActive(false);
            title.text = heading;
            message.text = detail;
            header.SetActive(false);
            retryLabel.text = action;
            retry.image.color = canAdvance ? theme.mint : theme.gold;
            next.gameObject.SetActive(canAdvance);
            if (won)
            {
                float y = -48f - extra;
                PlaceButton(retry, 198, canAdvance ? -112 : 0, y);
                PlaceButton(next, 198, 112, y);
                PlaceButton(resultLobby, 422, 0, -126f - extra);
            }
            else
            {
                float y = 66f - height / 2f;
                if (canLeave)
                    PlacePair(retry, resultLobby, y);
                else
                    PlaceButton(retry, 198, 0, y);
            }
            resultPanel.SetActive(true);
        }
    }
}
