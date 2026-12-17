using System;
using System.IO;
using System.Linq;
using CarMatch.Solver;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Editor.Solver
{
    internal sealed class SolverDashboard : EditorWindow
    {
        // U2-R đăng ký tại Editor, chỉ nhận chuỗi bất biến đã qua kiểm tra nguồn và replay.
        internal static event Action<DashboardSolution> ReplayRequested;

        private static readonly string[] Headers =
        {
            "Thứ tự", "ID màn", "Xe", "Trạng thái", "Lệnh", "Lệnh tối thiểu", "Đỉnh bãi", "Replay", "Đã xét", "ms"
        };
        private static readonly int[] Widths = { 54, 129, 38, 117, 48, 128, 68, 61, 66, 53 };
        private static readonly Color Green = new Color(0.16f, 0.73f, 0.49f);
        private static readonly Color Amber = new Color(0.96f, 0.68f, 0.14f);
        private static readonly Color Red = new Color(0.95f, 0.32f, 0.29f);

        [SerializeField] private string directory;
        [SerializeField] private int maxStates = 100000;
        [SerializeField] private int timeLimitMs = 5000;
        private DashboardCatalog catalog;
        private DashboardRow selected;
        private Vector2 scroll, detailsScroll;
        private string notice;
        private MessageType severity;
        private double nextCheck;

        private static string DefaultDirectory => Path.Combine(Application.dataPath, "_Game/Resources/Levels");
        private bool Busy => catalog != null && catalog.Running;

        [MenuItem("Tools/Park & Pop/Solver/Dashboard")]
        private static void Open()
        {
            var window = GetWindow<SolverDashboard>("Solver Dashboard");
            window.minSize = new Vector2(810, 480);
            window.Show();
        }

        private void OnEnable() => Run(() => Load(string.IsNullOrEmpty(directory) ? DefaultDirectory : directory));

        private void Load(string folder)
        {
            directory = folder;
            catalog = null;
            selected = null;
            scroll = detailsScroll = Vector2.zero;
            catalog = new DashboardCatalog(folder);
            selected = catalog.Rows[0];
        }

        private void Run(Action action)
        {
            notice = null;
            severity = MessageType.Info;
            try { action(); }
            catch (Exception error) when (!(error is ExitGUIException))
            {
                severity = MessageType.Error;
                notice = error.Message;
            }
            Repaint();
        }

        private void OnInspectorUpdate()
        {
            if (EditorApplication.timeSinceStartup < nextCheck)
                return;
            nextCheck = EditorApplication.timeSinceStartup + 1;
            CheckFiles();
        }

        private void OnFocus() => CheckFiles();
        private void OnProjectChange() => CheckFiles();

        private void CheckFiles()
        {
            if (catalog == null || catalog.Stale || catalog.CheckCurrent())
                return;
            selected = null;
            Repaint();
        }

        private void Update()
        {
            if (!Busy)
                return;
            catalog.Advance();
            Repaint();
        }

        private void StartBatch(bool onlySelected)
        {
            var options = new SearchOptions(maxStates, timeLimitMs);
            if (!onlySelected)
                Load(directory);
            catalog.Start(options, onlySelected ? selected : null);
        }

        private void Replay()
        {
            var solution = catalog.PrepareReplay(selected);
            if (ReplayRequested == null)
                notice = $"Replay logic · {solution.Level.Id} · Win sau {solution.Ids.Count} lệnh. Chưa kết nối trình diễn hình ảnh.";
            else
                ReplayRequested(solution);
        }

        private void Export()
        {
            string path = EditorUtility.SaveFilePanel("Xuất CSV mới ngoài Assets", "", "ParkAndPop-Solver", "csv");
            if (string.IsNullOrEmpty(path))
                return;
            catalog.Export(path);
            notice = $"Đã xuất {path}";
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Solver Dashboard", EditorStyles.boldLabel, GUILayout.Width(156));
                GUILayout.FlexibleSpace();
                GUILayout.Label("Tối đa", GUILayout.Width(45));
                using (new EditorGUI.DisabledScope(Busy))
                {
                    maxStates = Math.Max(1, EditorGUILayout.IntField(maxStates, GUILayout.Width(75)));
                    GUILayout.Label("trạng thái", GUILayout.Width(69));
                    timeLimitMs = Math.Max(1, EditorGUILayout.IntField(timeLimitMs, GUILayout.Width(65)));
                    GUILayout.Label("ms / màn", GUILayout.Width(69));
                    if (GUILayout.Button("Đổi thư mục JSON", GUILayout.Width(140)))
                    {
                        string path = EditorUtility.OpenFolderPanel("Chọn bộ màn JSON", directory, "");
                        if (!string.IsNullOrEmpty(path))
                            Run(() => Load(path));
                    }
                    if (GUILayout.Button("Màn dự án", GUILayout.Width(95)))
                        Run(() => Load(DefaultDirectory));
                }
            }
            EditorGUILayout.LabelField(directory, EditorStyles.miniLabel);
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                using (new EditorGUI.DisabledScope(Busy))
                {
                    if (GUILayout.Button("Validate All", EditorStyles.toolbarButton))
                        Run(() => Load(directory));
                    if (GUILayout.Button("Solve All", EditorStyles.toolbarButton))
                        Run(() => StartBatch(false));
                    using (new EditorGUI.DisabledScope(catalog == null || catalog.Stale))
                    {
                        using (new EditorGUI.DisabledScope(selected == null || selected.Status == DashboardStatus.InvalidData))
                            if (GUILayout.Button("Solve Selected", EditorStyles.toolbarButton))
                                Run(() => StartBatch(true));
                        using (new EditorGUI.DisabledScope(selected?.Solution == null))
                        {
                            using (new EditorGUI.DisabledScope(catalog?.RulesError != null))
                                if (GUILayout.Button("Replay Solution", EditorStyles.toolbarButton))
                                    Run(Replay);
                            if (GUILayout.Button("Copy Solution", EditorStyles.toolbarButton))
                                Run(() =>
                                {
                                    EditorGUIUtility.systemCopyBuffer = catalog.CopySolution(selected);
                                    notice = $"Đã sao chép chuỗi ID của {selected.Level.Id}.";
                                });
                        }
                        if (GUILayout.Button("Export CSV", EditorStyles.toolbarButton))
                            Run(Export);
                    }
                }
                GUILayout.FlexibleSpace();
                using (new EditorGUI.DisabledScope(!Busy))
                    if (GUILayout.Button("Hủy", EditorStyles.toolbarButton))
                        Run(() => catalog.Cancel());
            }
            if (catalog != null && catalog.Stale)
            {
                EditorGUILayout.HelpBox("Dữ liệu hoặc luật đã đổi. Kết quả cũ đã bị loại. Chọn Solve All để giải lại.", MessageType.Warning);
                return;
            }
            if (!string.IsNullOrEmpty(notice))
                EditorGUILayout.HelpBox(notice, severity);
            if (catalog == null)
                return;
            if (catalog.RulesError != null)
                EditorGUILayout.HelpBox("Chỉ kiểm tra logic. " + catalog.RulesError, MessageType.Error);

            var rows = catalog.Rows;
            int Count(DashboardStatus status) => rows.Count(r => r.Status == status);
            int handled = rows.Count(r => r.Status != DashboardStatus.Pending && r.Status != DashboardStatus.Cancelled);
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField($"Đã xử lý {handled}/{rows.Count}     Có lời giải {Count(DashboardStatus.Solvable)}" +
                $"     Vô nghiệm {Count(DashboardStatus.Unsolvable)}     Hết ngân sách {Count(DashboardStatus.LimitReached)}" +
                $"     Lỗi {rows.Count(r => r.IsError)}     Đã hủy {Count(DashboardStatus.Cancelled)}", EditorStyles.boldLabel);
            if (Busy)
                EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(), (float)catalog.Completed / catalog.Total,
                    $"Đang giải {catalog.Completed + 1}/{catalog.Total} · Có thể hủy giữa các màn");
            using (var view = new EditorGUILayout.ScrollViewScope(scroll, GUILayout.ExpandHeight(true)))
            {
                scroll = view.scrollPosition;
                DrawRow(null, Headers, 0);
                int index = 0;
                foreach (var row in rows)
                {
                    var solution = row.Solution;
                    DrawRow(row, new[]
                    {
                        row.Level?.Order.ToString(), row.Level?.Id ?? Path.GetFileName(row.Source),
                        row.Level?.Cars.Count.ToString(), row.Label, solution?.Ids.Count.ToString(),
                        solution == null ? "Chưa xác minh" : $"{solution.MinimumMoves} · Đã xác minh",
                        solution == null ? null : $"{solution.Peak}/7", solution != null ? "Win" :
                            row.Status == DashboardStatus.ReplayError ? "Lỗi" : null,
                        row.Result?.VisitedStates.ToString(), row.Result?.ElapsedMs.ToString()
                    }, index++);
                }
            }
            if (selected != null)
                DrawDetails(selected);
        }

        private void DrawRow(DashboardRow row, string[] cells, int index)
        {
            var rect = GUILayoutUtility.GetRect(Widths.Sum() + 12, 25, GUILayout.ExpandWidth(true));
            bool header = row == null;
            bool active = !header && selected == row;
            if (active || header || index % 2 == 1)
                EditorGUI.DrawRect(rect, active ? new Color(0.2f, 0.55f, 0.92f, 0.32f) : new Color(0, 0, 0, header ? 0.14f : 0.055f));
            if (!header && GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                selected = row;
                detailsScroll = Vector2.zero;
            }
            rect.x += 6;
            for (int i = 0; i < cells.Length; i++)
            {
                rect.width = Widths[i];
                var cell = rect;
                if (!header && i == 3)
                {
                    Color color = row.IsError || row.Status == DashboardStatus.Unsolvable ? Red :
                        row.Solution != null ? Green : row.Status == DashboardStatus.Valid ? Color.gray : Amber;
                    EditorGUI.DrawRect(new Rect(cell.x, cell.y + 8, 7, 9), color);
                    cell.xMin += 11;
                }
                EditorGUI.LabelField(cell, new GUIContent(cells[i] ?? "—", cells[i]), header ? EditorStyles.boldLabel : EditorStyles.label);
                rect.x += Widths[i];
            }
        }

        private void DrawDetails(DashboardRow row)
        {
            EditorGUILayout.Space(4);
            using var view = new EditorGUILayout.ScrollViewScope(detailsScroll, EditorStyles.helpBox, GUILayout.Height(155));
            detailsScroll = view.scrollPosition;
            EditorGUILayout.LabelField($"{row.Level?.Id}   {row.Level?.DisplayName}   ·   {row.Label}   ·   {row.Status}", EditorStyles.boldLabel);
            if (!string.IsNullOrEmpty(row.Detail))
                EditorGUILayout.HelpBox(row.Detail, row.IsError ? MessageType.Error : MessageType.Info);
            if (row.Rules?.UsesDefault == true)
                EditorGUILayout.HelpBox("Thiếu ngưỡng riêng. Màn này dùng ngưỡng mặc định trong Stars.json.", MessageType.Warning);
            if (row.Solution != null)
            {
                EditorGUILayout.LabelField("Chuỗi ID   " + row.Sequence, EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField("Mỗi lệnh đưa một xe khỏi sân. Thắng sau N lệnh chứng minh số lệnh tối thiểu, không xác định thời gian tối ưu. Đỉnh bãi đo sau ghép.", EditorStyles.wordWrappedMiniLabel);
            }
            if (row.Result != null)
                EditorGUILayout.LabelField($"Đã xét {row.Result.VisitedStates}/{row.Budget.MaxStates} trạng thái    Cache {row.Result.CacheHits}    {row.Result.ElapsedMs}/{row.Budget.TimeLimitMs} ms");
            EditorGUILayout.LabelField($"{DashboardSolution.CurrentRules}   ·   SHA-256   {row.Sha256}", EditorStyles.miniLabel);
            EditorGUILayout.LabelField(row.Source, EditorStyles.miniLabel);
        }
    }
}
