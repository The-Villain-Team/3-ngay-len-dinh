using System;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// Stamina component on the Player (P1-15), the single stamina owner (P1-15 boundary). Ticks <see cref="StaminaModel"/>
    /// with the player's pose and the current GameState mode; exposes the value and a change event for the HUD (P1-42).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerStamina : MonoBehaviour
    {
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private PlayerController _player;

        private StaminaModel _model;

        public event Action<float> Changed;

        public float Value => Model.Value;

        public float Max => Model.Max;

        public float SpeedMultiplier => Model.SpeedMultiplier;

        public bool IsPaused => _gameStateHost != null && Model.IsPausedIn(_gameStateHost.GameState.CurrentMode);

        private StaminaModel Model
        {
            get
            {
                if (_model == null)
                {
                    if (_tuning == null || _tuning.Stamina == null)
                    {
                        throw new InvalidOperationException("[PlayerStamina] TuningConfig with a Stamina section is not assigned.");
                    }

                    _model = new StaminaModel(StaminaSettings.From(_tuning.Stamina));
                    _model.Changed += value => Changed?.Invoke(value);
                }

                return _model;
            }
        }

        private void Awake()
        {
            _ = Model;
        }

        private void Update()
        {
            if (_player == null || _gameStateHost == null)
            {
                return;
            }

            Model.Tick(Time.deltaTime, _player.Pose, _gameStateHost.GameState.CurrentMode);
        }
    }
}
