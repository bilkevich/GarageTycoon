using System.Collections.Generic;
using Garage;
using TMPro;
using UnityEngine;

namespace UI
{
    public class GarageDetailsUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text infoText;

        [Header("Buttons")]
        [SerializeField] private GameObject buyButton;
        [SerializeField] private TMP_Text buyText;
        [SerializeField] private GameObject rentButton;
        [SerializeField] private GameObject ownedText;
        [SerializeField] private GameObject rentedText;
        [SerializeField] private GameObject sellButton;
        [SerializeField] private TMP_Text sellText;
        [SerializeField] private RepairObject repairPrefab;
        [SerializeField] private Transform contentParent;
        [SerializeField] private List<RepairObject> repairObjectsList = new List<RepairObject>();
        [SerializeField] private GarageManagementUI managementUI;
        [SerializeField] private int inspectPrice;
        [SerializeField] private TMP_Text inspectText;
        private GarageData currentGarage;
        private GarageRuntimeData currRuntimeData;

        public void ShowGarage(GarageData garage)
        {
            currentGarage = garage;

            currRuntimeData =
                GarageManager.Instance.GetRuntimeData(garage.id);
            
            SetInfoText(garage);
            
            UpdateOwnershipUI(currRuntimeData);
            
            gameObject.SetActive(true);
        }

        private void SetInfoText(GarageData garage)
        {
            inspectText.text = $"INSPECT : {inspectPrice}";
            float marketValue =
                GarageValuation.GetPossibleValue(currRuntimeData.Data);

            var purchasePrice = GarageValuation.GetPurchasePrice(garage);
            
            float priceDifference =
                (marketValue - purchasePrice) / marketValue;

            GetDealRate(priceDifference);
            titleText.text = garage.garageName;
            infoText.text =
                $"Area: {garage.area:0} m²\n" +
                $"Condition: {currRuntimeData.CurrentCondition * 100:0}%\n" +
                $"Purchase Price: ${purchasePrice:N0}\n" +
                $"Market Value: ${marketValue:N0}\n" +
                $"Current Rent Potential: ${garage.monthlyRent*currRuntimeData.CurrentCondition:N0}/month\n" +
                $"{GetDealRate(priceDifference)}";
        }

        private string GetDealRate(float priceDifference)
        {
            string dealRating;

            if (priceDifference >= 0.15f)
            {
                dealRating = "Deal: Good";
            }
            else if (priceDifference <= -0.15f)
            {
                dealRating = "Deal: Bad";
            }
            else
            {
                dealRating = "Deal: Fair";
            }
            return dealRating;
        }

        //update info after we complete repair
        public void UpdateSellText()
        {
            sellText.text = $"SELL : {Mathf.RoundToInt(GarageValuation.GetSellPrice(currRuntimeData, currRuntimeData.Data))}";
            var purchasePrice = GarageValuation.GetPurchasePrice(currRuntimeData.Data);
            buyText.text = $"BUY : {Mathf.RoundToInt(purchasePrice)}";
            
            SetInfoText(currRuntimeData.Data);
        }

        public void BuyGarage()
        {
            if (currentGarage == null)
                return;

            bool purchased =
                GarageManager.Instance.TryBuyGarage(currentGarage.id);

            if (!purchased)
                return;

            GarageRuntimeData runtimeData =
                GarageManager.Instance.GetRuntimeData(currentGarage.id);
            
            UpdateOwnershipUI(runtimeData);
            
            managementUI.RefreshList();
        }

        public void RentGarage()
        {
            if (currentGarage == null)
                return;

            bool rented =
                GarageManager.Instance.TryRentGarage(currentGarage.id);

            if (!rented)
                return;

            GarageRuntimeData runtimeData =
                GarageManager.Instance.GetRuntimeData(currentGarage.id);

            UpdateOwnershipUI(runtimeData);
        }

        private void UpdateOwnershipUI(GarageRuntimeData runtimeData)
        {
            bool isOwned = runtimeData != null && runtimeData.IsOwned;
            bool isRented = runtimeData != null && runtimeData.IsRented;

            buyButton.SetActive(!isOwned);
            rentButton.SetActive(isOwned && !isRented);
            sellButton.SetActive(isOwned);
            sellText.text = $"Sell {Mathf.RoundToInt(GarageValuation.GetSellPrice(runtimeData, runtimeData.Data))}";
            var purchasePrice = GarageValuation.GetPurchasePrice(currRuntimeData.Data);
            buyText.text = $"BUY : {Mathf.RoundToInt(purchasePrice)}";
            ownedText.SetActive(isOwned);
            rentedText.SetActive(isRented);
            ShowRepairList(runtimeData, isOwned);
        }

        private void ShowRepairList(GarageRuntimeData runtimeData, bool isOwned)
        {
            foreach (RepairObject repairObject in repairObjectsList)
            {
                Destroy(repairObject.gameObject);
            }
            repairObjectsList.Clear();
            
            if(!isOwned)
                return;
            
            foreach (GarageRepairData repair in runtimeData.Data.availableRepairs)
            {
                RepairObject repairObject = Instantiate(repairPrefab, contentParent);
                repairObject.Setup(runtimeData, repair, this);
                repairObjectsList.Add(repairObject);
            }
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }
        
        public void SellGarage()
        {
            if (currentGarage == null)
                return;

            bool sold =
                GarageManager.Instance.TrySellGarage(currentGarage.id);

            if (!sold)
                return;

            GarageRuntimeData runtimeData =
                GarageManager.Instance.GetRuntimeData(currentGarage.id);

            ClearRepairObj();

            UpdateOwnershipUI(runtimeData);
            
            managementUI.RefreshList();
        }

        public void InspectGarage()
        {
            if (GameManager.Instance.TrySpendMoney(inspectPrice))
            {
                GarageRuntimeData runtimeData =
                    GarageManager.Instance.GetRuntimeData(currentGarage.id);
            
                ShowRepairList(runtimeData, true);
            }
        }

        private void ClearRepairObj()
        {
            foreach (RepairObject repairObject in repairObjectsList)
            {
                repairObject.ClearRepair();
                Destroy(repairObject.gameObject);
                
            }
            repairObjectsList.Clear();
        }
    }
}