using System;
using UnityEngine;

public class MultiplierScript : TargetScript, ITarget
{

    public float Multiplier = .1f;


    public override void TargetHit()
    {
        Debug.Log("Override Method Called");
        pointsManager.UpgradeMultiplier(Multiplier);
        mySubject.DoThing();
    }

    public override void WhatAmI()
    {
        Debug.Log("I am a Multiplier Target");
    }
}
