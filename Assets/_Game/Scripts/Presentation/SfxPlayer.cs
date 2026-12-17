using System;
using UnityEngine;

namespace CarMatch.Presentation
{
    internal enum SfxId
    {
        UiClick, CarSelect, CarBlocked, CarPark, MatchThree, TrafficWarning, TrafficPass, LevelWin, LevelLose
    }

    internal enum MusicState { Lobby, Gameplay, Traffic, Result }

    [Serializable]
    internal sealed class SoundMix
    {
        [Header("Hiệu ứng")]
        [Range(0f, 1f), Tooltip("Mức toàn bộ hiệu ứng từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float masterSfx = 1.00f;
        [Range(0f, 1f), Tooltip("Mức bấm nút từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float uiClick = .65f;
        [Range(0f, 1f), Tooltip("Mức chọn xe từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float carSelect = .50f;
        [Range(0f, 1f), Tooltip("Mức xe bị chặn từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float carBlocked = .65f;
        [Range(0f, 1f), Tooltip("Mức xe vào bãi từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float carPark = .35f;
        [Range(0f, 1f), Tooltip("Mức ghép ba từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float matchThree = .90f;
        [Range(0f, 1f), Tooltip("Mức cảnh báo từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float trafficWarning = .80f;
        [Range(0f, 1f), Tooltip("Mức xe ngang từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float trafficPass = .70f;
        [Range(0f, 1f), Tooltip("Mức thắng từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float levelWin = .90f;
        [Range(0f, 1f), Tooltip("Mức thua từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float levelLose = .85f;

        [Header("Nhạc nền")]
        [Range(0f, 1f), Tooltip("Mức nhạc sảnh từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float lobby = .20f;
        [Range(0f, 1f), Tooltip("Mức nhạc khi chơi từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float gameplay = .12f;
        [Range(0f, 1f), Tooltip("Mức nhạc khi báo hoặc có xe ngang từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float traffic = .07f;
        [Range(0f, 1f), Tooltip("Mức nhạc khi có kết quả từ 0 (im) đến 1 (gốc). Tăng quá cao dễ lấn âm khác.")]
        public float result = .06f;

        [Range(0f, 3f), Tooltip("Số giây chuyển mức nhạc. Lớn hơn đổi chậm hơn, 0 đổi ngay.")]
        public float fadeDuration = .5f;
    }

    // Một bộ phát cho vòng đời của Board. GameController sở hữu phiên và thời điểm
    // phát. Không hẹn giờ, không giữ hàng đợi khi tắt âm hoặc mất focus.
    [Serializable]
    internal sealed class SfxPlayer
    {
        private const string Key = "CarMatch.Audio.SfxEnabled.v1";

        [SerializeField, Tooltip("Mức nhạc và hiệu ứng của cả phiên, không thay âm lượng hệ thống.")]
        private SoundMix mix = new SoundMix();
        [Header("Tệp âm thanh")]
        [SerializeField, Tooltip("Nhạc lặp từ lần bấm Chơi đầu tiên. Chọn tệp có điểm nối liền mạch.")]
        private AudioClip bgm = null;
        [SerializeField, Tooltip("Âm ngắn khi bấm nút. Tệp dài dễ chồng tiếng.")] private AudioClip uiClick = null;
        [SerializeField, Tooltip("Âm ngắn khi chọn xe. Tệp dài dễ chồng tiếng.")] private AudioClip carSelect = null;
        [SerializeField, Tooltip("Âm ngắn khi xe bị chặn. Tệp dài dễ chồng tiếng.")] private AudioClip carBlocked = null;
        [SerializeField, Tooltip("Âm ngắn khi xe vào bãi. Tệp dài dễ chồng tiếng.")] private AudioClip carPark = null;
        [SerializeField, Tooltip("Âm ngắn khi ghép ba. Tệp dài dễ chồng tiếng.")] private AudioClip matchThree = null;
        [SerializeField, Tooltip("Âm ngắn khi cảnh báo. Tệp dài dễ chồng tiếng.")] private AudioClip trafficWarning = null;
        [SerializeField, Tooltip("Âm ngắn khi xe ngang. Tệp dài dễ chồng tiếng.")] private AudioClip trafficPass = null;
        [SerializeField, Tooltip("Âm ngắn khi thắng. Tệp dài dễ chồng tiếng.")] private AudioClip levelWin = null;
        [SerializeField, Tooltip("Âm ngắn khi thua. Tệp dài dễ chồng tiếng.")] private AudioClip levelLose = null;

        private AudioSource ui, gameplay, music;
        private bool requested, started, paused;
        private float from, target, elapsed;
#if UNITY_EDITOR
        internal int MusicStarts { get; private set; }
#endif
        private bool suspended, modal;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private int warned;
#endif
        internal bool Enabled { get; private set; } = true;

        internal void Initialize(GameObject owner)
        {
            if (!ui) ui = CreateSource(owner);
            if (!gameplay) gameplay = CreateSource(owner);
            if (!music) music = CreateSource(owner);
            music.loop = true;
            music.clip = bgm;
            music.volume = 0f;
            suspended = modal = false;
            ReadPreference();
        }

        internal void BeginMusic()
        {
            requested = true;
            SyncPlayback();
        }

        internal void EndMusic()
        {
            if (music) music.Stop();
            requested = started = paused = false;
            from = target = elapsed = 0f;
        }

        private void SyncPlayback()
        {
            if (!requested || !music || !bgm) return;
            bool audible = Enabled && !suspended;
#if UNITY_EDITOR
            audible &= !simulate;
#endif
            if (audible && !started)
            {
                music.Play();
                started = true;
#if UNITY_EDITOR
                MusicStarts++;
#endif
            }
            else if (started && paused && audible)
            {
                music.UnPause();
                paused = false;
            }
            else if (started && !paused && !audible)
            {
                music.Pause();
                paused = true;
            }
        }

        // Một đường chuyển duy nhất. Mỗi lần đổi đích bắt đầu tại mức đang nghe.
        internal void TickMusic(MusicState context, float delta)
        {
            if (!started || paused) return;
            float next = Mathf.Clamp01(context switch
            {
                MusicState.Lobby => mix.lobby,
                MusicState.Result => mix.result,
                MusicState.Traffic => mix.traffic,
                _ => mix.gameplay
            });
            if (next != target)
            {
                from = music.volume;
                target = next;
                elapsed = 0f;
            }
            elapsed += delta;
            music.volume = mix.fadeDuration <= 0 ? target :
                Mathf.Lerp(from, target, elapsed / mix.fadeDuration);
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
            SyncPlayback();
            try { write(Enabled); }
            catch (Exception) { Debug.LogWarning("Không lưu được tùy chọn âm thanh."); }
        }

        internal void SetSuspended(bool inactive, bool modalOpen)
        {
            if (inactive && !suspended) StopAll();
            else if (modalOpen && !modal) StopGameplay();
            suspended = inactive;
            modal = modalOpen;
            SyncPlayback();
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
                SfxId.UiClick => (uiClick, mix.uiClick, "ui_click"),
                SfxId.CarSelect => (carSelect, mix.carSelect, "car_select"),
                SfxId.CarBlocked => (carBlocked, mix.carBlocked, "car_blocked"),
                SfxId.CarPark => (carPark, mix.carPark, "car_park"),
                SfxId.MatchThree => (matchThree, mix.matchThree, "match_three"),
                SfxId.TrafficWarning => (trafficWarning, mix.trafficWarning, "traffic_warning"),
                SfxId.TrafficPass => (trafficPass, mix.trafficPass, "traffic_pass"),
                SfxId.LevelWin => (levelWin, mix.levelWin, "level_win"),
                SfxId.LevelLose => (levelLose, mix.levelLose, "level_lose"),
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
            source.PlayOneShot(clip, Mathf.Clamp01(mix.masterSfx) * Mathf.Clamp01(gain));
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
            SyncPlayback();
        }
#endif
    }
}
