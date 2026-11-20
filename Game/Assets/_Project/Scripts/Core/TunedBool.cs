using System;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>A boolean tuning switch with its design status and source (same rules as <see cref="TunedFloat"/>).</summary>
    [Serializable]
    public struct TunedBool
    {
        [SerializeField] private bool _value;
        [SerializeField] private ConfigValueStatus _status;
        [SerializeField] private string _source;

        public TunedBool(bool value, ConfigValueStatus status, string source)
        {
            _value = value;
            _status = status;
            _source = source;
        }

        public bool Value => _value;

        public ConfigValueStatus Status => _status;

        public string Source => _source ?? string.Empty;

        public override string ToString() => $"{_value} ({_status}; {Source})";
    }
}
