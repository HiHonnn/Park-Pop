using System.Collections;
using CarMatch.Domain;
using CarMatch.Presentation;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.Application
{
    // V02 chỉ xem thử đường đi. V03 sẽ thay thành phần này khi có resolver.
    public sealed class BoardPreview : MonoBehaviour
    {
        [SerializeField] private BoardView board;
        [SerializeField] private Button switchBoard;
        [SerializeField] private Text dimensions;

        private LevelDefinition level;
        private PuzzleState state;
        private bool wide;
        private bool busy;

        private void OnEnable()
        {
            board.CarPressed += PreviewPath;
            switchBoard.onClick.AddListener(SwitchFixture);
            LoadFixture();
        }

        private void OnDisable()
        {
            board.CarPressed -= PreviewPath;
            switchBoard.onClick.RemoveListener(SwitchFixture);
            StopAllCoroutines();
        }

        private void SwitchFixture()
        {
            if (busy)
                return;

            wide = !wide;
            LoadFixture();
        }

        private void LoadFixture()
        {
            (level, state) = BoardFixtures.Create(wide);
            board.Build(level, state);
            dimensions.text = $"{level.Width} × {level.Height}";
            SetBusy(false);
        }

        private void PreviewPath(int id)
        {
            if (busy)
                return;

            PathResult result = Pathfinder.FindExitPath(level, state, id);
            if (!result.Found && result.Failure != MoveFailure.Blocked)
                return;

            SetBusy(true);
            StartCoroutine(Play(board.GetCar(id), result));
        }

        private IEnumerator Play(CarView car, PathResult result)
        {
            if (result.Found)
            {
                yield return car.Follow(result.Path);
                // Giữ xe ở cửa đủ lâu để quan sát, sau đó trả về đúng snapshot ban đầu.
                yield return new WaitForSeconds(0.4f);
                car.Restore(result.Path[0]);
                // Ray ở frame kế tiếp phải thấy collider đã về ô cũ, kể cả trước FixedUpdate.
                Physics.SyncTransforms();
            }
            else
            {
                yield return car.Shake();
            }

            SetBusy(false);
        }

        private void SetBusy(bool value)
        {
            busy = value;
            switchBoard.interactable = !value;
        }
    }
}
