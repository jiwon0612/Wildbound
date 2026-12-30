using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController : MonoBehaviour
{
    public MapManager mapManager;   // 드래그 & 드롭

    void Start()
    {
        Move(Direction.North, 1);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            Moving(0, 1);
        }
    }

    public void Move(Direction dir, int value)
    {
        Debug.Log($"{dir}방향으로 {value}칸만큼 이동합니다.");
    }
    public void Move(int xValue, int yValue)
    {
        Debug.Log($"X축으로 {xValue}만큼, Y축으로 {yValue}만큼 이동합니다.");
    }
    public void Move(Vector2 moveVector)
    {
        Debug.Log($"X축으로 {moveVector.x}만큼, Y축으로 {moveVector.y}만큼 이동합니다.");
    }
    private void Moving(int xValue, int yValue)
    {
        mapManager.Moving(gameObject, xValue, yValue);
    }
}
