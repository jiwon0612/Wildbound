using UnityEngine;



// 맵의 한 칸에 대한 정보 묶음
public struct NodeInterface
{
    // 지형 타입 (땅, 벽 등등)
    // 지형 Enum도 만들어야하나...

    // 누가 이 칸에 있는지 (장애물이 있을 수도 있음)
    public GameObject occupant;    
}

// 맵 전체에 대한 정보 묶음
public struct MapInterface
{
    public int width;
    public int height;

    // 그리고 각 노드의 정보들. 이건 하나의 string으로 저장했다가 읽으면서 사용해야 수정과 관리가 편할 듯
}