using System.Collections.Generic;
using UnityEngine;

/*
 
격자 게임에서 MapManager가 해야 할 일들:

1. 칸마다 누가 있는지 정보를 바로 알 수 있어야 함 - 좌표 기반으로 확인?
2. 특정 칸에 캐릭터를 집어넣을 수 있어야 함.

그럼 목표를 좀 다르게 잡자.
최종 목표 : '적이나 플레이어의 범위 공격을 만들기 (반응만)'
 

시각적으로 보여주는건 다른 스크립트에서 하자.



작은 목표 : 플레이어의 이동



 */
public class MapManager : MonoBehaviour
{
    public static MapManager instance;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public Dictionary<(int x, int y), NodeInterface> allNode = new Dictionary<(int x, int y), NodeInterface>();

    void Start()
    {
        // 모종의 방법으로 이번 스테이지의 맵 크기와 각 노드들의 정보를 받기(이게 가장 중요할 듯)
        MapInterface testMap = new MapInterface();
        testMap.width = 5;
        testMap.height = 5;
        MapSetting(testMap);
    }

    void Update()
    {
        
    }


    // xValue, yValue가 아니라 (Direction.방향, value)을 사용하게 바꿔야함.
    public bool Move(Unit target, int xValue, int yValue)
    {
        // 타겟이 지금 이동할 수 있는 상태인지는 타겟 스크립트에서 알아서 확인하는게 좋을 듯. (속박 상태같은 것들)

        // target의 위치에서 이동 방향으로 이동할 수 있는지 (목표 위치와 경로가 막혀있지 않은지 체크)
        // 지금은 목적지만 확인하는 중. raycast마냥 경로를 하나씩 반복문으로 확인하면 간단하게 해결할 수 있을 듯.

        (int x, int y) newPos = (target.currentPos.x + xValue, target.currentPos.y + yValue);   // 새로운 위치 계산
        Debug.Log($"newPos = {newPos}");
        if (allNode.TryGetValue(newPos, out NodeInterface nodeInterface))   // 새로운 위치가 존재하는지 (맵탈 방지)
        {
            Debug.Log("newPos이 존재함");
            if (nodeInterface.occupant == null) // 새로운 위치가 비어있다면
            {
                // 그 자리에 target을 넣기
                nodeInterface.occupant = target;
                target.currentPos = newPos;
                return true;
            }
        }
        else
        {
            Debug.LogWarning("newPos이 존재하지 않음.");
        }
        return false;
    }


    private void MapSetting(MapInterface _mapInterface)
    {
        // 캐싱 먼저
        int width = _mapInterface.width;
        int height = _mapInterface.height;

        // 예외 처리
        if (width <= 0 || height <= 0)
        {
            Debug.LogWarning("맵의 가로 또는 세로 길이가 0 이하임.");
            return;
        }

        // 이전 맵 데이터 청소(초기화)
        allNode.Clear();

        // 좌표 기본값은 지금은 (0,0)이 아니라 (1,1)임
        // 노드에 값 채우기    // 지금은 각 노드들을 저장하는 string을 못 만들었으니 임시로 다 일반으로 채움
        for (int i = 1; i <= width; i++)
        {
            for (int j = 1; j <= height; j++)
            {
                // 현재 width,height칸의 노드의 값 채우기 (근데 지금은 채울 값이랄게 없음)
                NodeInterface currentNode = new NodeInterface();    // 채울 값이 없다.. 임시로 때워
                allNode.Add((i, j), currentNode);
                // Debug.Log($"({i},{j})칸 저장.");    // 음. 잘 됨
            }
        }
    }
}
