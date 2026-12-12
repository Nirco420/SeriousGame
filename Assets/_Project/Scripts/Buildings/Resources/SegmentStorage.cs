using System.Collections.Generic;
using UnityEngine;

public class SegmentStorage : MonoBehaviour
{
    [SerializeField] private GameObject startPoint;
    private BuildingData buildingData;
    private Segment segment;
    public ResourceData storedResource {  get; private set; }
    private List<ResourceProduction> resourceBuildings = new List<ResourceProduction>();

    public int currentAmount {  get; private set; }
    public int maxCapacity { get; private set; }
    public int assignedCarts => cartAssignments.Count;

    public Transform StartPoint => startPoint.transform;
    public GridManager Grid => segment.grid;
    public Segment Segment => segment;
    public Dictionary<int, CartAssignment> cartAssignments { get; private set; } = new Dictionary<int, CartAssignment>();

    public void Awake()
    {
        segment = GetComponentInParent<Segment>();
        buildingData = GetComponent<BuildingModel>().BuildingData;
        storedResource = buildingData.resource;
        maxCapacity = buildingData.maxStorage;
        currentAmount = 0;
    }

    public void AddResources(int amount) //Berechnet wieviel Speicher im Gebäude noch frei ist und rechnet dann denn niedrigsten wert drauf
    {
        if (amount  < 0)
        {
            return;
        }
        int freeStorage = maxCapacity - currentAmount;
        amount = Mathf.Min(freeStorage, amount);
        currentAmount += amount;

    }

    public int RemoveResources(int amount) //Schaut wieviele Ressourcen entnommen werden können und rechnet dann den niedrigeren raus
    {
        if (amount < 0)
        {
            return 0;
        }

        amount = Mathf.Min(currentAmount, amount);
        currentAmount -= amount;

        return amount;

    }

    public void RegisterProducer(ResourceProduction productionBuilding) //Prüfen ob Produzent schon in der Liste ist wenn nicht, dann hinzufügen
    {
        if(productionBuilding == null)
        {
            return; 
        }

        if (resourceBuildings.Contains(productionBuilding) == true)
        {
            return;
        }

        resourceBuildings.Add(productionBuilding);
    }

    public void RemoveProducer(ResourceProduction productionBuilding) //Producer wieder aus liste entfernen
    {
        resourceBuildings.Remove(productionBuilding);
    }

    public void ProducePerRound() //Durch Producer Liste itterrieren und jeden Produzieren lassen.
    {
        foreach (ResourceProduction producer in resourceBuildings)
        {
            producer.ProduceResource();
            Debug.Log("Resource wurde hinzugefügt: " + currentAmount + "/" + maxCapacity);
        }
    }
    

    public bool HasAssignment (int slot)
    {
        return cartAssignments.ContainsKey(slot);
    }

    public bool TryGetAssignment (int slot, out CartAssignment assignment)
    {
        return cartAssignments.TryGetValue(slot, out assignment);
    }

    public bool TryAddAssignment(int slot, CartAssignment assignment)
    {
        if (slot < 1 || slot > 3)
        {
            return false;
        }

        if (cartAssignments.ContainsKey(slot))
        {
            return false;
        }

        if (assignment == null || assignment.Target == null || assignment.Spline == null)
        {
            return false;
        }

        if (segment == null || assignment.Target.ownerSegment != segment)
        {
            return false;
        }

        cartAssignments.Add(slot, assignment);
        return true;
    }

    public bool TryRemoveAssignment(int slot, out CartAssignment assignment)
    {
        if (cartAssignments.TryGetValue(slot, out assignment) == false)
        {
            return false;
        }

        cartAssignments.Remove(slot);
        return true;
    }
}
