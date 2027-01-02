using System;
using CJW.Code.Units;
using UnityEngine;

namespace CJW.Code.TurnSystem
{
    public class TurnManager : MonoBehaviour
    {
        [SerializeField] private UnitDataSO playerData;
        [SerializeField] private UnitDataSO enemyData;
        [SerializeField] private TurnSettingSO turnSetting;
        
        [SerializeField] private Unit unitPrefab; //나중에 풀로 바꾸기

        [SerializeField] private Transform playerPoint;
        [SerializeField] private Transform enemyPoint;

        private int _turnCount;
        private Unit _playerUnit;
        private Unit _enemyUnit;

        private bool _isBrake;

        private async void Awake()
        {
            _turnCount = 0;
            
            TurnStart();
            await RunBattle();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.D))
            {
                _isBrake = true;
            }
        }

        private void TurnStart()
        {
            _playerUnit = Instantiate(unitPrefab, playerPoint.position, playerPoint.rotation);
            _playerUnit.Initialize(playerData);
            
            _enemyUnit = Instantiate(unitPrefab, enemyPoint.position, enemyPoint.rotation);
            _enemyUnit.Initialize(enemyData);
            
        }

        private async Awaitable RunBattle()
        {
            _turnCount = 0;

            while (true)
            {
                if (_isBrake)
                {
                    Debug.Log("BattleEnd");
                    break;
                }
                _turnCount++;
                
                EnemyTurn();

                await PlayerTurn();
            }
        }

        private void EnemyTurn()
        {
            _enemyUnit.Action();
        }

        private async Awaitable PlayerTurn()
        {
            do await Awaitable.NextFrameAsync();
            while(!Input.GetKeyDown(KeyCode.Space));
            
            _playerUnit.Action();
        }
        
        private void OnDrawGizmos()
        {
            if (playerPoint == null || enemyPoint == null) return;
            
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(playerPoint.position, 0.1f);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(enemyPoint.position, 0.1f);
        }
    }
}