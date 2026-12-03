using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelItemUI : MonoBehaviour
{
    [Header("States")]
    [SerializeField] private GameObject UnlockedRoot;
    [SerializeField] private GameObject LockedRoot;
    [Header("Unlocked Level")]
    [SerializeField] private Button LevelButton;
    [SerializeField] private TMP_Text LevelNumberText;
    [SerializeField] private List<Image> ActiveStars = new();
    private int LevelNumber;
    private Action<int> OnLevelClicked;
    private void Awake()
    {
        LevelButton.onClick.AddListener(HandleClick);
    }
    public void Setup(int levelNumber, bool isUnlocked, int starsCount)
    {
        LevelNumber = levelNumber;
        UnlockedRoot.SetActive(isUnlocked);
        LockedRoot.SetActive(!isUnlocked);
        if (!isUnlocked)
        {
            LevelButton.interactable = false;
            return;
        }

        LevelButton.interactable = true;
        LevelNumberText.text = LevelNumber.ToString();
        int stars = Mathf.Clamp(starsCount, 0, ActiveStars.Count);
        for (int i = 0; i < ActiveStars.Count; i++)
        {
            ActiveStars[i].enabled = i < stars;
        }
    }
    private void HandleClick()
    {
        OnLevelClicked?.Invoke(LevelNumber);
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