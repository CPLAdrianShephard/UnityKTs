using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopCartManager : MonoBehaviour
{
    [Serializable]
    public class ShopItemRow
    {
        public string ItemName = "Item";
        public int Price = 10;
        public int CartCount = 0;

        public TMP_Text NameText;
        public TMP_Text PriceText;
        public Button BuyButton;
    }

    public ShopItemRow[] ShopItems = new ShopItemRow[4];
    public TMP_Text TotalCartText;
    public Button NextDayButton;
    private int CurrentTotalSum = 0;

    private void Start()
    {
        for (int i = 0; i < ShopItems.Length; i++)
        {
            int ItemIndex = i;
            if (ShopItems[ItemIndex].BuyButton != null)
            {
                ShopItems[ItemIndex].BuyButton.onClick.AddListener(delegate { OnBuyButtonClicked(ItemIndex); });
            }
        }

        if (NextDayButton != null)
        {
            NextDayButton.onClick.AddListener(OnNextDayClicked);
        }

        RefreshAllUi();
        int CalculatedSum = PrintCartDetails(out CurrentTotalSum);
        UpdateTotalText(CalculatedSum);
    }

    public void OnBuyButtonClicked(int ItemIndex)
    {
        if (ItemIndex < 0 || ItemIndex >= ShopItems.Length)
        {
            return;
        }

        ShopItems[ItemIndex].CartCount = ShopItems[ItemIndex].CartCount + 1;
        Debug.Log("Added to cart: " + ShopItems[ItemIndex].ItemName);
        int CalculatedSum = PrintCartDetails(out CurrentTotalSum);
        UpdateTotalText(CalculatedSum);
    }

    public void OnNextDayClicked()
    {
        Debug.Log("Next day started. Prices doubled, sorry.");

        for (int i = 0; i < ShopItems.Length; i++)
        {
            DoublePrice(ref ShopItems[i].Price);
        }

        RefreshAllUi();

        int CalculatedSum = PrintCartDetails(out CurrentTotalSum);
        UpdateTotalText(CalculatedSum);
    }

    private void DoublePrice(ref int TargetPrice)
    {
        TargetPrice = TargetPrice * 2;
    }

    private int PrintCartDetails(out int TotalSumOut)
    {
        int RunningSum = 0;

        for (int i = 0; i < ShopItems.Length; i++)
        {
            ShopItemRow CurrentItem = ShopItems[i];
            if (CurrentItem.CartCount > 0)
            {
                int LineCost = CurrentItem.Price * CurrentItem.CartCount;
                Debug.Log("Item: " + CurrentItem.ItemName + " | Single Price: " + CurrentItem.Price + " | Line Cost: " + LineCost);
                RunningSum = RunningSum + LineCost;
            }
        }

        TotalSumOut = RunningSum;
        Debug.Log("Total Cart Sum: " + TotalSumOut);
        return RunningSum;
    }

    private void RefreshAllUi()
    {
        for (int i = 0; i < ShopItems.Length; i++)
        {
            if (ShopItems[i].NameText != null)
            {
                ShopItems[i].NameText.text = ShopItems[i].ItemName;
            }

            if (ShopItems[i].PriceText != null)
            {
                ShopItems[i].PriceText.text = "Price: " + ShopItems[i].Price;
            }
        }
    }

    private void UpdateTotalText(int SumValue)
    {
        if (TotalCartText != null)
        {
            TotalCartText.text = "Cart Total: " + SumValue;
        }
    }

}