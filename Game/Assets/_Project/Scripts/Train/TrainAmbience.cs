using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Background sound for the whole game (user 2026-12-10, DL-560; volumes PROPOSED): a small cheerful instrumental tune and the
    /// metro rumble. One object that survives scene reloads (<c>DontDestroyOnLoad</c>), so a day change does not restart the music.
    /// <list type="bullet">
    /// <item>Music: <c>Resources/TrainMusic</c> (the file <c>_Project/Audio/Resources/TrainMusic.mp3</c>, <c>.ogg</c> or <c>.wav</c>);
    /// without it a synthesised stand-in tune plays (<see cref="TrainAmbienceSounds.FallbackMusic"/>).</item>
    /// <item>Rumble: louder and a little higher while the train runs, quiet and low at a station
    /// (<see cref="OutsideViewScroller.SpeedFactor"/>).</item>
    /// </list>
    /// Sound only: never touches gameplay state. Created by <see cref="Systems.StorySystemsHost"/>; play mode only.
    /// </summary>
    public sealed class TrainAmbience : MonoBehaviour
    {
        public const string MusicResource = "TrainMusic";

        // User 2026-12-10: the music is loud from the very first frame (no fade-in) and, as the system is about to appear, eases
        // down and stays there.
        public const float MusicStartVolume = 0.6f;
        public const float MusicSettledVolume = 0.15f;
        public const float SettleSeconds = 3f;
        private const float RumbleMovingVolume = 0.3f;
        private const float RumbleStoppedVolume = 0.08f;

        private AudioSource _music;
        private AudioSource _rumble;
        private OutsideViewScroller _scroller;
        private float _searchCooldown;
        private float _speed = 1f;
        private float _musicVolume = MusicStartVolume;
        private bool _settled;

        public static TrainAmbience Instance { get; private set; }

        /// <summary>True when a real music file was found (false = the synthesised stand-in).</summary>
        public bool HasMusicFile { get; private set; }

        public AudioSource Music => _music;

        public AudioSource Rumble => _rumble;

        /// <summary>True once the music has been asked to settle to its lower level (it never goes back up).</summary>
        public bool IsMusicSettled => _settled;

        /// <summary>Eases the music down to <see cref="MusicSettledVolume"/> over <see cref="SettleSeconds"/>; it stays there.</summary>
        public void SettleMusic()
        {
            _settled = true;
        }

        /// <summary>Creates the ambience once (play mode only) and returns it; later calls return the same object.</summary>
        public static TrainAmbience Ensure()
        {
            if (Instance != null || !Application.isPlaying)
            {
                return Instance;
            }

            var go = new GameObject("TrainAmbience");
            DontDestroyOnLoad(go);
            return go.AddComponent<TrainAmbience>();
        }

        private void Awake()
        {
            Instance = this;
            var file = Resources.Load<AudioClip>(MusicResource);
            HasMusicFile = file != null;
            _music = CreateSource(HasMusicFile ? file : TrainAmbienceSounds.FallbackMusic());
            _rumble = CreateSource(TrainAmbienceSounds.Rumble());
            _music.Play();
            _rumble.Play();
            Apply();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (_scroller == null)
            {
                _searchCooldown -= Time.unscaledDeltaTime;
                if (_searchCooldown <= 0f)
                {
                    _searchCooldown = 1f; // the scene (and its scroller) is replaced on every day change
                    _scroller = FindAnyObjectByType<OutsideViewScroller>();
                }
            }

            // Capped step: the first frames after entering Play Mode or loading a scene can take a second or more.
            float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 15f);
            if (_settled)
            {
                _musicVolume = Mathf.MoveTowards(_musicVolume, MusicSettledVolume, dt * (MusicStartVolume - MusicSettledVolume) / SettleSeconds);
            }

            float target = _scroller == null ? 1f : _scroller.SpeedFactor;
            _speed = Mathf.MoveTowards(_speed, target, dt * 0.8f);
            Apply();
        }

        private void Apply()
        {
            _music.volume = _musicVolume;
            _rumble.volume = Mathf.Lerp(RumbleStoppedVolume, RumbleMovingVolume, _speed);
            _rumble.pitch = Mathf.Lerp(0.8f, 1f, _speed);
        }

        private AudioSource CreateSource(AudioClip clip)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0f;
            return source;
        }
    }
}
