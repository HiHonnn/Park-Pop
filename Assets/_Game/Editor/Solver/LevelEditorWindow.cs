using System;
using System.IO;
using System.Linq;
using CarMatch.Domain;
using CarMatch.Solver;
using UnityEditor;
using UnityEngine;
using Brush = CarMatch.Editor.Solver.LevelDraft.Brush;

namespace CarMatch.Editor.Solver
{
    internal sealed class LevelEditorWindow : EditorWindow
    {
        private const int Pitch = 42;
        private static readonly string[] Brushes = { "Xóa", "Tường", "Cửa ra", "Xe" };
        private static readonly Color[] Colors =
        {
            new Color32(232, 91, 89, 255), new Color32(95, 169, 255, 255),
            new Color32(73, 202, 146, 255), new Color32(255, 201, 65, 255),
            new Color32(188, 139, 255, 255)
        };
        private static readonly SearchOptions Budget = new SearchOptions(100000, 5000);

        [SerializeField] private LevelDraft draft = new LevelDraft();
        private Vector2 scroll, reportScroll;
        private Brush brush = Brush.Car;
        private CarColor color;
        private string message;
        private MessageType severity;

        [MenuItem("Tools/Park & Pop/Solver/Level Editor")]
        private static void Open()
        {
            var window = GetWindow<LevelEditorWindow>("Park & Pop · Level Editor");
            window.minSize = new Vector2(460, 400);
        }

        public override void SaveChanges() => Run(SaveDraft);

        private void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                if (GUILayout.Button("Tạo mới", EditorStyles.toolbarButton))
                    Replace(new LevelDraft());
                if (GUILayout.Button("Mở JSON", EditorStyles.toolbarButton))
                    Run(OpenDraft);
                if (GUILayout.Button("Lưu bản mới", EditorStyles.toolbarButton))
                    SaveChanges();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Kiểm tra", EditorStyles.toolbarButton))
                    Run(ValidateDraft);
                if (GUILayout.Button("Giải và replay", EditorStyles.toolbarButton))
                    Run(SolveDraft);
            }

            EditorGUI.BeginChangeCheck();
            draft.Id = EditorGUILayout.TextField("ID màn", draft.Id);
            draft.DisplayName = EditorGUILayout.TextField("Tên màn", draft.DisplayName);
            draft.Order = EditorGUILayout.IntField("Thứ tự", draft.Order);
            if (EditorGUI.EndChangeCheck())
                MarkModified();

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Rộng", GUILayout.Width(44));
                int width = EditorGUILayout.DelayedIntField(draft.Width, GUILayout.Width(50));
                GUILayout.Label("Cao", GUILayout.Width(32));
                int height = EditorGUILayout.DelayedIntField(draft.Height, GUILayout.Width(50));
                if (width != draft.Width || height != draft.Height)
                    Run(() => { draft.Resize(width, height); MarkModified(); });
                GUILayout.FlexibleSpace();
                GUILayout.Label($"{draft.Tiles.Count(t => t.Kind == Brush.Car)} xe · Bãi 7 ô");
                if (hasUnsavedChanges)
                    GUILayout.Label("Chưa lưu", EditorStyles.boldLabel);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                brush = (Brush)GUILayout.Toolbar((int)brush, Brushes);
                using (new EditorGUI.DisabledScope(brush != Brush.Car))
                    color = (CarColor)EditorGUILayout.EnumPopup(color, GUILayout.Width(100));
            }

            var preview = new LevelPreview(draft);
            EditorGUILayout.LabelField($"Puzzle {draft.Width} × {draft.Height}   ·   Sân {preview.Layout.Width} × {preview.Layout.Height}" +
                "   ·   Làn, bãi và tường bù tự sinh", EditorStyles.boldLabel);
            string advice = preview.SizeAdvice;
            if (advice != null)
                EditorGUILayout.HelpBox(advice, MessageType.Info);
            EditorGUILayout.LabelField("Gốc puzzle ở dưới trái, ngay trên làn. Nhấp trái để vẽ, nhấp phải để xóa.", EditorStyles.miniLabel);
            DrawGrid(preview);
            EditorGUILayout.LabelField("Mở và lưu tệp .json ngoài Assets và Resources. Luôn chọn tên tệp mới.", EditorStyles.miniLabel);
            if (!string.IsNullOrEmpty(message))
            {
                reportScroll = EditorGUILayout.BeginScrollView(reportScroll, GUILayout.MaxHeight(110));
                EditorGUILayout.HelpBox(message, severity);
                EditorGUILayout.EndScrollView();
            }
        }

        private void DrawGrid(LevelPreview preview)
        {
            var layout = preview.Layout;
            scroll = EditorGUILayout.BeginScrollView(scroll);
            Rect grid = GUILayoutUtility.GetRect(Pitch * layout.Width, Pitch * layout.Height,
                GUILayout.ExpandWidth(false), GUILayout.ExpandHeight(false));
            Event input = Event.current;
            if (input.type == EventType.MouseDown && input.button <= 1 && grid.Contains(input.mousePosition))
            {
                int x = (int)((input.mousePosition.x - grid.x) / Pitch);
                int y = layout.Height - 1 - (int)((input.mousePosition.y - grid.y) / Pitch);
                GUI.FocusControl(null);
                if (preview.TryPaint(new Cell(x, y), input.button == 1 ? Brush.Empty : brush, color))
                    MarkModified();
                input.Use();
                Repaint();
            }

            if (input.type == EventType.Repaint)
            {
                var style = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };
                style.normal.textColor = Color.black;
                var tiles = new LevelDraft.Tile[draft.Width, draft.Height];
                foreach (var tile in draft.Tiles)
                    tiles[tile.X, tile.Y] = tile;

                for (int y = 0; y < layout.Height; y++)
                for (int x = 0; x < layout.Width; x++)
                {
                    var rect = new Rect(grid.x + x * Pitch, grid.y + (layout.Height - y - 1) * Pitch, Pitch - 2, Pitch - 2);
                    var display = new Cell(x, y);
                    if (!preview.TryLogical(display, out Cell logical))
                    {
                        DrawGenerated(rect, preview, display, style);
                        continue;
                    }
                    var tile = tiles[logical.X, logical.Y];
                    Color fill = new Color32(195, 205, 214, 255);
                    string label = "";
                    if (tile?.Kind == Brush.Wall)
                    {
                        fill = new Color32(72, 80, 93, 255);
                    }
                    else if (tile?.Kind == Brush.Exit)
                    {
                        fill = new Color32(173, 245, 242, 255);
                        label = "RA";
                    }
                    else if (tile?.Kind == Brush.Car)
                    {
                        fill = Colors[(int)tile.Color];
                        label = tile.Id < 10000 ? tile.Id.ToString() : "ID…";
                    }
                    EditorGUI.DrawRect(rect, fill);
                    string hint = $"Puzzle ({logical.X}, {logical.Y})";
                    if (tile?.Kind == Brush.Car)
                        hint += $" · {tile.Color} · ID {tile.Id}";
                    GUI.Label(rect, new GUIContent(label, hint), style);
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private static void DrawGenerated(Rect rect, LevelPreview preview, Cell display, GUIStyle style)
        {
            int number = preview.SlotNumber(display);
            bool lane = preview.IsLane(display);
            Color32 fill = lane ? new Color32(132, 194, 208, 255) :
                number > 0 ? new Color32(255, 225, 154, 255) : new Color32(101, 112, 128, 255);
            string label = lane ? (display.X == preview.Layout.Width / 2 ? "LÀN" : "–") :
                number > 0 ? $"P{number}" : "×";
            string hint = lane ? "Làn lưu thông" : number > 0 ? $"Ô đỗ {number}" : "Tường bù";
            EditorGUI.DrawRect(rect, fill);
            GUI.Label(rect, new GUIContent(label, hint + " · Tự sinh, chỉ xem"), style);
        }

        private void MarkModified()
        {
            saveChangesMessage = "Bản nháp chưa lưu. Bạn có muốn lưu thành tệp JSON mới?";
            hasUnsavedChanges = true;
            message = null;
        }

        private void Replace(LevelDraft next)
        {
            if (hasUnsavedChanges && !EditorUtility.DisplayDialog("Thay bản nháp?",
                    "Các thay đổi chưa lưu sẽ mất.", "Thay bản nháp", "Hủy"))
                return;
            GUI.FocusControl(null);
            draft = next;
            hasUnsavedChanges = false;
            scroll = Vector2.zero;
            message = null;
            GUIUtility.ExitGUI();
        }

        private void OpenDraft()
        {
            string path = EditorUtility.OpenFilePanel("Mở bản nháp", "", "json");
            if (!string.IsNullOrEmpty(path))
                Replace(LevelDraftFile.Load(path));
        }

        private void SaveDraft()
        {
            string advice = new LevelPreview(draft).SizeAdvice;
            if (advice != null && !EditorUtility.DisplayDialog("Kích thước puzzle",
                    $"{advice}\nGiữ {draft.Width} × {draft.Height} để lưu theo tọa độ hiện tại?",
                    "Giữ kích thước", "Quay lại sửa"))
                return;
            string path = EditorUtility.SaveFilePanel("Lưu bản nháp mới", "", "draft", "json");
            if (string.IsNullOrEmpty(path))
                return;
            LevelDraftFile.SaveNew(path, draft);
            base.SaveChanges();
            message = $"Đã lưu {path}";
        }

        private void ValidateDraft()
        {
            var level = draft.Validate();
            var state = PuzzleRules.CreateInitialState(level);
            message = $"JSON v1 hợp lệ · {level.Cars.Count} xe · {state.Status} / {state.LoseReason}";
        }

        private void SolveDraft()
        {
            string parkingIssue = null;
            SolverResult result = draft.Solve(Budget, warning => parkingIssue = warning);
            severity = result.Status == SolverStatus.Solvable ? MessageType.Info : MessageType.Warning;
            message = $"{result.Status} · {result.VisitedStates}/{Budget.MaxStates} trạng thái · " +
                $"{result.ElapsedMs}/{Budget.TimeLimitMs} ms · Cache {result.CacheHits}";
            if (result.Status == SolverStatus.Solvable)
                message += $"\nReplay Win · Đỉnh bãi {result.PeakHolderUsage}/7 · ID {string.Join(", ", result.SolutionCarIds)}";
            else if (result.Status == SolverStatus.LimitReached)
                message += "\nHết ngân sách, chưa thể kết luận.";
            if (parkingIssue != null)
            {
                severity = MessageType.Warning;
                message += $"\n{parkingIssue}";
            }
        }

        private void Run(Action action)
        {
            reportScroll = Vector2.zero;
            severity = MessageType.Info;
            try
            {
                action();
            }
            catch (Exception error) when (error is IOException || error is InvalidDataException ||
                error is ArgumentException || error is UnauthorizedAccessException || error is NotSupportedException)
            {
                message = error.Message;
                severity = MessageType.Error;
            }
        }
    }
}
