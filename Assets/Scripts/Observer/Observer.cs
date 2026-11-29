using UnityEngine;

public class Observer : MonoBehaviour
{
    [SerializeField] private Subject ThingToObserve;


    private void OnThingHappened()
    {
        print("THING HAPPENED OMG THATS CRAZY");
        //On Target Die (Thing Happening)
        //Place new target && replace ThingToObserve with new spawned target
    }

    private void Awake()
    {
        if (ThingToObserve != null)
        {
            ThingToObserve.ThingHappened += OnThingHappened;
        }
    }

    private void OnDestroy()
    {
        if (ThingToObserve != null)
        {
            ThingToObserve.ThingHappened -= OnThingHappened;
        }
    }
}
