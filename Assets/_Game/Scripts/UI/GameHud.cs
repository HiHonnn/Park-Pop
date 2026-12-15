using CarMatch.Domain;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CarMatch.UI
{
    public sealed class GameHud : MonoBehaviour
    {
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

        internal void Bind(UnityAction onRestart, UnityAction onNext)
        {
            restart.onClick.AddListener(onRestart);
            retry.onClick.AddListener(onRestart);
            next.onClick.AddListener(onNext);
        }

        internal void Unbind(UnityAction onRestart, UnityAction onNext)
        {
            restart.onClick.RemoveListener(onRestart);
            retry.onClick.RemoveListener(onRestart);
            next.onClick.RemoveListener(onNext);
        }

        internal void ShowLevel(int number, int count)
        {
            resultPanel.SetActive(false);
            header.SetActive(true);
            level.text = $"Màn {number}/{count}";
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
                LoseReason.HolderFull => "Khay đã đầy.",
                LoseReason.Deadlock => "Không còn xe nào có đường ra.",
                _ => "Hết xe trên bàn nhưng khay vẫn còn xe."
            };
            ShowResult("Thua rồi!", detail, false, "Chơi lại");
        }

        private void ShowResult(string heading, string detail, bool canAdvance, string action)
        {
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
