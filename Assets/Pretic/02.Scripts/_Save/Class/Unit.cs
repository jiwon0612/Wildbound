using UnityEngine;

public class Unit : MonoBehaviour
{
    // 참조
    protected MapManager mapManager;


    
    public (int x, int y) currentPos;




    // 캐싱
    protected virtual void Awake()
    {
        Caching();
    }
    protected virtual void Caching()
    {
        mapManager = MapManager.instance;
    }



    public void Move(int xValue, int yValue)
    {
        // 이동 요청
        if (mapManager.Move(this, xValue, yValue))
        {
            // 성공하면 유니티 엔진의 좌표 이동
            transform.position = new Vector3 (currentPos.x, 0, currentPos.y);   // MapManager에서 currentPos 바꿔줌. // 너무 연관이 짙은 느낌이긴 하다.
        }
    }
}