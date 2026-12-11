using UnityEngine;

public class CartManager : MonoBehaviour
{
    [SerializeField] private int totalCarts = 2;

    public int TotalCarts => totalCarts;
    public int availableCarts { get; private set; }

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
        availableCarts--;
        return true;
    }

    public bool RemoveCart(SegmentStorage storage, int slot)
    {
        if (storage == null)
        {
            return false;
        }

        if (storage.TryRemoveAssignment(slot, out CartAssignment assignment) == false)
        {
            return false;
        }

        if (assignment.Spline != null)
        {
            Destroy(assignment.Spline.gameObject);

        }

        availableCarts++;
        return true;
    }

  
}
