using System.Collections;
using System.Collections.Generic;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Presentation;
using CarMatch.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CarMatch.Application
{
    public sealed class GameController : MonoBehaviour
    {
        private enum Phase { Start, Loading, Playing, Resolving, Win, Lose, LoadError }
        private enum Stage { Idle, Blocked, Shifting, Driving, Waiting, Parked, Matching, Compacting }
        private const int MaxPending = 7;
        private const float DriveSpeed = 7f;
        private const float SlideSpeed = 6f;

        [SerializeField] private BoardView board;
        [SerializeField] private GameHud hud;
        [SerializeField, Min(0f)] private float pressInterval = .12f;

        private readonly List<CarMotion> pending = new List<CarMotion>(MaxPending);
        private readonly HashSet<int> moving = new HashSet<int>();
        private int pressFrame = -1;
        private double nextPress;
        private bool lostFocus;
        private bool waitForRelease;
        private float stageTime;
        private float stalled;
        private int shakes;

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

        internal int PendingCount => pending.Count;
        internal int MatchCount { get; private set; }
        internal string MotionStage => stage == Stage.Blocked ? "Idle" : stage.ToString();
        internal bool IsMoving(int carId) => moving.Contains(carId);
        internal bool IsParked(int carId) => board.Bay && board.Bay.IsParked(carId);

        internal bool IsWaiting(int carId)
        {
            foreach (CarMotion motion in pending)
                if (motion.Id == carId)
                    return motion.WaitReason != null;
            return false;
        }

        internal int ReservedIndex(int carId)
        {
            if (!board.Bay)
                return -1;
            int slot = board.Bay.ReservedIndex(carId);
            if (slot >= 0)
                return slot;

            // Bỏ qua nhóm đang hiện. Mỗi nhóm kế dùng thứ tự tại lệnh chốt
            // hoặc lệnh mới nhất nếu nhóm đó vẫn đang nhận xe.
            bool visible = true;
            for (int i = 0; i < pending.Count; i++)
            {
                MovePlan plan = pending[i].Plan;
                if (!plan.ClosesGroup && i + 1 < pending.Count)
                    continue;
                if (!visible)
                {
                    var order = plan.Move.HolderAfterInsert;
                    for (int j = 0; j < order.Count; j++)
                        if (order[j] == carId)
                            return j;
                }
                visible = false;
            }
            return -1;
        }

        private void OnApplicationFocus(bool focused)
        {
            // Lúc khởi động, Editor có thể chưa có focus. Chỉ khóa phiên đã
            // vào sân, đồng thời đợi nhả mọi con trỏ còn giữ qua đổi focus.
            lostFocus = !focused && state != null;
            if (!focused)
#if UNITY_WEBGL && !UNITY_EDITOR
                // Unity có thể xóa trạng thái chuột lúc blur dù nút còn giữ.
                // Canvas xác nhận lần nhấn chuột mới, kể cả khi nhả ở tab khác.
                waitForRelease = Touchscreen.current?.press.isPressed == true;
#else
                waitForRelease = true;
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void CarMatch_InstallMouseFocusGuard();
#endif

        private void OnEnable()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            CarMatch_InstallMouseFocusGuard();
#endif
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
            StopAllCoroutines();
            pending.Clear();
            moving.Clear();
            MatchCount = shakes = 0;
            stageTime = stalled = 0f;
            pressFrame = Time.frameCount;
            nextPress = 0;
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
            if (phase != Phase.Playing || lostFocus || waitForRelease || pressFrame == Time.frameCount)
                return;
            pressFrame = Time.frameCount;
            if (PendingCount >= MaxPending)
            {
                hud.ShowBusy();
                return;
            }
            double now = Time.unscaledTimeAsDouble;
            if (now < nextPress)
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

            nextPress = now + pressInterval;
            var plan = new MovePlan(generation, ++seq, move, path.Path);
            state = move.ResultingState;
            if (state.Status != GameStatus.Playing)
                phase = Phase.Resolving;
            CarView car = board.GetCar(id);
            car.DisableSelection();
            pending.Add(new CarMotion(plan, car));
            if (PendingCount == 1)
            {
                activePlan = plan;
                stage = Stage.Driving;
            }
            if (stage != Stage.Compacting)
                ReserveVisibleGroup();
            hud.ShowRemaining(state.RemainingCarIds.Count);
        }

        private void ReserveVisibleGroup()
        {
            foreach (CarMotion motion in pending)
            {
                MovePlan plan = motion.Plan;
                if (plan.ClosesGroup || motion == pending[PendingCount - 1])
                {
                    board.Bay.Reserve(plan.Move.HolderAfterInsert);
                    return;
                }
            }
        }

        private void ParkingError(string detail)
        {
            if (PendingCount > 0)
                CancelPresentation();
            phase = Phase.LoadError;
            Debug.LogWarning(detail);
            hud.ShowLoadError("Không có đường nối tới bãi đỗ.");
        }

        private IEnumerator Shake(int id, int session)
        {
            shakes++;
            if (PendingCount == 0)
                stage = Stage.Blocked;
            yield return board.GetCar(id).Shake();
            if (session != generation)
                yield break;
            shakes--;
            if (shakes == 0 && stage == Stage.Blocked)
                stage = Stage.Idle;
        }

        private void LateUpdate()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // EventSystem đã xử lý xong. Không giữ lần nhấn lên UI hoặc nền cho xe.
            if (Mouse.current?.leftButton.wasPressedThisFrame == true)
                CarView.TakeMousePress();
#endif
            if (waitForRelease && !lostFocus &&
                Mouse.current?.leftButton.isPressed != true && Touchscreen.current?.press.isPressed != true)
                waitForRelease = false;

            moving.Clear();
            if (PendingCount == 0 || activePlan.Session != generation)
                return;

            // Khi xe đã rẽ xuống, giữ cố định hàng đỗ tới cuối cạnh. Nếu có
            // lệnh chèn mới, dịch cả hàng cùng xe vừa tới trước khi xác nhận.
            ParkingBayView bay = board.Bay;
            CarMotion head = pending[0];
            bool aligned = !head.Entering && bay.AlignParked(board, SlideSpeed * Time.deltaTime, moving);
            bool shifting = moving.Count > 0;
            bool arrivedBeforeStep = head.Arrived;
            for (int i = 0; i < PendingCount; i++)
            {
                CarMotion motion = pending[i];
                if (motion.Step(pending, i, bay, aligned, DriveSpeed * Time.deltaTime))
                    moving.Add(motion.Id);
            }

            if (stage == Stage.Compacting)
            {
                if (aligned)
                    CompleteHead();
                return;
            }
            if (stage == Stage.Matching || stage == Stage.Parked)
            {
                AdvanceMatch();
                return;
            }
            if (!arrivedBeforeStep || !aligned)
            {
                stage = shifting ? Stage.Shifting : moving.Count > 0 ? Stage.Driving : Stage.Waiting;
                CheckProgress();
                return;
            }
            if (activePlan.Move.MatchedCarIds.Count == 0)
                CompleteHead();
            else
            {
                stage = Stage.Parked;
                stageTime = 0f;
            }
        }

        private void AdvanceMatch()
        {
            stageTime += Time.deltaTime;
            if (stage == Stage.Parked)
            {
                if (stageTime < .10f)
                    return;
                stage = Stage.Matching;
                MatchCount++;
                stageTime = 0f;
            }
            const float duration = .38f;
            MoveResult move = activePlan.Move;
            if (stageTime < duration)
            {
                foreach (int id in move.MatchedCarIds)
                    board.GetCar(id).Pulse(stageTime / duration);
                return;
            }
            board.Bay.RemoveMatch(board, move.MatchedCarIds);
            board.Bay.Reserve(move.ResultingState.HolderCarIds);
            stage = Stage.Compacting;
        }

        private void CompleteHead()
        {
            presentedState = activePlan.Move.ResultingState;
            presentedSeq = activePlan.Seq;
            pending.RemoveAt(0);
            stalled = 0f;
            if (PendingCount == 0)
            {
                activePlan = null;
                stage = shakes > 0 ? Stage.Blocked : Stage.Idle;
                PresentState();
                return;
            }
            activePlan = pending[0].Plan;
            ReserveVisibleGroup();
            stage = Stage.Driving;
        }

        private void CheckProgress()
        {
            stalled = moving.Count > 0 ? 0f : stalled + Time.deltaTime;
            if (stalled < 2f)
                return;
            foreach (var car in pending)
                Debug.LogWarning($"Xe {car.Id}, seq {car.Plan.Seq}, ô ({car.Current.X},{car.Current.Y}), chờ {car.WaitReason}");
            stalled = 0f;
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
