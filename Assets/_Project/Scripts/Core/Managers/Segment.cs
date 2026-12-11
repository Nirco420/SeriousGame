using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Segment : MonoBehaviour
{
    public GridManager grid;
    public MeshCollider surface;
    public SegmentStorage segmentStorage;
    public ResourceData allowedResources;
    public Transform buildingParents;

    public List<TransportTarget> transportTargets {  get; private set; } = new List<TransportTarget>();

    public void RegisterTarget(TransportTarget target)
    {
        if(target == null || target.ownerSegment != this)
        {
            return;
        }

        if (transportTargets.Contains(target) == false)
        {
            transportTargets.Add(target);
        } 
    }

    public void UnregisterTarget(TransportTarget target)
    {
        transportTargets.Remove(target);
    }
}
