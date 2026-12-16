using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyChanger : MonoBehaviour
{
    [SerializeField] private TMP_InputField ValueInputField;
    [SerializeField] private Button FilterByHealthButton;
    [SerializeField] private Button FilterByLevelButton;
    [SerializeField] private Button ResetAllButton;
    [SerializeField] private Button PromoteMatchingToBossButton;

    private Enemy[] SceneEnemies;

    private void Start()
    {
        SceneEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        BindButtons();
    }

    private void BindButtons()
    {
            FilterByHealthButton.onClick.AddListener(FilterByHealthGreaterThan);
            FilterByLevelButton.onClick.AddListener(FilterByExactLevel);
            ResetAllButton.onClick.AddListener(ResetAllEnemies);
            PromoteMatchingToBossButton.onClick.AddListener(PromoteMatchingNamesToBoss);
    }
    public void FilterByHealthGreaterThan()//конпка-1
    {
        if (!TryParseFloat(out float minHealth))
        {
            return;
        }

        for (int i = 0; i < SceneEnemies.Length; i++)
        {
            bool shouldShow = SceneEnemies[i].HealthValue > minHealth;
            SceneEnemies[i].SetVisible(shouldShow);
        }
    }
    public void FilterByExactLevel()//кнопка-2
    {
        if (!TryParseInt(out int targetLevel))
        {
            return;
        }

        for (int i = 0; i < SceneEnemies.Length; i++)
        {
            bool shouldShow = SceneEnemies[i].LevelValue == targetLevel;
            SceneEnemies[i].SetVisible(shouldShow);
        }
    }
    public void ResetAllEnemies()//кнопка-3
    {
        for (int i = 0; i < SceneEnemies.Length; i++)
        {
            SceneEnemies[i].SetVisible(true);
            SceneEnemies[i].RefreshVisuals();
        }
    }
    public void PromoteMatchingNamesToBoss()//кнопка4
    {
        string targetName = GetInputText();
        if (string.IsNullOrWhiteSpace(targetName))
        {
            return;
        }
        for (int i = 0; i < SceneEnemies.Length; i++)
        {
            if (SceneEnemies[i].NameValue == targetName)
            {
                float upgradedHealth = SceneEnemies[i].HealthValue * 3f;
                int upgradedLevel = SceneEnemies[i].LevelValue + 1;
                SceneEnemies[i].SetStats("Boss", upgradedHealth, upgradedLevel);
            }
        }
    }
    private string GetInputText()
    {
        return ValueInputField != null ? ValueInputField.text.Trim() : string.Empty;
    }
    private bool TryParseFloat(out float result)
    {
        return float.TryParse(GetInputText(), out result);
    }
    private bool TryParseInt(out int result)
    {
        return int.TryParse(GetInputText(), out result);
    }
}