using UnityEngine;

public class Burger : MonoBehaviour
{
    private void Start()
    {
        string ResultMessage;

        MakeBurger("сыр", "кетчуп", "котлета", "огурец", out ResultMessage);
        Debug.Log(ResultMessage);

        MakeBurger("специальный соус", "булочка с кунжутом", "две котлеты", "нет", out ResultMessage);
        Debug.Log(ResultMessage);

        MakeBurger("огурец", "сыр", "котлета", "кетчуп", out ResultMessage);
        Debug.Log(ResultMessage);

        MakeBurger("сыр", "кетчуп", "котлета", "нет", out ResultMessage);
        Debug.Log(ResultMessage);
    }

    public void MakeBurger(string FirstIngredient, string SecondIngredient, string ThirdIngredient, string FourthIngredient, out string BurgerResult)
    {
        string[] InputIngredients = new string[4];
        InputIngredients[0] = FirstIngredient;
        InputIngredients[1] = SecondIngredient;
        InputIngredients[2] = ThirdIngredient;
        InputIngredients[3] = FourthIngredient;
        bool IsCheeseburger = CheckExactMatch(InputIngredients, new string[] { "сыр", "кетчуп", "котлета", "огурец" });
        if (IsCheeseburger == true)
        {
            BurgerResult = "чизбургер";
            return;
        }

        bool IsBigMac = CheckExactMatch(InputIngredients, new string[] { "специальный соус", "булочка с кунжутом", "две котлеты", "нет" });
        if (IsBigMac == true)
        {
            BurgerResult = "биг мак";
            return;
        }

        BurgerResult = "неизвестный бургер или неполный набор ингредиентов";
    }

    private bool CheckExactMatch(string[] ProvidedIngredients, string[] RequiredIngredients)
    {
        if (ProvidedIngredients.Length != RequiredIngredients.Length)
        {
            return false;
        }

        bool[] UsedRequiredSlots = new bool[RequiredIngredients.Length];

        for (int i = 0; i < ProvidedIngredients.Length; i++)
        {
            string CurrentProvided = ProvidedIngredients[i].Trim().ToLower();
            bool FoundMatchForCurrent = false;

            for (int j = 0; j < RequiredIngredients.Length; j++)
            {
                string CurrentRequired = RequiredIngredients[j].Trim().ToLower();

                if (UsedRequiredSlots[j] == false && CurrentProvided == CurrentRequired)
                {
                    UsedRequiredSlots[j] = true;
                    FoundMatchForCurrent = true;
                    break;
                }
            }

            if (FoundMatchForCurrent == false)
            {
                return false;
            }
        }

        return true;
    }

}