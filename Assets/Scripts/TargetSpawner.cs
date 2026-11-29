using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    int Counter = 0;
    public GameObject PointsTarget;
    public GameObject MultTarget;
    [SerializeField] private Subject CurrentTarget;

    private Vector3 randomPos;
    private void OnThingHappened()
    {
        print("THING HAPPENED OMG THATS CRAZY");
        Destroy(CurrentTarget.gameObject);
        CurrentTarget = Instantiate(PointsTarget, RandomiseSpawnPosition(), Quaternion.identity).GetComponent<Subject>();
        //Place new target && replace ThingToObserve with new spawned target
        print(CurrentTarget.name);

        CurrentTarget.ThingHappened += OnThingHappened;
    }

    private Vector3 RandomiseSpawnPosition()
    {
        randomPos = new Vector3(Random.Range(-4f, 4f), Random.Range(1f, 4f), Random.Range(5f, 10f));
        return randomPos;
    }


    private void Awake()
    {
        if (CurrentTarget != null)
        {
            CurrentTarget.ThingHappened += OnThingHappened;
        }
    }

    private void OnDestroy()
    {
        if (CurrentTarget != null)
        {
            CurrentTarget.ThingHappened -= OnThingHappened;
        }
    }
}
