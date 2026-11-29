using UnityEngine;

public interface IPowerUp
{
    PlayerStats stats { get; }
    void Activate(bool powerOn);

    void Deactivate(bool poweroff);
}