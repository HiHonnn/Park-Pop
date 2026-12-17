using System;
using System.Collections.Generic;
using CarMatch.Application;
using CarMatch.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.UI
{
    internal sealed class HudElements
    {
        internal HudTheme Theme { get; }
        private readonly Font font;
        private readonly Sprite backing, frame;

        internal HudElements(Font font, Sprite backing, Sprite frame, HudTheme theme)
        {
            Theme = theme;
            this.font = font;
            this.backing = backing;
            this.frame = frame;
        }

        internal static RectTransform Rect(Transform parent, string name, float width, float height,
            float x = 0, float y = 0)
        {
            var obj = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        internal Image Panel(Transform parent, string name, Color color, float width, float height,
            float x = 0, float y = 0)
        {
            RectTransform rect = Rect(parent, name, width, height, x, y);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            if (width == 0)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
            }
            else
            {
                image.sprite = backing;
                image.type = Image.Type.Sliced;
            }
            return image;
        }

        internal Text Label(Transform parent, string name, string value, int size, float width,
            float x, float y, Color? color = null)
        {
            var rect = Rect(parent, name, width * 2, size * 3.5f, x, y);
            rect.localScale = Vector3.one * .5f;
            var label = rect.gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size * 2;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = color ?? Theme.ink;
            label.raycastTarget = false;
            label.supportRichText = false;
            label.text = value;
            return label;
        }

        internal HudIcon Icon(Transform parent, HudIcon.Shape shape, float size, float x, float y, Color color)
        {
            var icon = Rect(parent, shape.ToString(), size, size, x, y).gameObject.AddComponent<HudIcon>();
            icon.Theme = Theme;
            icon.Symbol = shape;
            icon.color = color;
            icon.raycastTarget = false;
            return icon;
        }

        internal void Style(Button button)
        {
            Image face = button.image;
            face.sprite = frame;
            face.type = Image.Type.Sliced;
            face.pixelsPerUnitMultiplier = 96f / face.rectTransform.rect.height;
            button.gameObject.AddComponent<ButtonDepth>();
        }

        internal Button ActionButton(Transform parent, string name, string text, Color color,
            float width, float height, float x, float y)
        {
            Image image = Panel(parent, name, color, width, height, x, y);
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var tint = button.colors;
            tint.highlightedColor = Theme.hoverTint;
            tint.pressedColor = Theme.pressedTint;
            tint.fadeDuration = Theme.tintSeconds;
            button.colors = tint;
            Style(button);
            if (text != null)
                Label(image.transform, "Label", text, Theme.actionSize, width - 8, 0, 1);
            return button;
        }
    }

    internal sealed class LobbyView
    {
        private const int MinimumCardSlots = 10;
        private const int CardWidth = 254, CardHeight = 136;
        private readonly HudElements ui;
        private readonly Action<int> choose;
        private readonly RectTransform page;
        private readonly RectTransform viewport;
        private readonly RectTransform content;
        private readonly ScrollRect scroll;
        private readonly Text summary, stars, warning;
        private readonly Button resume;
        private readonly Text soundLabel;
        private readonly HudIcon speaker;
        private readonly List<Button> cards = new List<Button>();
        private int suggested;
        private int columns;
        private bool resetScroll;
        internal GameObject Root { get; }
        internal Button Sound { get; }

        internal LobbyView(Transform parent, HudElements ui, Action<int> choose)
        {
            this.ui = ui;
            this.choose = choose;
            Root = ui.Panel(parent, "Lobby", ui.Theme.lobbyBackground, 0, 0).gameObject;
            page = HudElements.Rect(Root.transform, "Catalogue", 600, 850);
            var top = HudElements.Rect(page, "Top", 552, 126);
            top.anchorMin = top.anchorMax = new Vector2(.5f, 1);
            top.anchoredPosition = Vector2.down * 71;
            ui.Label(top, "Heading", "Chọn màn", ui.Theme.headingSize, 284, 0, 26);
            summary = ui.Label(top, "Completed", "", 28, 300, -91, -29);
            var score = ui.Panel(top, "Score", ui.Theme.ink, 176, 51, 151, -29);
            stars = ui.Label(score.transform, "TotalStars", "", 28, 114, -20, 1, Color.white);
            ui.Icon(score.transform, HudIcon.Shape.Star, 34, 54, 1, ui.Theme.gold);

            viewport = ui.Panel(page, "LevelList", Color.clear, 552, 500).rectTransform;
            viewport.gameObject.AddComponent<RectMask2D>();
            scroll = viewport.gameObject.AddComponent<ScrollRect>();
            content = HudElements.Rect(viewport, "Cards", 552, 500);
            content.anchorMin = content.anchorMax = content.pivot = new Vector2(.5f, 1);
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 55;

            var footer = HudElements.Rect(page, "Footer", 552, 120);
            footer.anchorMin = footer.anchorMax = new Vector2(.5f, 0);
            footer.anchoredPosition = Vector2.up * 67;
            resume = ui.ActionButton(footer, "Continue", "", ui.Theme.gold,
                ui.Theme.continueWidth, ui.Theme.continueHeight, 0, -6);
            resume.onClick.AddListener(() => this.choose(suggested));
            warning = ui.Label(footer, "Warning", "", 24, 540, 0, 54);
            // Neo ở góc sảnh, ngoài vùng cuộn và độc lập với số cột của danh sách.
            Sound = ui.ActionButton(Root.transform, "Sound", null, ui.Theme.soundFace, 136, 56, 0, 0);
            var soundRect = (RectTransform)Sound.transform;
            soundRect.anchorMin = soundRect.anchorMax = Vector2.up;
            speaker = ui.Icon(soundRect, HudIcon.Shape.Speaker, 32, -44, 2, ui.Theme.ink);
            soundLabel = ui.Label(soundRect, "Label", "", 24, 90, 19, 2);
            Root.SetActive(false);
        }

        internal void SetSound(bool enabled)
        {
            soundLabel.text = enabled ? "Tắt âm" : "Bật âm";
            speaker.Symbol = enabled ? HudIcon.Shape.Speaker : HudIcon.Shape.Muted;
            speaker.SetVerticesDirty();
        }

        internal void Show(IReadOnlyList<LevelDefinition> levels, LevelProgress progress)
        {
            scroll.StopMovement();
            foreach (Button old in cards)
            {
                old.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(old.gameObject);
            }
            cards.Clear();
            summary.text = $"Đã vượt {progress.Completed}/{levels.Count} màn";
            stars.text = $"{progress.TotalStars}/{3 * levels.Count}";
            warning.text = progress.Warning ?? "";
            suggested = progress.ContinueIndex(levels);
            resume.GetComponentInChildren<Text>(true).text =
                progress.Completed == levels.Count ? "Chơi lại" : "Tiếp tục";

            for (int i = 0; i < Mathf.Max(MinimumCardSlots, levels.Count); i++)
            {
                int index = i;
                bool future = i >= levels.Count;
                bool open = progress.Unlocked(levels, i);
                int best = future ? 0 : progress.Stars(levels[i].Id);
                Color background = future ? ui.Theme.futureCard :
                    !open ? ui.Theme.lockedCard : ui.Theme.openCard;

                var card = ui.ActionButton(content, "Level" + (i + 1), null, background, CardWidth, CardHeight, 0, 0);
                cards.Add(card);
                card.interactable = open;
                card.transition = open ? Selectable.Transition.ColorTint : Selectable.Transition.None;
                if (open)
                {
                    // Giữ phản hồi Hover và Pressed, bỏ màu bám khi EventSystem giữ lựa chọn.
                    var colors = card.colors;
                    colors.selectedColor = colors.normalColor;
                    card.colors = colors;
                    card.onClick.AddListener(() => choose(index));
                }

                Color ink = open ? ui.Theme.ink : ui.Theme.lockedInk;
                // Bỏ 5/96 chiều cao bóng ButtonFrame. Khóa nằm riêng ngoài vùng tiêu đề.
                float height = card.image.rectTransform.rect.height;
                float face = height * (91f / 96f);
                float numberY = height * .5f - face * .30f;
                float detailY = height * .5f - face * .68f;
                ui.Label(card.transform, "Number", $"Màn {i + 1}", ui.Theme.numberSize, 156, 0, numberY, ink);
                if (open)
                {
                    var row = HudElements.Rect(card.transform, "Best", 144, 42, 0, detailY);
                    for (int k = 0; k < 3; k++)
                        ui.Icon(row, HudIcon.Shape.Star, ui.Theme.cardStarSize, 48 * (k - 1), 0, ui.Theme.gold)
                            .SetRating(k < best);
                }
                else
                {
                    ui.Icon(card.transform, HudIcon.Shape.Lock, 32, 94, numberY, ink);
                    string hint = future ? "Sắp ra mắt" : $"Vượt màn {i}";
                    ui.Label(card.transform, "Hint", hint, ui.Theme.hintSize, 236, 0, detailY, ink);
                }
            }
            resetScroll = true;
            Root.SetActive(true);
        }

        internal void Fit(Vector2 canvasSize, float scale)
        {
            if (!Root.activeSelf)
                return;
            // Khung ngang thấp vẫn thấy đủ hai hàng thẻ.
            scale = Mathf.Min(scale, Mathf.Min(1.42f, canvasSize.x / 570f));
            float height = canvasSize.y / scale;
            int gap = ui.Theme.cardGap;
            int columnWidth = CardWidth + gap;
            int count = Mathf.Clamp(Mathf.FloorToInt((canvasSize.x / scale - 20) / columnWidth), 2, 5);
            if (!resetScroll && columns == count && Mathf.Approximately(page.rect.height, height) &&
                Mathf.Approximately(page.localScale.x, scale))
                return;

            float width = count * columnWidth;
            float stride = CardHeight + gap;
            var soundRect = (RectTransform)Sound.transform;
            soundRect.anchoredPosition = new Vector2(80, -40) * scale;
            soundRect.localScale = page.localScale = Vector3.one * scale;
            page.sizeDelta = new Vector2(width, height);
            content.sizeDelta = new Vector2(width, ((cards.Count + count - 1) / count) * stride);
            // Căn cả hàng trong khung cuộn. Khi đủ chỗ không để tiêu đề
            // của hàng kế tiếp bị cắt ngay lúc mở sảnh.
            float rows = Mathf.Max(1, Mathf.FloorToInt((height - 270) / stride));
            viewport.sizeDelta = new Vector2(width, Mathf.Min(content.sizeDelta.y, rows * stride));
            for (int i = 0; i < cards.Count; i++)
            {
                var rect = (RectTransform)cards[i].transform;
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1);
                rect.anchoredPosition = new Vector2((i % count + .5f) * columnWidth - width / 2,
                    -(i / count + .5f) * stride);
            }
            float desired = content.anchoredPosition.y;
            float visible = viewport.sizeDelta.y;
            if (resetScroll)
            {
                float top = suggested / count * stride;
                if (top + gap * .5f < desired)
                    desired = top;
                else if (top + stride - gap * .5f > desired + visible)
                    desired = top + stride - visible;
            }
            content.anchoredPosition = Vector2.up * Mathf.Clamp(desired, 0, content.sizeDelta.y - visible);
            columns = count;
            resetScroll = false;
        }
    }
}
