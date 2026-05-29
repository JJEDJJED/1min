using UnityEngine;

public class DrinkInteractable : InteractableObject
{
    public GameObject drinkObject;
    public GameObject spilledLiquid;

    private void Start()
    {
        if (drinkObject != null)
        {
            drinkObject.SetActive(true);
        }
        if (spilledLiquid != null)
        {
            spilledLiquid.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData == null || stateData.drinkRemoved)
        {
            return;
        }

        if (drinkObject != null)
        {
            drinkObject.SetActive(false);
        }
        if (spilledLiquid != null)
        {
            spilledLiquid.SetActive(true);
        }

        stateData.drinkRemoved = true;
        stateData.liquidCleaned = false;
        if (uiManager != null)
        {
            uiManager.ShowHint("饮料拿走了，但桌上洒出了一点液体。");
        }
    }
}
