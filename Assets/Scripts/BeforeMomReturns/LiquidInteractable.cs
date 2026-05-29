using UnityEngine;

public class LiquidInteractable : InteractableObject
{
    public GameObject spilledLiquid;

    public override void Interact()
    {
        if (stateData == null || !stateData.drinkRemoved || stateData.liquidCleaned)
        {
            return;
        }

        if (spilledLiquid != null)
        {
            spilledLiquid.SetActive(false);
        }

        stateData.liquidCleaned = true;
        if (uiManager != null)
        {
            uiManager.ShowHint("饮料渍擦干净了。");
        }
    }
}
