using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance;

    public bool JumpPressed { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void Jump()
    {
        Debug.Log("JUMP BUTTON CLICKED");
        JumpPressed = true;
        
    }

    public void ConsumeJump()
    {
        JumpPressed = false;
    }
}