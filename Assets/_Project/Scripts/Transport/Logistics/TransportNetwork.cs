using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransportNetwork : MonoBehaviour
{
    private Segment segment;

    [SerializeField] private RoadPathFinder pathFinder;

    public List<TransportTarget> reachableTargets { get; private set; } = new List<TransportTarget>();

    [SerializeField] private TransportTarget cityTarget;

    public TransportTarget CityTarget => cityTarget;

    private void Awake()
    {
        segment = GetComponent<Segment>();
    }

    private IEnumerator Start()
    {
        yield return null;

        UpdateNetwork();
    }

    public void UpdateNetwork()
    {
        reachableTargets.Clear();

        SegmentStorage storage = segment.segmentStorage;
        GridManager grid = segment.grid;

        Vector3 startPosition = storage.StartPoint.position;

        foreach (TransportTarget target in segment.transportTargets)
        {
            if (target == null || target.isActiveAndEnabled == false)
            {
                continue;
            }

            if (target.AcessPoint == null)
            {
                continue;
            }

            if (target.GetComponent<SegmentStorage>() == storage)
            {
                continue;
            }

            List<Vector3> route = pathFinder.CreateWorldRoute(
                grid,
                startPosition,
                target.AcessPoint.position
            );

            bool connected = route.Count > 0;

            if (connected == true)
            {
                reachableTargets.Add(target);
            }

            BuildingVisuals visuals = target.GetComponent<BuildingVisuals>();

            if (visuals != null)
            {
                visuals.SetConnected(connected);
            }
        }
    }
}