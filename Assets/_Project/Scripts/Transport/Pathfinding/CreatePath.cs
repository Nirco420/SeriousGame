using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class CreatePath : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private RoadPathFinder pathFinder;

    public SplineContainer CreateSpline(List<Vector3> splintePositions, GridManager segmentGrid, Vector3 startPos, Vector3 targetPos)
    {
       if(segmentGrid == null || segmentGrid.IsReady == false)
       {
            return null;
       }

       if(splintePositions == null ||  splintePositions.Count == 0)
       {
            return null;
       }

        List<Vector3> points = new List<Vector3>();
        points.Add(startPos);
        points.AddRange(splintePositions);
        points.Add(targetPos);


        for (int i = points.Count - 1; i >= 0; i--)
        {
            if ((points[i] - points[i - 1]).sqrMagnitude < 0.00000001f)
            {
                points.RemoveAt(i);
            }
        }

        if (points.Count < 2)
        {
            return null;
        }

        GameObject pathObject = new GameObject("TransportRoute");
        pathObject.transform.SetParent(segmentGrid.transform, false);

        SplineContainer container = pathObject.AddComponent<SplineContainer>();

        Spline spline = new Spline();
        spline.Closed = false;

        foreach (Vector3 pos in splintePositions)
        {
            Vector3 localPosition = pathObject.transform.InverseTransformPoint(pos);

            BezierKnot knot = new BezierKnot(new float3(localPosition.x, localPosition.y, localPosition.z));

            spline.Add(knot, TangentMode.Linear);
        }

        container.Spline = spline;
        return container;
    }
}
