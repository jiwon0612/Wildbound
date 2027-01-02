using UnityEngine;

namespace CJW.Code.TurnSystem
{
    [CreateAssetMenu(fileName = "TurnSettingData", menuName = "SO/TurnSystem/TurnSetting", order = 0)]
    public class TurnSettingSO : ScriptableObject
    {
        public int TurnInterval;
    }
}