using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CarMatch.Data;
using CarMatch.Domain;

namespace CarMatch.Editor.Solver
{
    // Qua lần reload khi vào Play Mode, đọc lại màn và đối chiếu SHA-256 trước khi dựng.
    [Serializable]
    internal sealed class ReplayRequest
    {
        public string source, sha256, rules, levelId, levelsDirectory, configSha256;
        public int[] ids;
        public int peak;
        [NonSerialized] private DashboardCatalog catalog;

        internal static ReplayRequest From(DashboardSolution solution) => new ReplayRequest
        {
            source = solution.Source, sha256 = solution.Sha256, rules = solution.RulesVersion,
            levelsDirectory = solution.LevelsDirectory, configSha256 = solution.ConfigSha256 ?? "",
            levelId = solution.Level.Id, ids = solution.Ids.ToArray(), peak = solution.Peak
        };

        internal DashboardRow Validate()
        {
            // Nạp lại theo thư mục gốc kể cả khi JSON nằm trong thư mục con.
            // Không dùng đồ thị đối tượng hoặc TextAsset từ trước khi reload.
            if (string.IsNullOrEmpty(levelsDirectory))
                throw new InvalidDataException("Thiếu thư mục màn. Hãy giải lại.");
            catalog = new DashboardCatalog(levelsDirectory);
            var row = catalog.Rows.SingleOrDefault(r => r.Source == source);
            if (row?.Status != DashboardStatus.Valid || row.Level.Id != levelId || row.Sha256 != sha256 ||
                rules != DashboardSolution.CurrentRules)
                throw new InvalidDataException($"Màn hoặc luật đã đổi. Hãy giải lại. {row?.Detail}");
            if (catalog.RulesError != null || (row.ConfigSha256 ?? "") != configSha256)
                throw new InvalidDataException($"Cấu hình đã đổi. Hãy giải lại. {catalog.RulesError}");
            if (ids == null || ids.Length == 0)
                throw new InvalidDataException("Thiếu chuỗi ID.");
            string parking = null;
            string error = SolverMenu.CheckReplay(row.Level, ids, peak, issue => parking = issue);
            if (error != null || parking != null)
                throw new InvalidDataException(error ?? parking);
            CheckSource();
            return row;
        }

        internal void CheckSource()
        {
            if (rules != DashboardSolution.CurrentRules || DashboardRow.Hash(File.ReadAllBytes(source)) != sha256 ||
                catalog == null || !catalog.TablesCurrent())
                throw new InvalidDataException("Nguồn, cấu hình hoặc luật đã đổi. Hãy giải lại.");
        }
    }

    // Liên kết một lần với đúng API Editor v1.3 của Assembly-CSharp.
    internal sealed class DemoController
    {
        internal readonly Action<LevelDefinition> Begin;
        internal readonly Action<LevelDefinition, LevelRules> BeginWithRules;
        internal readonly Func<int, bool> Move;
        internal readonly Action<int> Highlight;
        internal readonly Action<bool, float> Playback;
        internal readonly Action End;
        internal readonly Func<bool> Ready, Settled;
        internal readonly Func<int> Step, Session;
        internal readonly Func<PuzzleState> State;

        internal DemoController(Type type, object target)
        {
            T Bind<T>(string name) where T : Delegate
            {
                var method = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public);
                if (method == null)
                    throw new MissingMethodException(type.FullName, name);
                // Kiểm tra đủ API trước khi xin vào Play Mode.
                var signature = typeof(T).GetMethod("Invoke");
                if (method.ReturnType != signature.ReturnType ||
                    !method.GetParameters().Select(p => p.ParameterType)
                        .SequenceEqual(signature.GetParameters().Select(p => p.ParameterType)))
                    throw new InvalidOperationException($"Sai chữ ký GameController.{name}");
                return target == null ? null : (T)method.CreateDelegate(typeof(T), target);
            }

            Begin = Bind<Action<LevelDefinition>>("BeginDemo");
            BeginWithRules = Bind<Action<LevelDefinition, LevelRules>>("BeginDemoWithRules");
            Move = Bind<Func<int, bool>>("TryDemoMove");
            Highlight = Bind<Action<int>>("HighlightDemo");
            Playback = Bind<Action<bool, float>>("SetDemoPlayback");
            End = Bind<Action>("EndDemo");
            Ready = Bind<Func<bool>>("get_DemoReady");
            Settled = Bind<Func<bool>>("get_DemoSettled");
            Step = Bind<Func<int>>("get_DemoStep");
            Session = Bind<Func<int>>("get_DemoSession");
            State = Bind<Func<PuzzleState>>("get_DemoState");
        }
    }

    internal enum ReplayMode { Paused, Playing, SingleStep, Win, Stopped }

    internal sealed class ReplaySession
    {
        private readonly ReplayRequest request;
        private readonly DemoController game;
        private LevelDefinition level;
        private PuzzleState expected;
        private int generation;
        private bool started, closed;
        private int stopAt;
        internal ReplayMode Mode { get; private set; } = ReplayMode.Stopped;
        internal int Step { get; private set; }
        internal bool InFlight { get; private set; }
        internal float Speed { get; private set; } = 1f;
        internal string Error { get; private set; }
        internal int NextId => Step < request.ids.Length ? request.ids[Step] : -1;
        private bool Paused => Mode == ReplayMode.Paused || Mode == ReplayMode.Win;

        internal ReplaySession(ReplayRequest request, DemoController game)
        {
            this.request = request;
            this.game = game;
        }

        internal void Restart()
        {
            if (closed)
                return;
            Guard(() =>
            {
                bool restart = started;
                int old = generation;
                if (restart)
                {
                    CheckSession();
                    Release();
                }
                Step = 0;
                InFlight = false;
                Error = null;
                var row = request.Validate();
                level = row.Level;
                expected = PuzzleRules.CreateInitialState(level);
                try
                {
                    if (row.Rules == null)
                        game.Begin(level);
                    else
                        game.BeginWithRules(level, row.Rules);
                }
                catch
                {
                    // BeginDemo có thể đã dựng một phần sân trước khi báo lỗi.
                    game.End();
                    throw;
                }
                generation = game.Session();
                started = true;
                if (restart && generation == old)
                    throw new InvalidOperationException("Phiên cũ vẫn còn sau Restart.");
                CheckState();
                SetMode(ReplayMode.Paused);
                game.Highlight(NextId);
            });
        }

        private void SetMode(ReplayMode mode)
        {
            Mode = mode;
            game.Playback(Paused, Speed);
        }

        internal void Play() => Control(() => SetMode(ReplayMode.Playing));
        internal void Pause() => Control(() => SetMode(ReplayMode.Paused));
        internal void Next()
        {
            // Hoạt ảnh có thể vừa hoàn tất giữa hai lần Editor cập nhật cửa sổ.
            if (InFlight)
                Tick();
            Control(() =>
            {
                stopAt = InFlight ? Step : Step + 1;
                SetMode(ReplayMode.SingleStep);
            });
        }

        internal void SetSpeed(float value) => Control(() =>
        {
            if (value != 0.5f && value != 1f && value != 2f)
                throw new ArgumentOutOfRangeException(nameof(value));
            Speed = value;
            game.Playback(Paused, Speed);
        });

        private void Control(Action change)
        {
            if (!started || Mode == ReplayMode.Win)
                return;
            Guard(() =>
            {
                request.CheckSource();
                CheckState();
                change();
            });
        }

        internal void Tick(bool pollSource = false)
        {
            if (!started)
                return;
            Guard(() =>
            {
                if (pollSource)
                    request.CheckSource();
                CheckState();
                if (Mode == ReplayMode.Win)
                    return;
                if (InFlight)
                {
                    if (!game.Settled())
                        return;
                    request.CheckSource();
                    InFlight = false;
                    game.Highlight(NextId);
                    if (Step == request.ids.Length)
                    {
                        if (expected.Status != GameStatus.Win)
                            throw new InvalidOperationException("Hết chuỗi nhưng chưa thắng.");
                        SetMode(ReplayMode.Win);
                    }
                    else if (Mode == ReplayMode.SingleStep && Step == stopAt)
                        SetMode(ReplayMode.Paused);
                    return;
                }
                if (Paused || !game.Settled() || !game.Ready())
                    return;

                request.CheckSource();
                int id = NextId;
                var move = MoveResolver.TryApplyMove(level, expected, id);
                if (!move.Valid)
                    throw new InvalidOperationException(move.Failure.ToString());
                game.Highlight(-1);
                if (!game.Move(id))
                    throw new InvalidOperationException("GameController từ chối lệnh.");
                Step++;
                InFlight = true;
                expected = move.ResultingState;
                CheckState();
            });
        }

        private void CheckSession()
        {
            if (game.Session() != generation)
                throw new InvalidOperationException("Phiên demo đã thay đổi.");
        }

        private void CheckState()
        {
            CheckSession();
            var actual = game.State();
            if (game.Step() != Step || actual == null || actual.Status != expected.Status ||
                actual.LoseReason != expected.LoseReason ||
                !actual.RemainingCarIds.SequenceEqual(expected.RemainingCarIds) ||
                !actual.HolderCarIds.SequenceEqual(expected.HolderCarIds))
                throw new InvalidOperationException("Bước hoặc trạng thái lệch replay logic.");
        }

        private void Guard(Action action)
        {
            try { action(); }
            catch (Exception error)
            {
                int index = Math.Max(0, Math.Min(InFlight ? Step - 1 : Step, (request.ids?.Length ?? 0) - 1));
                string id = request.ids?.Length > 0 ? request.ids[index].ToString() : "—";
                Error = !started && error.Message.StartsWith("Lượt ", StringComparison.Ordinal)
                    ? $"{request.levelId} · {error.Message}"
                    : $"{request.levelId} · Bước {index + 1} · ID {id} · {error.Message}";
                Stop();
            }
        }

        private void Release()
        {
            if (!started)
                return;
            started = false;
            if (game.Session() != generation)
                return;
            try { game.Highlight(-1); }
            finally { game.End(); }
        }

        internal void Stop()
        {
            closed = true;
            Mode = ReplayMode.Stopped;
            try { Release(); }
            catch (Exception error) { Error += $" · EndDemo · {error.Message}"; }
        }
    }
}
