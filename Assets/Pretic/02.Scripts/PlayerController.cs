using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : Unit
{
    void Start()
    {
        // 임시로 1,1
        currentPos = (1, 1);
    }

    void Update()
    {
        // 이거 wasd 다 만들지 말고 한번에 하자.
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            Move(0, 1);
        }
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            Move(0, -1);
        }
    }
}
