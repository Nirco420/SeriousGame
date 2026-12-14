using UnityEngine;

public class TransportTarget : MonoBehaviour
{
    [SerializeField] private string displayName;
    [SerializeField] private Transform acessPoint;

    public string DisplayName => displayName;
    public Transform AcessPoint => acessPoint;

    public Segment ownerSegment => GetComponentInParent<Segment>();
    private Segment registeredSegment;

    private void OnEnable()
    {
        RegisterIfReady();
    }

    private void Start()
    {
        RegisterIfReady();
    }

    public void RegisterIfReady()
    {
        Unregister();

        if(isActiveAndEnabled == false)
        {
            return;
        }

        BuildingModel building = GetComponent<BuildingModel>();

        if (building != null)
        {
            if (building.isPlaced == false)
            {
                return;
            }

            if (building.BuildingData.type == BuildingData.BuildingType.ROAD)
            {
                return;
            }
        }

        Segment segment = ownerSegment;

        if (segment == null)
        {
            return;
        }

        registeredSegment = segment;
        registeredSegment.RegisterTarget(this);

    }

    private void OnDisable()
    {
        Unregister();
    }

    private void Unregister()
    {
        if(registeredSegment != null)
        {
            registeredSegment.UnregisterTarget(this);
        }

        registeredSegment = null;
    }
}
