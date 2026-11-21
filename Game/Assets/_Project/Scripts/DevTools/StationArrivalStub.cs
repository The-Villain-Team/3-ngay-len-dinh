using System;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// TEMPORARY station-arrival trigger (DL-474), for test scenes only, until the train journey (P1-40) exists. After the configured
    /// delay (<c>TuningConfig.Events.StationStubDelaySeconds</c>, PROPOSED) it reports arrival at <see cref="StationIndex"/> (default 1 =
    /// Nhà hát Thành phố, DL-209) once; a debug key reports it again on demand (the EventDirector ignores repeats).
    /// <para>No gameplay code references this type: the scene wires <see cref="OnStationArrived"/> (or code subscribes to
    /// <see cref="StationArrived"/>) to <c>EventDirector.NotifyStationArrived</c>. <b>Replacement path:</b> P1-40 raises its own
    /// <c>StationArrived(int)</c>; the scene owner subscribes to that instead and this component is removed from the scenes. The Báo
    /// trigger condition (station index 1) does not change.</para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StationArrivalStub : MonoBehaviour
    {
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private int _stationIndex = EventIds.BaoTriggerStation;
        [SerializeField] private bool _fireAutomatically = true;
        [SerializeField] private Key _debugKey = Key.F5;
        [SerializeField] private UnityEvent<int> _onStationArrived = new UnityEvent<int>();

        private float _elapsed;
        private bool _autoFired;

        /// <summary>Raised with the station index each time the stub reports an arrival.</summary>
        public event Action<int> StationArrived;

        /// <summary>Inspector hook for the scene owner (e.g. a story systems host's NotifyStationArrived).</summary>
        public UnityEvent<int> OnStationArrived => _onStationArrived;

        public int StationIndex => _stationIndex;

        /// <summary>Configured delay; 0 when the configuration is missing (reported once in <c>Awake</c>).</summary>
        public float DelaySeconds => _tuning != null && _tuning.Events != null ? Mathf.Max(0f, _tuning.Events.StationStubDelaySeconds.Value) : 0f;

        /// <summary>True once the automatic report has been sent.</summary>
        public bool HasFired => _autoFired;

        /// <summary>Advances the delay; reports the arrival once when it is reached (automatic mode). Called from <c>Update</c>.</summary>
        /// <returns>True in the call that reported the arrival.</returns>
        public bool Tick(float deltaTime)
        {
            if (!_fireAutomatically || _autoFired || deltaTime < 0f)
            {
                return false;
            }

            _elapsed += deltaTime;
            if (_elapsed < DelaySeconds)
            {
                return false;
            }

            _autoFired = true;
            Fire();
            return true;
        }

        /// <summary>Reports an arrival at <see cref="StationIndex"/> now (debug key, tests).</summary>
        public void Fire()
        {
            Debug.Log($"[StationArrivalStub] TEMPORARY stub: arrival at station {_stationIndex} (DL-474; replaced by P1-40).");
            try
            {
                StationArrived?.Invoke(_stationIndex);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            _onStationArrived?.Invoke(_stationIndex);
        }

        private void Awake()
        {
            if (_tuning == null || _tuning.Events == null)
            {
                Debug.LogWarning("[StationArrivalStub] TuningConfig with an Events section is not assigned; the delay is 0.", this);
            }
        }

        private void Update()
        {
            Tick(Time.deltaTime);
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && _debugKey != Key.None && keyboard[_debugKey].wasPressedThisFrame)
            {
                Fire();
            }
        }
    }
}
