using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CreatePath : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private RoadPathFinder pathFinder;

    public void CreateSpline(List<Vector3> splintePositions, GridManager segmentGrid, Vector3 startPos, Vector3 targetPos)
    {
        splintePositions = pathFinder.CreateWorldRoute(segmentGrid, startPos, targetPos);

        foreach (Vector3 splineKnot in splintePositions)
        {

        }
    }
}
