using UnityEngine;
using UnityEngine.Splines;

public class CartAssignment
{
    public TransportTarget Target { get; }
    public SplineContainer Spline {  get; }

    public CartAssignment(TransportTarget target, SplineContainer spline)
    {
        Target = target;
        Spline = spline;
    }

}
