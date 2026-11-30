using Garage;
using TMPro;
using UI;
using UnityEngine;

public class GarageManagementUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private GarageCard garageCardPrefab;
    [SerializeField] private GarageDetailsUI detailsUI;
    [SerializeField] private TMP_Text titleText;
    //[SerializeField] private TMP_Text countText;

    [Header("Tabs")]
    [SerializeField] private GameObject myGaragesActive;
    [SerializeField] private GameObject marketActive;

    private bool showingMyGarages = true;

    private void Start()
    {
        ShowMyGarages();
        //if we dont have any garages then show market
        foreach (GarageData garage in GarageManager.Instance.Garages)
        {
            GarageRuntimeData runtimeData =
                GarageManager.Instance.GetRuntimeData(garage.id);

            if (runtimeData == null)
                continue;

            bool isOwned = runtimeData.IsOwned;
            if (isOwned) break;
            ShowMarket();
        }
    }

    public void ShowMyGarages()
    {
        showingMyGarages = true;

        titleText.text = "MY GARAGES";

        RefreshList();
    }

    public void ShowMarket()
    {
        showingMyGarages = false;

        titleText.text = "GARAGE MARKET";

        RefreshList();
    }

    public void RefreshList()
    {
        ClearList();

        int count = 0;

        foreach (GarageData garage in GarageManager.Instance.Garages)
        {
            GarageRuntimeData runtimeData =
                GarageManager.Instance.GetRuntimeData(garage.id);

            if (runtimeData == null)
                continue;

            bool isOwned = runtimeData.IsOwned;

            if (showingMyGarages && !isOwned)
                continue;

            if (!showingMyGarages && isOwned)
                continue;

            GarageCard card =
                Instantiate(garageCardPrefab, contentParent);

            card.Setup(garage, detailsUI);

            count++;
        }

        if (titleText.text.Contains("MY GARAGES"))
            titleText.text = "MY GARAGES";
        else titleText.text = "GARAGE MARKET";
        
        titleText.text += $" ({count})";
    }

    private void ClearList()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}