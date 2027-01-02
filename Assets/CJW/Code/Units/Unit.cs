using UnityEngine;

namespace CJW.Code.Units
{
    public class Unit : MonoBehaviour
    {
        private UnitDataSO _data;
        
        public void Initialize(UnitDataSO data)
        {
            _data = data;
        }

        public void Action()
        {
            Debug.Log($"{_data.Name}이 행동함");
        }
    }
}