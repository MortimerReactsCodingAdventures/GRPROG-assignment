using UnityEngine;
using System;

public class TargetScript : MonoBehaviour, ITarget
{
    public bool alive;
    [SerializeField] private float points = 100;
    public Subject mySubject;

    public PointsManager pointsManager;

    public virtual void Start()
    {
        pointsManager = GameObject.FindGameObjectWithTag("PointsManager").GetComponent<PointsManager>();
        print("Doing My Thing");
    }

    public virtual void TargetHit()
    {
        Debug.Log("Virtual Method Called");
        pointsManager.GivePoints(points);
        mySubject.DoThing();
    }

    public virtual void WhatAmI()
    {
        Debug.Log("I am a points Target");
    }

    private void OnDestroy()
    {
        print("Destroyed Target");
    }
}
