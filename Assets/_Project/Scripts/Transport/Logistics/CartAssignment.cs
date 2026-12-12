using UnityEngine;
using UnityEngine.Splines;

public class CartAssignment
{
    public TransportTarget Target { get; }
    public SplineContainer Spline {  get; }

    public SplineAnimate cartAnimate { get; set; }

    public bool IsDriving { get; set; }
    public bool RemovalRequested { get; set; }

    public CartAssignment(TransportTarget target, SplineContainer spline)
    {
        Target = target;
        Spline = spline;
    }

}
