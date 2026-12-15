using System.Collections;
using System.Collections.Generic;
using CarMatch.Domain;
using CarMatch.Presentation;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.UI
{
    public sealed class HolderView : MonoBehaviour
    {
        [SerializeField] private BoardView board;
        [SerializeField] private RectTransform[] slots;
        [SerializeField] private Image[] icons;

        private LevelDefinition level;
        private IReadOnlyList<int> displayed;

        internal void ResetView(LevelDefinition definition, IReadOnlyList<int> ids)
        {
            level = definition;
            Show(ids);
        }

        internal IEnumerator Play(MoveResult move, Vector3 exit)
        {
            yield return Slide(move.HolderAfterInsert, 0.20f, move.SelectedCarId, exit);

            if (move.MatchedCarIds.Count > 0)
            {
                yield return HighlightMatch(move.MatchedCarIds);
                yield return Slide(move.ResultingState.HolderCarIds, 0.12f);
            }
            else
            {
                Show(move.ResultingState.HolderCarIds);
            }
        }

        private void Show(IReadOnlyList<int> ids)
        {
            displayed = ids;
            for (int i = 0; i < icons.Length; i++)
            {
                Image icon = icons[i];
                icon.rectTransform.localScale = Vector3.one;
                icon.rectTransform.anchoredPosition = slots[i].anchoredPosition;
                icon.enabled = i < ids.Count;
                if (icon.enabled)
                    icon.color = board.BodyColor(level.GetCar(ids[i]).Color);
            }
        }

        private IEnumerator Slide(IReadOnlyList<int> target, float duration,
            int? incomingId = null, Vector3 exit = default)
        {
            IReadOnlyList<int> previous = displayed;
            Show(target);
            if (target.Count == 0)
                yield break;

            // Vị trí đích là chỉ số trong snapshot của Domain, kể cả khi chèn giữa khay.
            for (float time = 0; time < duration; time += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / duration);
                for (int i = 0; i < target.Count; i++)
                {
                    // Canvas và bàn dùng chung camera trực giao. Chiếu lại khi resize.
                    Vector2 start = target[i] == incomingId
                        ? (Vector2)transform.InverseTransformPoint(exit)
                        : slots[IndexOf(previous, target[i])].anchoredPosition;
                    icons[i].rectTransform.anchoredPosition = Vector2.Lerp(start, slots[i].anchoredPosition, t);
                }
                yield return null;
            }
            Show(target);
        }

        private IEnumerator HighlightMatch(IReadOnlyList<int> matched)
        {
            const float duration = 0.32f;
            for (float time = 0; time < duration; time += Time.deltaTime)
            {
                float t = time / duration;
                float scale = t < 0.5f ? 1f + 0.20f * Mathf.Sin(t * Mathf.PI)
                    : Mathf.SmoothStep(1.20f, 0f, (t - 0.5f) * 2f);
                for (int i = 0; i < matched.Count; i++)
                    icons[IndexOf(displayed, matched[i])].rectTransform.localScale = Vector3.one * scale;
                yield return null;
            }
        }

        private static int IndexOf(IReadOnlyList<int> ids, int id)
        {
            for (int i = 0; i < ids.Count; i++)
                if (ids[i] == id)
                    return i;

            throw new KeyNotFoundException($"Không tìm thấy xe {id} trong khay.");
        }
    }
}
