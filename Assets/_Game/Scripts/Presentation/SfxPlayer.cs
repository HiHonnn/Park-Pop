using System;
using UnityEngine;

namespace CarMatch.Presentation
{
    internal enum SfxId
    {
        UiClick, CarSelect, CarBlocked, CarPark, MatchThree, TrafficWarning, TrafficPass, LevelWin, LevelLose
    }

    // Một bộ phát cho vòng đời của Board. GameController sở hữu phiên và thời điểm
    // phát. Không hẹn giờ, không giữ hàng đợi khi tắt âm hoặc mất focus.
    [Serializable]
    internal sealed class SfxPlayer
    {
        private const string Key = "CarMatch.Audio.SfxEnabled.v1";

        [SerializeField] private AudioClip uiClick = null;
        [SerializeField] private AudioClip carSelect = null;
        [SerializeField] private AudioClip carBlocked = null;
        [SerializeField] private AudioClip carPark = null;
        [SerializeField] private AudioClip matchThree = null;
        [SerializeField] private AudioClip trafficWarning = null;
        [SerializeField] private AudioClip trafficPass = null;
        [SerializeField] private AudioClip levelWin = null;
        [SerializeField] private AudioClip levelLose = null;

        private AudioSource ui, gameplay;
        private bool suspended, modal;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private int warned;
#endif
        internal bool Enabled { get; private set; } = true;

        internal void Initialize(GameObject owner)
        {
            if (!ui) ui = CreateSource(owner);
            if (!gameplay) gameplay = CreateSource(owner);
            ReadPreference();
        }

        private static AudioSource CreateSource(GameObject owner)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            return source;
        }

        private static bool Read() => PlayerPrefs.GetInt(Key, 1) != 0;

        private static void Write(bool enabled)
        {
            PlayerPrefs.SetInt(Key, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private Func<bool> read = Read;
        private Action<bool> write = Write;

        private void ReadPreference()
        {
            try { Enabled = read(); }
            catch (Exception)
            {
                Enabled = true;
                Debug.LogWarning("Không đọc được tùy chọn âm thanh.");
            }
        }

        internal void Toggle()
        {
            Enabled = !Enabled;
            if (!Enabled) StopAll();
            else Play(SfxId.UiClick);
            try { write(Enabled); }
            catch (Exception) { Debug.LogWarning("Không lưu được tùy chọn âm thanh."); }
        }

        internal void SetSuspended(bool inactive, bool modalOpen)
        {
            if (inactive && !suspended) StopAll();
            else if (modalOpen && !modal) StopGameplay();
            suspended = inactive;
            modal = modalOpen;
        }

        internal void StopGameplay()
        {
            if (gameplay) gameplay.Stop();
        }

        internal void StopAll()
        {
            StopGameplay();
            if (ui) ui.Stop();
        }

        internal void Play(SfxId id)
        {
            if (!Enabled || suspended || (modal && id != SfxId.UiClick)) return;
            (AudioClip clip, float gain, string name) = id switch
            {
                SfxId.UiClick => (uiClick, .45f, "ui_click"),
                SfxId.CarSelect => (carSelect, .30f, "car_select"),
                SfxId.CarBlocked => (carBlocked, .40f, "car_blocked"),
                SfxId.CarPark => (carPark, .22f, "car_park"),
                SfxId.MatchThree => (matchThree, .60f, "match_three"),
                SfxId.TrafficWarning => (trafficWarning, .50f, "traffic_warning"),
                SfxId.TrafficPass => (trafficPass, .45f, "traffic_pass"),
                SfxId.LevelWin => (levelWin, .60f, "level_win"),
                SfxId.LevelLose => (levelLose, .60f, "level_lose"),
                _ => throw new ArgumentOutOfRangeException(nameof(id))
            };
            if (!clip)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                int bit = 1 << (int)id;
                if ((warned & bit) == 0)
                {
                    warned |= bit;
                    Debug.LogWarning("Thiếu AudioClip: " + name);
                }
#endif
                return;
            }
#if UNITY_EDITOR
            record?.Invoke(name);
            if (simulate) return;
#endif
            var source = id == SfxId.UiClick ? ui : gameplay;
            source.PlayOneShot(clip, gain);
        }

#if UNITY_EDITOR
        private Action<string> record;
        private bool simulate;

        internal void ConfigureTest(Action<string> recorder, Func<bool> load, Action<bool> save, bool dryRun)
        {
            StopAll();
            record = recorder;
            simulate = dryRun;
            read = load;
            write = save;
            ReadPreference();
        }
#endif
    }
}
