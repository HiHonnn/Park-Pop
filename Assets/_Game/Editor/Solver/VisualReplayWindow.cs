using System;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Editor.Solver
{
    internal sealed class VisualReplayWindow : EditorWindow
    {
        [NonSerialized] private ReplayRequest request;
        [NonSerialized] private ReplaySession playback;
        private Vector2 scroll;
        private static readonly string[] Speeds = { "0.5×", "1×", "2×" };
        private static readonly float[] Rates = { 0.5f, 1f, 2f };

        internal void ShowSession(ReplayRequest data, ReplaySession session)
        {
            request = data;
            playback = session;
            titleContent = new GUIContent("Park & Pop · Replay");
            minSize = new Vector2(425, 209);
            ShowUtility();
        }

        private void OnDestroy() => ReplayHost.WindowClosed(this);

        private void OnGUI()
        {
            if (playback == null)
            {
                EditorGUILayout.HelpBox("Phiên đã kết thúc.", MessageType.Info);
                return;
            }

            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label(request.levelId, EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                GUILayout.Label($"Bước {playback.Step}/{request.ids.Length}", EditorStyles.boldLabel);
            }
            string label = playback.Mode switch
            {
                ReplayMode.Win => "Win · Đã xác minh",
                ReplayMode.Paused => "Tạm dừng",
                ReplayMode.Playing => "Đang phát",
                ReplayMode.SingleStep => "Hoàn tất một bước",
                _ => "Đã dừng"
            };
            string car = playback.InFlight ? $"Đang chạy · ID {request.ids[playback.Step - 1]}" :
                playback.NextId >= 0 ? $"Tiếp theo · ID {playback.NextId}" : "Hết chuỗi";
            EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(GUILayout.Height(22)),
                (float)playback.Step / request.ids.Length, $"{label}     {car}");
            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(playback.Mode == ReplayMode.Win || playback.Mode == ReplayMode.Stopped))
                {
                    if (GUILayout.Button("Play")) playback.Play();
                    if (GUILayout.Button("Pause")) playback.Pause();
                    if (GUILayout.Button("Next Step")) playback.Next();
                }
                if (GUILayout.Button("Restart Replay")) playback.Restart();
                if (GUILayout.Button("Stop"))
                {
                    ReplayHost.Stop();
                    GUIUtility.ExitGUI();
                }
            }
            int current = Array.IndexOf(Rates, playback.Speed);
            int chosen = GUILayout.Toolbar(current, Speeds);
            if (current != chosen)
                playback.SetSpeed(Rates[chosen]);

            using var view = new EditorGUILayout.ScrollViewScope(scroll, EditorStyles.helpBox);
            scroll = view.scrollPosition;
            EditorGUILayout.LabelField("Thứ tự ID xe", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(string.Join(", ", request.ids), EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("Phiên trình diễn · Không ghi tiến độ", EditorStyles.miniLabel);
        }
    }
}
