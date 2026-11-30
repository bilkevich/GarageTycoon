using Garage;
using UI;
using UnityEngine;

public class GarageMarketUI : MonoBehaviour
{
    [Header("Market")]
    [SerializeField] private GarageCard garageCardPrefab;
    [SerializeField] private Transform contentParent;
    [SerializeField] private GarageDetailsUI detailsUI;

    private void Start()
    {
        RefreshMarket();
    }

    public void RefreshMarket()
    {
        ClearMarket();

        foreach (GarageData garage in GarageMarketManager.Instance.AvailableGarages)
        {
            GarageCard card =
                Instantiate(garageCardPrefab, contentParent);

            card.Setup(garage, detailsUI);
        }
    }

    private void ClearMarket()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
    }
}