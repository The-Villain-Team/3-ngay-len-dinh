using System;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// One tuning value with its design status and source (P1-04: "Ghi rõ nguồn và trạng thái từng giá trị"; DL-122).
    /// Used by the configuration sections added in the train-slice work package. Values live only in the config assets.
    /// </summary>
    [Serializable]
    public struct TunedFloat
    {
        [SerializeField] private float _value;
        [SerializeField] private ConfigValueStatus _status;
        [SerializeField] private string _source;

        public TunedFloat(float value, ConfigValueStatus status, string source)
        {
            _value = value;
            _status = status;
            _source = source;
        }

        public float Value => _value;

        public ConfigValueStatus Status => _status;

        /// <summary>Where the value comes from (document section or decision ID).</summary>
        public string Source => _source ?? string.Empty;

        public override string ToString() => $"{_value} ({_status}; {Source})";
    }
}
