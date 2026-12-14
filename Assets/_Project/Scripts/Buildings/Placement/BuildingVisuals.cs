using UnityEngine;

public class BuildingVisuals : MonoBehaviour
{
    [SerializeField] private GameObject buildingModel;
    [SerializeField] private GameObject targetHighlight;

    [SerializeField, Range(0f, 1f)]
    private float brightness = 0.5f;

    private Renderer[] renderers;
    private MaterialPropertyBlock propertyBlock;

    private bool isConnected = true;
    private bool isHighlighted = false;

    private void Awake()
    {
        renderers = buildingModel.GetComponentsInChildren<Renderer>(true);
        propertyBlock = new MaterialPropertyBlock();

        if (targetHighlight != null)
        {
            targetHighlight.SetActive(false);
        }
    }

    public void SetConnected(bool connected)
    {
        isConnected = connected;
        UpdateVisuals();
    }

    public void SetHighlighted(bool highlighted)
    {
        isHighlighted = highlighted;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        foreach (Renderer renderer in renderers)
        {
            if (isConnected == true)
            {
                renderer.SetPropertyBlock(null);
            }
            else
            {
                Color originalColor = renderer.sharedMaterial.GetColor("_Color");

                Color darkColor = originalColor * brightness;
                darkColor.a = originalColor.a;

                propertyBlock.SetColor("_Color", darkColor);
                renderer.SetPropertyBlock(propertyBlock);
            }
        }

        if (targetHighlight != null)
        {
            targetHighlight.SetActive(isConnected && isHighlighted);
        }
    }
}