using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CarMatch.Editor.Solver
{
    [InitializeOnLoad]
    internal static class ReplayHost
    {
        private const string ScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string Prefix = "CarMatch.Editor.Replay.";
        private const string DataKey = Prefix + "Request";
        private const string SceneKey = Prefix + "StartScene";
        private const string PhaseKey = Prefix + "Phase";
        private enum Phase { Idle, Requested, Entering, Active, Stopping, Exiting }

        private static Phase Current
        {
            get => (Phase)SessionState.GetInt(PhaseKey, 0);
            set => SessionState.SetInt(PhaseKey, (int)value);
        }

        private static VisualReplayWindow window;
        private static ReplaySession session;
        private static double nextCheck;

        static ReplayHost()
        {
            SolverDashboard.ReplayRequested += Launch;
            EditorApplication.playModeStateChanged += OnPlayMode;
            AssemblyReloadEvents.beforeAssemblyReload += BeforeReload;
            EditorApplication.quitting += Cleanup;
            if (Current != Phase.Idle)
                EditorApplication.update += Update;
        }

        private static Type ControllerType() =>
            Type.GetType("CarMatch.Application.GameController, Assembly-CSharp", true);

        private static void Launch(DashboardSolution solution)
        {
            if (Current != Phase.Idle || EditorApplication.isPlayingOrWillChangePlaymode ||
                EditorApplication.isPlaying || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("Hãy đợi Editor ổn định và thoát Play Mode hiện tại trước khi mở demo.");

            var request = ReplayRequest.From(solution);
            request.Validate();
            _ = new DemoController(ControllerType(), null);
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null)
                throw new InvalidOperationException($"Thiếu {ScenePath}");

            // Unity giữ nguyên các scene đang sửa. Chỉ thay điểm vào Play Mode tạm thời.
            var previous = EditorSceneManager.playModeStartScene;
            SessionState.SetString(SceneKey, previous == null ? "" : AssetDatabase.GetAssetPath(previous));
            SessionState.SetString(DataKey, JsonUtility.ToJson(request));
            Current = Phase.Requested;
            EditorApplication.update += Update;
            try
            {
                EditorSceneManager.playModeStartScene = scene;
                EditorApplication.EnterPlaymode();
            }
            catch
            {
                Cleanup();
                throw;
            }
        }

        private static void RestoreStartScene()
        {
            string previous = SessionState.GetString(SceneKey, "<none>");
            if (previous == "<none>")
                return;
            var current = EditorSceneManager.playModeStartScene;
            if (current != null && AssetDatabase.GetAssetPath(current) == ScenePath)
                EditorSceneManager.playModeStartScene = string.IsNullOrEmpty(previous)
                    ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
            SessionState.EraseString(SceneKey);
        }

        private static void OnPlayMode(PlayModeStateChange change)
        {
            if (Current == Phase.Idle)
                return;
            switch (change)
            {
                case PlayModeStateChange.ExitingEditMode:
                    if (Current == Phase.Requested)
                        Current = Phase.Entering;
                    else
                        Cleanup();
                    break;
                case PlayModeStateChange.EnteredPlayMode:
                    if (Current != Phase.Entering)
                    {
                        Cleanup();
                        return;
                    }
                    Current = Phase.Active;
                    try
                    {
                        RestoreStartScene();
                        StartSession();
                    }
                    catch (Exception error)
                    {
                        Debug.LogError($"[Replay] {error.Message}");
                        Stop();
                    }
                    break;
                case PlayModeStateChange.ExitingPlayMode:
                    Current = Phase.Exiting;
                    Release();
                    break;
                case PlayModeStateChange.EnteredEditMode:
                    Cleanup();
                    break;
            }
        }

        private static void StartSession()
        {
            var data = JsonUtility.FromJson<ReplayRequest>(SessionState.GetString(DataKey, ""));
            SessionState.EraseString(DataKey);
            var scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.isLoaded)
                throw new InvalidOperationException($"Không mở được scene trình diễn {ScenePath}.");
            Type type = ControllerType();
            var controllers = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren(type, false))
                .OfType<Behaviour>().Where(component => component.isActiveAndEnabled).ToArray();
            if (controllers.Length != 1)
                throw new InvalidOperationException($"Cần đúng một GameController, tìm thấy {controllers.Length}.");

            session = new ReplaySession(data, new DemoController(type, controllers[0]));
            session.Restart();
            if (session.Error != null)
                throw new InvalidOperationException(session.Error);
            window = ScriptableObject.CreateInstance<VisualReplayWindow>();
            window.ShowSession(data, session);
        }

        private static void Update()
        {
            if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Cleanup();
                return;
            }
            if (Current == Phase.Stopping && EditorApplication.isPlaying)
            {
                Stop();
                return;
            }
            if (Current != Phase.Active || !EditorApplication.isPlaying)
                return;
            if (window == null || session == null)
            {
                Stop();
                return;
            }
            int step = session.Step;
            bool moving = session.InFlight;
            var mode = session.Mode;
            double time = EditorApplication.timeSinceStartup;
            bool poll = time >= nextCheck;
            if (poll)
                nextCheck = time + 0.4;
            if (!EditorApplication.isPaused)
                session.Tick(poll);
            if (session.Error != null)
            {
                Debug.LogError("[Replay] " + session.Error);
                Stop();
                return;
            }
            if (poll || step != session.Step || moving != session.InFlight || mode != session.Mode)
                window.Repaint();
        }

        internal static void WindowClosed(VisualReplayWindow closed)
        {
            if (ReferenceEquals(window, closed))
            {
                window = null;
                Stop();
            }
        }

        private static void BeforeReload()
        {
            // Lần reload để vào Play Mode phải giữ yêu cầu. Reload mã giữa demo thì kết thúc.
            if (Current != Phase.Active)
                return;
            Current = Phase.Stopping;
            Release();
        }

        internal static void Stop()
        {
            if (Current != Phase.Active && Current != Phase.Stopping)
                return;
            Current = Phase.Exiting;
            Release();
            if (EditorApplication.isPlaying)
                EditorApplication.ExitPlaymode();
            else
                Cleanup();
        }

        private static void Release()
        {
            var old = window;
            window = null;
            session?.Stop();
            session = null;
            if (old != null)
                old.Close();
        }

        private static void Cleanup()
        {
            EditorApplication.update -= Update;
            if (Current == Phase.Idle)
                return;
            RestoreStartScene();
            Current = Phase.Idle;
            SessionState.EraseString(DataKey);
            Release();
        }
    }
}
