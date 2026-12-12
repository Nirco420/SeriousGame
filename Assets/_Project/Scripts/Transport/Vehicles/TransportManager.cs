using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class TransportManager : MonoBehaviour
{
    [SerializeField] private SegmentStorage segmentStorage;
    [SerializeField] private CartManager cartManager;
    [SerializeField] private float moveSpeed;

    public void StartTransport()
    {
        foreach (var entry in segmentStorage.cartAssignments)
        {
            int slot = entry.Key;
            CartAssignment assignment = entry.Value;

            if (assignment.IsDriving == true)
            {
                continue;
            }

            StartCoroutine(TransportLifeCycle(slot, assignment));
        }
    }

    public bool HasActiveTrip()
    {
        foreach (CartAssignment assignment in segmentStorage.cartAssignments.Values)
        {
            if(assignment.IsDriving == true) 
            {
                return true;
            }
        }
        return false;
    }

    private IEnumerator TransportLifeCycle(int slot, CartAssignment assignment)
    {
        assignment.IsDriving = true;

        SplineAnimate animation = assignment.cartAnimate;

        animation.MaxSpeed = moveSpeed;
        animation.ObjectForwardAxis = SplineComponent.AlignAxis.ZAxis;
        animation.Restart(false);

        yield return MoveCart(animation, 1f);

        yield return new WaitForSeconds(1f);

        animation.ObjectForwardAxis = SplineComponent.AlignAxis.NegativeZAxis;
        yield return MoveCart(animation, 0f);
        animation.ObjectForwardAxis = SplineComponent.AlignAxis.ZAxis;
        animation.Restart(false);
        cartManager.CompleteTrip(segmentStorage, slot);
    }

    private IEnumerator MoveCart(SplineAnimate animation, float targetTime)
    {
        while (animation.NormalizedTime != targetTime)
        {
            animation.NormalizedTime = Mathf.MoveTowards(animation.NormalizedTime, targetTime, Time.deltaTime / animation.Duration);
            yield return null;
        }
    }


}
