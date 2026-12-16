using System.Collections;
using System.Collections.Generic;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Presentation;
using CarMatch.UI;
using UnityEngine;

namespace CarMatch.Application
{
    public sealed class GameController : MonoBehaviour
    {
        private enum Phase { Start, Loading, Playing, Resolving, Win, Lose, LoadError }
        private enum Stage { Idle, Blocked, Shifting, Driving, Parked, Matching, Compacting }

        private sealed class MovePlan
        {
            internal readonly int Session;
            internal readonly int Seq;
            internal readonly MoveResult Move;
            internal readonly IReadOnlyList<Cell> Path;

            internal MovePlan(int session, int seq, MoveResult move, IReadOnlyList<Cell> path)
            {
                Session = session;
                Seq = seq;
                Move = move;
                Path = path;
            }
        }

        [SerializeField] private BoardView board;
        [SerializeField] private GameHud hud;

        private IReadOnlyList<LevelDefinition> levels;
        private int levelIndex;
        private LevelDefinition Level => levels[levelIndex];
        private PuzzleState state;
        private PuzzleState presentedState;
        private MovePlan activePlan;
        private Stage stage;
        private int seq;
        private int presentedSeq;
        private Phase phase;
        private int generation;

        private void OnEnable()
        {
            board.CarPressed += SelectCar;
            hud.Bind(Play, Restart, Next);
            phase = Phase.Start;
            levels = null;
            state = null;
            levelIndex = 0;
            hud.ShowStart();
        }

        private void OnDisable()
        {
            board.CarPressed -= SelectCar;
            hud.Unbind(Play, Restart, Next);
            CancelPresentation();
        }

        private void CancelPresentation()
        {
            phase = Phase.Loading;
            generation++;
            // Cả xe và bãi đỗ đều chạy coroutine trên controller này.
            StopAllCoroutines();
            activePlan = null;
            stage = Stage.Idle;
            seq = presentedSeq = 0;
            state = presentedState = null;
            board.Clear();
        }

        private void Play()
        {
            if (phase != Phase.Start)
                return;

            CancelPresentation();
            StartCoroutine(StartAfterClick());
        }

        private IEnumerator StartAfterClick()
        {
            // Button.onClick chạy khi nhả. Giữ màn phủ đến khi EventSystem xử lý hết frame đó.
            yield return null;
            LoadLevels(LevelRepository.LoadAll());
        }

        private void Restart()
        {
            if (phase == Phase.Start)
                return;

            CancelPresentation();
            if (levels == null)
                LoadLevels(LevelRepository.LoadAll());
            else
                StartLevel();
        }

        private void LoadLevels(LevelLoadResult result)
        {
            if (phase != Phase.Loading)
                CancelPresentation();

            if (!result.Success)
            {
                levels = null;
                phase = Phase.LoadError;
                Debug.LogWarning(string.Join("\n", result.Errors));
                hud.ShowLoadError(result.Errors[0]);
                return;
            }

            // Repository đã kiểm tra toàn bộ tập màn và sắp theo order.
            levels = result.Levels;
            levelIndex = 0;
            StartLevel();
        }

        private void StartLevel()
        {
            state = presentedState = PuzzleRules.CreateInitialState(Level);
            board.Build(Level, state);
            hud.ShowLevel(levelIndex + 1, levels.Count);
            hud.ShowRemaining(state.RemainingCarIds.Count);
            PresentState();
        }

        private void Next()
        {
            if (phase != Phase.Win || levelIndex + 1 >= levels.Count)
                return;

            levelIndex++;
            Restart();
        }

        private void SelectCar(int id)
        {
            if (phase != Phase.Playing)
                return;

            MoveResult move = MoveResolver.TryApplyMove(Level, state, id);
            if (!move.Valid)
            {
                if (move.Failure == MoveFailure.Blocked)
                    StartCoroutine(Shake(id, generation));
                return;
            }

            int slot = 0;
            while (slot < move.HolderAfterInsert.Count && move.HolderAfterInsert[slot] != move.SelectedCarId)
                slot++;
            if (slot == move.HolderAfterInsert.Count || slot >= ParkingBayView.Capacity)
            {
                ParkingError($"Màn {Level.Id}, xe {id}, ô đỗ không hợp lệ.");
                return;
            }

            PathResult path;
            try
            {
                // Tìm đường trên state trước lệnh. Chưa cấp seq hay giữ chỗ nếu không nối được.
                path = Pathfinder.FindParkingPath(Level, state, id, slot);
            }
            catch (System.InvalidOperationException error)
            {
                ParkingError(error.Message);
                return;
            }
            if (!path.Found)
            {
                ParkingError($"Màn {Level.Id}, xe {id}, ô {slot + 1}: {path.Failure}");
                return;
            }

            activePlan = new MovePlan(generation, ++seq, move, path.Path);
            state = move.ResultingState;
            phase = Phase.Resolving;
            board.GetCar(id).DisableSelection();
            board.Bay.Reserve(move.HolderAfterInsert);
            hud.ShowRemaining(state.RemainingCarIds.Count);
            StartCoroutine(Resolve(activePlan));
        }

        private void ParkingError(string detail)
        {
            phase = Phase.LoadError;
            Debug.LogWarning(detail);
            hud.ShowLoadError("Không có đường nối tới bãi đỗ.");
        }

        private IEnumerator Shake(int id, int session)
        {
            phase = Phase.Resolving;
            stage = Stage.Blocked;
            yield return board.GetCar(id).Shake();
            if (session != generation || stage != Stage.Blocked)
                yield break;
            stage = Stage.Idle;
            phase = Phase.Playing;
        }

        private IEnumerator Resolve(MovePlan plan)
        {
            MoveResult move = plan.Move;
            ParkingBayView bay = board.Bay;
            CarView car = board.GetCar(move.SelectedCarId);
            stage = Stage.Shifting;
            yield return bay.AlignParked(board);
            stage = Stage.Driving;
            yield return car.Follow(plan.Path);
            if (plan.Session != generation)
                yield break;

            bay.Arrive(car);
            stage = Stage.Parked;
            if (move.MatchedCarIds.Count > 0)
            {
                yield return new WaitForSeconds(.10f);
                stage = Stage.Matching;
                yield return bay.Match(board, move.MatchedCarIds);
                bay.Reserve(move.ResultingState.HolderCarIds);
                stage = Stage.Compacting;
                yield return bay.AlignParked(board);
            }

            if (plan.Session != generation)
                yield break;
            presentedState = move.ResultingState;
            presentedSeq = plan.Seq;
            activePlan = null;
            stage = Stage.Idle;
            PresentState();
        }

        private void PresentState()
        {
            switch (presentedState.Status)
            {
                case GameStatus.Playing:
                    phase = Phase.Playing;
                    break;
                case GameStatus.Win:
                    phase = Phase.Win;
                    hud.ShowWin(levelIndex + 1, levels.Count);
                    break;
                case GameStatus.Lose:
                    phase = Phase.Lose;
                    hud.ShowLoss(presentedState.LoseReason);
                    break;
            }
        }
    }
}
