using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;

    public bool canFly;


    public float GetMoveSpeed()
    {
        return moveSpeed;
    }
    public float GetJumpForce()
    {
        return jumpForce;
    }

    public bool GetCanFly()
    {
        return canFly;
    }
    public void setCanFly(bool Fly)
    {
        canFly = Fly;
    }
}
 
