using System.Collections;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Splines;

public class TransportManager : MonoBehaviour
{
    [SerializeField] private SegmentStorage segmentStorage;
    [SerializeField] private CartManager cartManager;
    [SerializeField] private float moveSpeed;
    [SerializeField] private MainStorrage mainStorage;
    private TransportNetwork transportNetwork;

    private int reservedStorage = 0;


    private void Awake()
    {
        transportNetwork = GetComponent<TransportNetwork>();
    }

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

        ResourceProduction production = assignment.Target.GetComponent<ResourceProduction>();

        bool isCity = assignment.Target == transportNetwork.CityTarget;

        animation.MaxSpeed = moveSpeed;
        animation.ObjectForwardAxis = SplineComponent.AlignAxis.ZAxis;
        animation.Restart(false);

        if (isCity == true)
        {
            LoadForCity(assignment);
        }

        yield return MoveCart(animation, 1f);

        if (isCity == true)
        {
            DeliverToCity(assignment);
        }
        else if (production != null)
        {
            CollectResources(assignment, production);
        }

        yield return new WaitForSeconds(1f);

        animation.ObjectForwardAxis = SplineComponent.AlignAxis.NegativeZAxis;
        yield return MoveCart(animation, 0f);

        if (isCity == false && assignment.loadedAmount > 0)
        {
            DeliverResources(assignment);
        }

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

    private void CollectResources(CartAssignment assignment, ResourceProduction resourceProduction)
    {
        int freeStorage = segmentStorage.maxCapacity - segmentStorage.currentAmount - reservedStorage;

        if (freeStorage <= 0)
        {
            return;
        }

        int maxAmount = Mathf.Min(freeStorage, cartManager.MaxCartCapacity);

        int amount = resourceProduction.RemoveResources(maxAmount);

        assignment.LoadCart(amount);

        reservedStorage += amount;
    }

    private void DeliverResources(CartAssignment assignment)
    {
        int amount = assignment.UnloadCart();

        segmentStorage.AddResources(amount);

        reservedStorage -= amount;
    }

    private void LoadForCity(CartAssignment assignment)
    {
        int amount = segmentStorage.RemoveResources(cartManager.MaxCartCapacity);

        assignment.LoadCart(amount);
    }

    private void DeliverToCity(CartAssignment assignment)
    {
        int amount = assignment.UnloadCart();

        mainStorage.AddResources(amount, segmentStorage.storedResource);
    }


}
