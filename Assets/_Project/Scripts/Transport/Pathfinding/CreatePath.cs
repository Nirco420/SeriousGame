using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class CreatePath : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private RoadPathFinder pathFinder;

    public SplineContainer CreateSpline(List<Vector3> splinePositions, GridManager segmentGrid, Vector3 startPos, Vector3 targetPos)
    {
       if(segmentGrid == null || segmentGrid.IsReady == false)
       {
            return null;
       }

       if(splinePositions == null ||  splinePositions.Count == 0)
       {
            return null;
       }

        // Die Route enthält bereits die Start- und Zielzelle.
        // An diesen Zellen ersetzen die Anschlusspunkte den Zellmittelpunkt.
        if (splinePositions.Count <= 2 && (targetPos - startPos).sqrMagnitude < 0.00000001f)
        {
            return null;
        }

        GameObject pathObject = new GameObject("TransportRoute");
        pathObject.transform.SetParent(segmentGrid.transform, false);

        SplineContainer container = pathObject.AddComponent<SplineContainer>();

        Spline spline = new Spline();
        spline.Closed = false;

        AddPoint(startPos);
        for (int i = 1; i < splinePositions.Count - 1; i++)
        {
            AddPoint(splinePositions[i]);
        }
        AddPoint(targetPos);

        void AddPoint(Vector3 worldPosition)
        {
            float3 localPosition = pathObject.transform.InverseTransformPoint(worldPosition);
            spline.Add(new BezierKnot(localPosition), TangentMode.Linear);
        }

        container.Spline = spline;
        return container;
    }
}
