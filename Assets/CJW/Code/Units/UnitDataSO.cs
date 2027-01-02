using UnityEngine;

namespace CJW.Code.Units
{
    [CreateAssetMenu(fileName = "UnitData", menuName = "SO/Unit/UnitData", order = 0)]
    public class UnitDataSO : ScriptableObject
    {
        public string Name;
        public string Description;
        public int ActionPoints;
    }
}