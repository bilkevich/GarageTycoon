using System.Collections.Generic;
using Garage;
using UnityEngine;

public class GarageMarketManager : MonoBehaviour
{
    public static GarageMarketManager Instance { get; private set; }

    private List<GarageData> availableGarages = new List<GarageData>();

    public IReadOnlyList<GarageData> AvailableGarages => availableGarages;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        InitializeMarket();
    }

    private void InitializeMarket()
    {
        availableGarages.Clear();

        foreach (GarageData garage in GarageManager.Instance.Garages)
        {
            GarageRuntimeData runtimeData =
                GarageManager.Instance.GetRuntimeData(garage.id);

            if (runtimeData == null)
                continue;

            if (!runtimeData.IsOwned)
            {
                availableGarages.Add(garage);
            }
        }
    }

    public bool IsAvailable(GarageData garage)
    {
        return availableGarages.Contains(garage);
    }

    public void RemoveFromMarket(GarageData garage)
    {
        if (garage == null)
            return;

        availableGarages.Remove(garage);
    }
}