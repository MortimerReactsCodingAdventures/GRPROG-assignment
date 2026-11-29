using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class FlyPowerUp : MonoBehaviour, IPowerUp
{
    float flyForce;
    public PlayerStats stats
    {
        get
        {
            return GameObject.Find("Fella").GetComponent<PlayerStats>();
        }
    }
    void IPowerUp.Activate(bool PowerOn)
    {
        stats.setCanFly(PowerOn);
    }
    void IPowerUp.Deactivate(bool Poweroff)
    {
        stats.setCanFly(Poweroff);
    }
}
