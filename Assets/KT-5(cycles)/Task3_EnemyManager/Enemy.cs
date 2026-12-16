using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private string EnemyName = "Scout";
    [SerializeField] private float Health = 100f;
    [SerializeField] private int Level = 1;
    [SerializeField] private TMP_Text NameText;
    [SerializeField] private TMP_Text HealthText;
    [SerializeField] private TMP_Text LevelText;

    public string NameValue => EnemyName;
    public float HealthValue => Health;
    public int LevelValue => Level;

    private void Awake()
    {
        RefreshVisuals();
    }

    public void SetStats(string newName, float newHealth, int newLevel)//задает новые параметры, обновляет текст
    {
        EnemyName = newName;
        Health = newHealth;
        Level = newLevel;
        RefreshVisuals();
    }

    public void SetVisible(bool isVisible)//видимость юнита на сцене(актив/неактив)
    {
        gameObject.SetActive(isVisible);
    }
    public void RefreshVisuals()//обновялет текст  на канвас внутри юнита
    {
        if (NameText != null)
        {
            NameText.text = $"Name: {EnemyName}";
        }

        if (HealthText != null)
        {
            HealthText.text = $"HP: {Health:0.#}";
        }

        if (LevelText != null)
        {
            LevelText.text = $"Lv: {Level}";
        }
    }
}