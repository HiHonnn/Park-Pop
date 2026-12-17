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
    public sealed partial class GameController : MonoBehaviour
    {
        private enum Phase { Start, Loading, Lobby, Playing, ConfirmExit, Resolving, Win, Lose, LoadError }
        private enum Stage { Idle, Blocked, Shifting, Driving, Waiting, Parked, Matching, Compacting }
        private const int MaxPending = 7;

        [Header("Liên kết")]
        [SerializeField, Tooltip("Sân quản lý xe, làn và bãi. Giữ BoardView của scene.")]
        private BoardView board;
        [SerializeField, Tooltip("Giao diện của GameplayCanvas. Giữ GameHud của scene.")]
        private GameHud hud;
        [SerializeField, InspectorName("Audio"), Tooltip("Nhạc, mức trộn và tệp âm dùng chung trên Board.")]
        private SfxPlayer sfx = new SfxPlayer();
        [Header("Chuyển động và chọn xe · áp dụng khi bắt đầu lại")]
        [SerializeField, Range(4, 10), Tooltip("Tốc độ theo ô/giây, gồm rẽ và vào bãi. Tăng để xe tới nhanh hơn, có thể đổi thời gian và sao.")]
        private int moveSpeed = 7;
        [SerializeField, Range(50, 300), Tooltip("Khoảng dừng trước khi ghép ba, mili giây. Tăng để thấy xe vừa vào bãi lâu hơn, xe sau chờ lâu hơn.")]
        private int matchDelayMs = 100;
        [SerializeField, Range(200, 800), Tooltip("Tổng thời gian nháy và thu nhỏ khi ghép ba, mili giây. Tăng làm hiệu ứng chậm và có thể kéo dài hàng chờ.")]
        private int matchDurationMs = 380;
        [SerializeField, Range(.08f, .3f), Tooltip("Khoảng cách giữa hai lần chọn xe hợp lệ, giây. 0,12 là 120 ms. Giảm để chọn nhanh hơn, dễ dồn hàng.")]
        private float pressInterval = .12f;

        private readonly List<CarMotion> pending = new List<CarMotion>(MaxPending);
        private readonly HashSet<int> moving = new HashSet<int>();
        private int pressFrame = -1;
        private bool lostFocus;
        private bool waitForRelease;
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
        private LevelProgress progress;
        private System.Func<string, string> readProgress;
        private System.Action<string, string> writeProgress;
        private bool trackProgress;
        private int stars;
        private bool presentationPaused;
        private float presentationSpeed = 1f;

#if UNITY_EDITOR
        private bool demoActive;
        private int highlightedId = -1;

        public int DemoSession => generation;
        public int DemoStep => demoActive ? seq : 0;
        public PuzzleState DemoState => demoActive ? state : null;
        public bool DemoSettled => demoActive && state != null && state == presentedState &&
            PendingCount == 0 && presentedSeq == seq && stage == Stage.Idle;
        public bool DemoReady => DemoSettled && !presentationPaused && phase == Phase.Playing &&
            pressFrame != Time.frameCount && ActiveUs >= nextPressUs;

        // Nháp cũ không kèm lịch. Dashboard truyền đúng cấu hình đã xác thực
        // của lần giải, không tự đọc lại Resources hoặc hồ sơ người chơi.
        public void BeginDemo(LevelDefinition level) => StartDemo(level, null);

        public void BeginDemoWithRules(LevelDefinition level, LevelRules rules) =>
            StartDemo(level, rules ?? throw new System.ArgumentNullException(nameof(rules)));

        private void StartDemo(LevelDefinition level, LevelRules demoRules)
        {
            if (level == null)
                throw new System.ArgumentNullException(nameof(level));
            if (!isActiveAndEnabled || (!demoActive && phase != Phase.Start))
                throw new System.InvalidOperationException("Cần phiên trình diễn riêng từ màn hình Chơi.");

            if (!demoActive)
                UnbindPlayer();
            demoActive = true;
            CancelPresentation();
            highlightedId = -1;
            levels = new[] { level };
            levelIndex = 0;
            trackProgress = false;
            state = presentedState = PuzzleRules.CreateInitialState(level);
            board.Build(level, state);
            hud.ShowDemo(level.Order, level.Cars.Count);
            rules = demoRules;
            StartTraffic();
            PresentState();
            SetPause(PauseReason.Replay, true);
        }

        public void HighlightDemo(int id)
        {
            if (!demoActive)
                return;
            if (id != -1 && (!DemoSettled || !board.IsReady(id)))
                throw new System.InvalidOperationException($"Xe {id} chưa sẵn sàng.");
            if (highlightedId != -1)
                board.GetCar(highlightedId).Highlight(false);
            highlightedId = id;
            if (id != -1)
                board.GetCar(id).Highlight(true);
            hud.ShowDemoTarget(id);
        }

        public bool TryDemoMove(int id)
        {
            if (!demoActive)
                return false;
            // Cửa sổ Editor có thể gửi lệnh giữa hai LateUpdate. Không tính
            // thời gian trước lệnh đầu vào chuyển động hoặc lịch giao thông.
            SyncTime();
            if (!DemoReady || (highlightedId != -1 && id != highlightedId) || !board.IsReady(id))
                return false;
            if (highlightedId != -1)
                HighlightDemo(-1);
            int before = seq;
            AcceptSelection(id);
            return seq == before + 1;
        }

        public void SetDemoPlayback(bool paused, float speed)
        {
            if (!demoActive)
                return;
            if (speed != .5f && speed != 1f && speed != 2f)
                throw new System.ArgumentOutOfRangeException(nameof(speed));
            SyncTime();
            clock.Pause(PauseReason.Replay, paused);
            SetPresentationPlayback(clock.Paused, speed);
        }

        public void EndDemo()
        {
            if (!demoActive)
                return;
            demoActive = false;
            highlightedId = -1;
            CancelPresentation();
            levels = null;
            phase = Phase.Start;
            hud.HideDemo();
            if (isActiveAndEnabled)
            {
                hud.ShowStart();
                BindPlayer();
            }
        }
#endif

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
            if (deferredOrder != null)
                for (int i = 0; i < deferredOrder.Count; i++)
                    if (deferredOrder[i] == carId)
                        return i;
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
            if (!focused && state == null)
                sfx.StopAll();
#if UNITY_EDITOR
            if (demoActive)
                return;
#endif
            SyncTime();
#if UNITY_WEBGL && !UNITY_EDITOR
            // DOM giữ mốc blur và focus sớm hơn thông báo của Unity.
            if (!focused)
                waitForRelease = Touchscreen.current?.press.isPressed == true;
#else
            lostFocus = !focused;
            SetPause(PauseReason.Focus, lostFocus);
            if (!focused)
                waitForRelease = Mouse.current?.leftButton.isPressed == true ||
                    Touchscreen.current?.press.isPressed == true;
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
            sfx.Initialize(gameObject);
            BindPlayer();
            phase = Phase.Start;
            levels = null;
            state = null;
            levelIndex = 0;
            hud.ShowStart();
        }

        private void OnDisable()
        {
            sfx.EndMusic();
            sfx.StopAll();
#if UNITY_EDITOR
            if (demoActive)
            {
                EndDemo();
                return;
            }
#endif
            UnbindPlayer();
            CancelPresentation();
        }

        private void BindPlayer()
        {
            board.CarPressed += SelectCar;
            hud.Bind(Play, Restart, Next, RequestExit, Resume, ReturnToLobby, ChooseLevel);
            hud.SoundRequested += ToggleSound;
            hud.SetSound(sfx.Enabled);
        }

        private void UnbindPlayer()
        {
            board.CarPressed -= SelectCar;
            hud.Unbind(Play, Restart, Next, RequestExit, Resume, ReturnToLobby);
            hud.SoundRequested -= ToggleSound;
        }

        private void ToggleSound()
        {
            if (phase != Phase.Lobby)
                return;
            sfx.Toggle();
            hud.SetSound(sfx.Enabled);
        }

#if UNITY_EDITOR
        internal void SetSoundTest(System.Action<string> record, System.Func<bool> read,
            System.Action<bool> write, bool simulate)
        {
            sfx.ConfigureTest(record, read, write, simulate);
            hud.SetSound(sfx.Enabled);
        }
#endif

        private void RefreshSound()
        {
            bool inactive = lostFocus || hidden;
#if UNITY_EDITOR
            inactive |= demoActive;
#endif
            sfx.SetSuspended(inactive, phase == Phase.ConfirmExit);
        }

        private void CancelPresentation()
        {
            phase = Phase.Loading;
            sfx.StopGameplay();
            RefreshSound();
            generation++;
            presentationPaused = false;
            presentationSpeed = 1f;
            StopAllCoroutines();
            pending.Clear();
            moving.Clear();
            MatchCount = shakes = 0;
            stalled = 0f;
            pressFrame = Time.frameCount;
            ResetRun();
            activePlan = null;
            stage = Stage.Idle;
            seq = presentedSeq = 0;
            stars = 0;
            state = presentedState = null;
            hud.CoverBoard(false);
            hud.ClearTraffic();
            board.Clear();
        }

        private void Play()
        {
            if (phase != Phase.Start)
                return;

            SyncTime();
            sfx.BeginMusic();
            sfx.Play(SfxId.UiClick);
            CancelPresentation();
            StartCoroutine(StartAfterClick(generation));
        }

        private IEnumerator StartAfterClick(int session)
        {
            // Button.onClick chạy khi nhả. Giữ màn phủ đến khi EventSystem xử lý hết frame đó.
            yield return null;
            if (generation == session && phase == Phase.Loading)
                LoadLobby(LevelRepository.LoadAll());
        }

        private void Restart()
        {
#if UNITY_EDITOR
            if (demoActive)
                return;
#endif
            if (phase == Phase.Start || phase == Phase.Loading || phase == Phase.Lobby)
                return;

            sfx.Play(SfxId.UiClick);
            CancelPresentation();
            if (levels == null || catalog == null)
                LoadCatalogue(LevelRepository.LoadAll(), trackProgress);
            else
                StartLevel();
        }

        // QA có thể thay cả hai delegate trước khi nhấn Chơi, không cần đổi khóa PlayerPrefs.
        internal void SetProgressStorage(System.Func<string> read, System.Action<string> write)
        {
            if (read == null || write == null)
                throw new System.ArgumentNullException();
            SetKeyedProgressStorage(key => key == LevelProgress.Key ? EmptyAsMissing(read()) : null,
                (key, value) =>
                {
                    if (key != LevelProgress.Key)
                        throw new System.InvalidOperationException();
                    write(value);
                });
        }

        private static string EmptyAsMissing(string value) => value == "" ? null : value;

        internal void SetKeyedProgressStorage(System.Func<string, string> read, System.Action<string, string> write)
        {
            if (read == null || write == null)
                throw new System.ArgumentNullException();
            readProgress = read;
            writeProgress = write;
        }

        private void LoadLobby(LevelLoadResult result) => LoadCatalogue(result, true);

        // Đường vào trực tiếp cho fixture cũ, không đọc hoặc ghi tiến độ thật.
        private void LoadLevels(LevelLoadResult result) => LoadCatalogue(result, false);

        private void LoadCatalogue(LevelLoadResult result, bool openLobby)
        {
            if (phase != Phase.Loading || !openLobby)
                CancelPresentation();
            catalog = null;
            progress = null;
            trackProgress = openLobby;

            if (!result.Success)
            {
                levels = null;
                phase = Phase.LoadError;
                Debug.LogWarning(string.Join("\n", result.Errors));
                hud.ShowLoadError(result.Errors[0]);
                return;
            }

            // Repository đã kiểm tra toàn bộ tập màn và sắp theo order.
            try
            {
                var ids = new HashSet<string>();
                foreach (var level in result.Levels)
                    ids.Add(level.Id);
                // Fixture QA có thể chỉ chứa một màn trong bảng phát hành.
                if (!openLobby)
                    foreach (var level in LevelRepository.LoadAll().Levels)
                        ids.Add(level.Id);
                catalog = LevelRulesCatalog.Load(ids);
            }
            catch (System.FormatException error)
            {
                levels = result.Levels;
                phase = Phase.LoadError;
                Debug.LogWarning(error.Message);
                hud.ShowLoadError(error.Message, openLobby);
                return;
            }
            levels = result.Levels;
            levelIndex = 0;
            progress = CreateProgress();
            if (openLobby)
                ShowLobby();
            else
                StartLevel();
        }

        private LevelProgress CreateProgress() => trackProgress
            ? new LevelProgress(levels, readProgress, writeProgress)
            : new LevelProgress(levels, _ => null, (_, _) => { });

        private void ShowLobby()
        {
            phase = Phase.Lobby;
            hud.ShowLobby(levels, progress, catalog);
        }

        private void ChooseLevel(int index)
        {
            if (phase != Phase.Lobby || !progress.Unlocked(levels, index))
                return;
            sfx.Play(SfxId.UiClick);
            CancelPresentation();
            if (catalog == null)
            {
                LoadLobby(LevelRepository.LoadAll());
                return;
            }
            levelIndex = index;
            StartLevel();
        }

        private void RequestExit()
        {
#if UNITY_EDITOR
            if (demoActive)
                return;
#endif
            SyncTime();
            if (phase != Phase.Playing && (phase != Phase.Resolving || clock.Phase != RunPhase.Finishing))
                return;
            sfx.Play(SfxId.UiClick);
            beforeModal = phase;
            phase = Phase.ConfirmExit;
            SetPause(PauseReason.Modal, true);
            hud.ConfirmExit(true);
        }

        private void Resume()
        {
            if (phase != Phase.ConfirmExit)
                return;
            SyncTime();
            pressFrame = Time.frameCount;
            sfx.Play(SfxId.UiClick);
            phase = beforeModal;
            SetPause(PauseReason.Modal, false);
            hud.ConfirmExit(false);
        }

        // Đồng hồ cục bộ cho chuyển động và hiệu ứng, không đổi Time.timeScale.
        private void SetPresentationPlayback(bool paused, float speed)
        {
            presentationPaused = paused;
            presentationSpeed = speed;
            board.SetPlayback(paused, speed);
        }

        private void ReturnToLobby()
        {
            if (phase == Phase.LoadError && levels != null && catalog == null && trackProgress)
                progress = CreateProgress();
            else if (phase != Phase.ConfirmExit && phase != Phase.Win && phase != Phase.Lose)
                return;
            sfx.Play(SfxId.UiClick);
            CancelPresentation();
            ShowLobby();
        }

        private void StartLevel()
        {
            state = presentedState = PuzzleRules.CreateInitialState(Level);
            board.Build(Level, state);
            rules = catalog.For(Level.Id);
            hud.ShowRemaining(state.RemainingCarIds.Count);
            hud.ShowLevel(levelIndex + 1, levels.Count, rules);
            StartTraffic();
            if (rules.UsesDefault)
                Debug.LogWarning($"Scoring/Stars.json · {Level.Id} dùng ngưỡng mặc định.");
            PresentState();
            SyncTime();
            SetPause(PauseReason.Focus, lostFocus);
            SetPause(PauseReason.Hidden, hidden);
        }

        private void StartTraffic()
        {
            traffic = new TrafficCycle(rules?.Traffic);
            if (!traffic.Enabled)
                return;
            board.BuildTraffic();
            hud.StartTraffic(board.BoardCamera, Level.Id);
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
#if UNITY_EDITOR
            if (demoActive)
                return;
#endif
            // Focus và trạng thái nhả nút thuộc input người chơi, không áp dụng
            // cho lệnh theo ID khi cửa sổ Editor đang giữ focus.
            SyncTime();
            if (!lostFocus && !waitForRelease && !clock.Paused)
                AcceptSelection(id);
        }

        private void AcceptSelection(int id)
        {
            if (phase != Phase.Playing || pressFrame == Time.frameCount)
                return;
            pressFrame = Time.frameCount;
            if (PendingCount >= MaxPending)
            {
                hud.ShowBusy();
                return;
            }
            if (ActiveUs < nextPressUs)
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

            clock.Accept(move.Status);
            nextPressUs = ActiveUs + pressUs;
            var plan = new MovePlan(generation, ++seq, move, path.Path);
            state = move.ResultingState;
            if (state.Status != GameStatus.Playing)
            {
                phase = Phase.Resolving;
                if (state.Status == GameStatus.Lose)
                    hud.LockExit();
            }
#if UNITY_EDITOR
            if (demoActive)
                hud.ShowSteps(seq);
#endif
            CarView car = board.GetCar(id);
            car.DisableSelection();
            board.RefreshReady(Level, state);
            pending.Add(new CarMotion(plan, car, traffic.Enabled, cellsPerSecond));
            if (PendingCount == 1)
            {
                activePlan = plan;
                stage = Stage.Driving;
            }
            if (stage != Stage.Compacting)
                ReserveVisibleGroup();
            hud.ShowRemaining(state.RemainingCarIds.Count);
            Trace("Accepted", plan);
            sfx.Play(SfxId.CarSelect);
            ResolveTraffic();
            ShowTraffic();
            if (state.Status == GameStatus.Win)
            {
                Trace("LogicWin", plan);
                RecordWin(plan.Session);
            }
        }

        private void ReserveVisibleGroup()
        {
            foreach (CarMotion motion in pending)
            {
                MovePlan plan = motion.Plan;
                if (plan.ClosesGroup || motion == pending[PendingCount - 1])
                {
                    // Sau khi đã cấp đường ra, chỉ đổi đích logic. Áp dụng
                    // cả nhóm mới ngay khi xe đã đỗ ở ô từng được bảo đảm.
                    if (traffic.Enabled && pending[0].PassedLine && !pending[0].Arrived)
                    {
                        deferredOrder = plan.Move.HolderAfterInsert;
                        board.Bay.ShowReservations(deferredOrder);
                    }
                    else
                        board.Bay.Reserve(plan.Move.HolderAfterInsert);
                    return;
                }
            }
        }

        private void ParkingError(string detail)
        {
#if UNITY_EDITOR
            if (demoActive)
                throw new System.InvalidOperationException(detail);
#endif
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
            // Lắc trùng hoặc xe đã sẵn sàng sẽ kết thúc trước frame đầu tiên.
            IEnumerator shake = board.GetCar(id).Shake(() => clock.PresentationUs);
            if (shake.MoveNext())
            {
                sfx.Play(SfxId.CarBlocked);
                do { yield return shake.Current; } while (shake.MoveNext());
            }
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

            SyncTime();
            sfx.TickMusic(MusicContext(), Time.unscaledDeltaTime);
        }

        private MusicState MusicContext()
        {
            if (phase == Phase.Win || phase == Phase.Lose)
                return MusicState.Result;
            if (phase != Phase.Playing && phase != Phase.Resolving && phase != Phase.ConfirmExit)
                return MusicState.Lobby;
            return traffic.Phase == TrafficPhase.Warning || traffic.Closed
                ? MusicState.Traffic : MusicState.Gameplay;
        }

        private void AdvanceMatch(long deltaUs)
        {
            stageUs += deltaUs;
            if (stage == Stage.Parked)
            {
                if (stageUs < parkUs)
                    return;
                stage = Stage.Matching;
                MatchCount++;
                Trace("Matching", activePlan);
                sfx.Play(SfxId.MatchThree);
                stageUs = 0;
            }
            MoveResult move = activePlan.Move;
            if (stageUs < matchUs)
            {
                foreach (int id in move.MatchedCarIds)
                    board.GetCar(id).Pulse(stageUs / (float)matchUs);
                return;
            }
            board.Bay.RemoveMatch(board, move.MatchedCarIds);
            board.Bay.Reserve(move.ResultingState.HolderCarIds);
            if (board.Bay.SlideTimeUs() == 0)
                CompleteHead();
            else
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

        private void CheckProgress(float delta)
        {
            stalled = moving.Count > 0 || traffic.Phase == TrafficPhase.Crossing ? 0f : stalled + delta;
            if (stalled < 2f)
                return;
            foreach (var car in pending)
                Debug.LogWarning($"Phiên {generation}, xe {car.Id}, seq {car.Plan.Seq}, ô " +
                    $"({car.Current.X},{car.Current.Y}) tới ({car.Next.X},{car.Next.Y}), " +
                    $"chờ {car.WaitReason}, pha {traffic.Phase}, quyền {traffic.Owner}");
            stalled = 0f;
        }

        private void PresentState()
        {
#if UNITY_EDITOR
            if (demoActive)
            {
                // Cửa sổ Replay xác minh cả chuỗi trước khi công bố Win.
                phase = presentedState.Status == GameStatus.Playing ? Phase.Playing : Phase.Resolving;
                return;
            }
#endif
            switch (presentedState.Status)
            {
                case GameStatus.Playing:
                    phase = Phase.Playing;
                    break;
                case GameStatus.Win:
                    phase = Phase.Win;
                    clock.Finish();
                    hud.ShowWin(levelIndex + 1, levels.Count, ScoreCs, stars, progress.Warning);
                    sfx.Play(SfxId.LevelWin);
                    break;
                case GameStatus.Lose:
                    clock.Finish();
                    phase = Phase.Lose;
                    hud.ShowLoss(presentedState.LoseReason);
                    sfx.Play(SfxId.LevelLose);
                    break;
            }
        }
    }
}
