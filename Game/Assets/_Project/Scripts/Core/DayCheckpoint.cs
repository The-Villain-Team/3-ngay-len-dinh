using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Core
{
    [Serializable]
    public sealed class DayCheckpoint
    {
        private const string Key = "journey.dayStart.v1";
        [SerializeField] private int day;
        [SerializeField] private List<string> flags;
        [SerializeField] private int earned;
        [SerializeField] private int lost;
        [SerializeField] private int yesterday;
        [SerializeField] private List<int> heardRemarks;

        public int Day => day;

        public DayCheckpoint(DayCarryOver.Snapshot start)
        {
            day = start?.Day ?? 1;
            flags = start == null ? new List<string>() : new List<string>(start.SetFlags);
            earned = start?.MeritEarned ?? 0;
            lost = start?.MeritLost ?? 0;
            yesterday = start?.YesterdayMerit ?? 0;
            heardRemarks = start == null ? new List<int>() : new List<int>(start.HeardRemarks);
        }

        public void Save()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }

        public static DayCheckpoint Read()
        {
            if (!PlayerPrefs.HasKey(Key)) return null;
            try
            {
                var data = JsonUtility.FromJson<DayCheckpoint>(PlayerPrefs.GetString(Key));
                if (data == null || data.day < DayRules.FirstDay || data.day > DayRules.SecretDay ||
                    data.earned < 0 || data.lost < 0 || data.flags == null || data.flags.Exists(string.IsNullOrWhiteSpace))
                    return null;
                return data;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        public void PrepareScene()
        {
            if (day == 1) DayCarryOver.Clear();
            else DayCarryOver.Store(day, flags, earned, lost, yesterday, heardRemarks);
        }
    }
}
