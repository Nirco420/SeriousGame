using System;
using UnityEngine;
using UnityEngine.Splines;

public class CartManager : MonoBehaviour
{
    [SerializeField] private int totalCarts = 2;
    [SerializeField] private int maxCartCapacity;
    [SerializeField] private GameObject cartPrefab; 

    public int TotalCarts => totalCarts;
    public int availableCarts { get; private set; }

    public int MaxCartCapacity => maxCartCapacity;  

    public event Action <SegmentStorage> OnAssignmentChanged;
    public event Action<SegmentStorage, CartAssignment> OnCartAssigned;

    private void Awake()
    {
        availableCarts = totalCarts;
    }

    public bool AssignCart(SegmentStorage storage, int slot, CartAssignment assignment)
    {
        if (storage == null || availableCarts <= 0)
        {
            return false;
        }

        if (storage.TryAddAssignment(slot, assignment) == false)
        {
            return false;
        }

        GameObject cart = Instantiate(cartPrefab, assignment.Spline.transform);
        cart.transform.localPosition = Vector3.zero;
        SplineAnimate animation = cart.GetComponentInChildren<SplineAnimate>();
        animation.Container = assignment.Spline;
        animation.Restart(false);
        assignment.cartAnimate = animation;

        availableCarts--;
        OnAssignmentChanged?.Invoke(storage);

        OnAssignmentChanged?.Invoke(storage);
        OnCartAssigned?.Invoke(storage, assignment);

        return true;
    }

    public bool RemoveCart(SegmentStorage storage, int slot)
    {
        if (storage == null)
        {
            return false;
        }

        if (storage.TryGetAssignment(slot, out CartAssignment assignment) == false)
        {
            return false;
        }

        if (assignment.IsDriving)
        {
            assignment.RemovalRequested = true;
            OnAssignmentChanged?.Invoke(storage);
            return true;
        }

        storage.TryRemoveAssignment(slot, out _);

        if (assignment.Spline != null)
        {
            Destroy(assignment.Spline.gameObject);

        }

        availableCarts++;
        OnAssignmentChanged?.Invoke(storage);
        return true;
    }

    public void CompleteTrip(SegmentStorage storage, int slot)
    {
        if(storage.TryGetAssignment(slot, out CartAssignment assignment) == false)
        {
            return;
        }

        assignment.IsDriving = false;

        if (assignment.RemovalRequested)
        {
            RemoveCart(storage, slot);
        }
    }
}
