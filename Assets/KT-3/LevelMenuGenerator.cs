using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct LevelStarConfig
{
    public int LevelNumber;
    public bool UseManualStars;
    [Range(0, 3)] public int ManualStars;
}

public class LevelMenuGenerator : MonoBehaviour
{
    [Header("Screen Navigation")]
    [SerializeField] private Button PlayButton;
    [SerializeField] private GameObject LevelSelectPanel;
    [SerializeField] private Button BackButton;
    [Header("Level Generation")]
    [SerializeField] private LevelItemUI LevelPrefab;
    [SerializeField] private RectTransform LevelsContainer;
    [SerializeField] private int TotalLevels = 20;
    [SerializeField] private int FirstLockedLevel = 16;
    [Header("Stars Settings")]
    [SerializeField] private List<LevelStarConfig> LevelConfigs = new();
    private readonly List<LevelItemUI> SpawnedLevels = new();

    private void Awake()
    {
        PlayButton.onClick.AddListener(OpenMenu);
        BackButton.onClick.AddListener(CloseMenu);

        SetMenuOpen(false);
    }
    public void OpenMenu()
    {
        GenerateLevels();
        SetMenuOpen(true);
    }

    public void CloseMenu()
    {
        SetMenuOpen(false);
    }

    private void SetMenuOpen(bool isOpen)
    {
        PlayButton.gameObject.SetActive(!isOpen);
        LevelSelectPanel.SetActive(isOpen);
    }
    public void GenerateLevels()
    {
        ClearLevels();

        for (int i = 0; i < TotalLevels; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = levelNumber < FirstLockedLevel;
            int starsCount = isUnlocked ? GetStarsForLevel(levelNumber) : 0;

            LevelItemUI item = Instantiate(LevelPrefab, LevelsContainer);
            item.name = $"Level_{levelNumber}";
            item.Setup(levelNumber, isUnlocked, starsCount);
            SpawnedLevels.Add(item);
        }
    }
    private int GetStarsForLevel(int levelNumber)
    {
        for (int i = 0; i < LevelConfigs.Count; i++)
        {
            if (LevelConfigs[i].LevelNumber == levelNumber && LevelConfigs[i].UseManualStars)
            {
                return Mathf.Clamp(LevelConfigs[i].ManualStars, 0, 3);
            }
        }

        return UnityEngine.Random.Range(0, 4);
    }

    private void ClearLevels()
    {
        for (int i = 0; i < SpawnedLevels.Count; i++)
        {
            Destroy(SpawnedLevels[i].gameObject);
        }
        SpawnedLevels.Clear();
    }
    [ContextMenu("Sort Level Configs")]
    public void SortLevelConfigs()
    {
        LevelConfigs.Sort((a, b) => a.LevelNumber.CompareTo(b.LevelNumber));
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}