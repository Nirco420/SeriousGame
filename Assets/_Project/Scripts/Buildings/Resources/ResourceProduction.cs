using UnityEngine;

public class ResourceProduction : MonoBehaviour
{

    private SegmentStorage producerForStorage;
    private int productionQuantity;
    private ResourceData producedResource;
    [SerializeField] private ResourceDisplayUI displayUI;

    public int currentAmount {  get; private set; }
    private int maxCapacity;
    

    public void Setup(BuildingData buildingData, SegmentStorage segmentStorage) //Inizialisiert die aktuelle BuildingData und meldet sie als Producer im Lager
    {
        productionQuantity = buildingData.resourceQuantity;
        producedResource = buildingData.resource;
        producerForStorage = segmentStorage;
        producerForStorage.RegisterProducer(this);
        displayUI.SetResource(producedResource);
        displayUI.gameObject.SetActive(true);

        maxCapacity = buildingData.maxStorage;
        currentAmount = 0;
    }
    public void ProduceResource() //Lagert pro Runde die ProduktionsMenge des Gebäudes ein 
    {
        int freeCapacity = maxCapacity - currentAmount;
        int amount = Mathf.Min(freeCapacity, productionQuantity);

        currentAmount += amount;
    }

    public int RemoveResources(int amount)
    {
        amount = Mathf.Clamp(amount, 0, currentAmount);

        currentAmount -= amount;

        return amount;
    }

    public void OnDestroy() //Gebäude wieder abmelden wenn es nicht mehr existiert
    {
        if (producerForStorage != null)
        {
            producerForStorage.RemoveProducer(this);
        }
    }


}
