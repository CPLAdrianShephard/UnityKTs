using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilityController : MonoBehaviour
{
    [Header("Target")]
    public Renderer TargetRenderer;
    [Header("Ability 1 - Color Flash")]
    public Button FirstAbilityButton;
    public TMP_Text FirstAbilityLabel;
    public float FirstCooldown = 3f;
    public Color FirstColor = Color.red;
    [Header("Ability 2 - Scale Pulse")]
    public Button SecondAbilityButton;
    public TMP_Text SecondAbilityLabel;
    public float SecondCooldown = 5f;
    public float SecondScaleMultiplier = 1.4f;
    [Header("Ability 3 - Lift")]
    public Button ThirdAbilityButton;
    public TMP_Text ThirdAbilityLabel;
    public float ThirdCooldown = 8f;
    public float ThirdLiftHeight = 1.5f;
    private bool _isFirstOnCooldown;
    private bool _isSecondOnCooldown;
    private bool _isThirdOnCooldown;
    private Vector3 _baseScale;
    private Vector3 _basePosition;
    private Color _baseColor;

    private void Awake()
    {
        if (TargetRenderer != null)
        {
            _baseColor = TargetRenderer.material.color;
            _baseScale = TargetRenderer.transform.localScale;
            _basePosition = TargetRenderer.transform.position;
        }
    }
    private void Start()
    {
        if (FirstAbilityButton != null)
        {
            FirstAbilityButton.onClick.AddListener(UseFirstAbility);
        }

        if (SecondAbilityButton != null)
        {
            SecondAbilityButton.onClick.AddListener(UseSecondAbility);
        }

        if (ThirdAbilityButton != null)
        {
            ThirdAbilityButton.onClick.AddListener(UseThirdAbility);
        }

        ResetLabels();
    }
    public void UseFirstAbility()
    {
        if (_isFirstOnCooldown)
        {
            return;
        }
        StartCoroutine(FirstCooldownRoutine());
    }

    public void UseSecondAbility()
    {
        if (_isSecondOnCooldown)
        {
            return;
        }
        StartCoroutine(SecondCooldownRoutine());
    }

    public void UseThirdAbility()
    {
        if (_isThirdOnCooldown)
        {
            return;
        }
        StartCoroutine(ThirdCooldownRoutine());
    }

    private IEnumerator FirstCooldownRoutine()
    {
        _isFirstOnCooldown = true;
        FirstAbilityButton.interactable = false;

        if (TargetRenderer != null)
        {
            TargetRenderer.material.color = FirstColor;
        }

        yield return new WaitForSeconds(0.5f);

        if (TargetRenderer != null)
        {
            TargetRenderer.material.color = _baseColor;
        }

        float remaining = FirstCooldown - 0.5f;
        while (remaining > 0f)
        {
            if (FirstAbilityLabel != null)
            {
                FirstAbilityLabel.text = $"Ability 1 ({remaining:0.0}s)";
            }

            remaining -= Time.deltaTime;
            yield return null;
        }

        _isFirstOnCooldown = false;
        FirstAbilityButton.interactable = true;
        if (FirstAbilityLabel != null)
        {
            FirstAbilityLabel.text = "Ability 1";
        }
    }
    private IEnumerator SecondCooldownRoutine()
    {
        _isSecondOnCooldown = true;
        SecondAbilityButton.interactable = false;
        if (TargetRenderer != null)
        {
            TargetRenderer.transform.localScale = _baseScale * SecondScaleMultiplier;
            yield return new WaitForSeconds(0.6f);
            TargetRenderer.transform.localScale = _baseScale;
        }

        float remaining = Mathf.Max(0f, SecondCooldown - 0.6f);
        while (remaining > 0f)
        {
            if (SecondAbilityLabel != null)
            {
                SecondAbilityLabel.text = $"Ability 2 ({remaining:0.0}s)";
            }

            remaining -= Time.deltaTime;
            yield return null;
        }

        _isSecondOnCooldown = false;
        SecondAbilityButton.interactable = true;

        if (SecondAbilityLabel != null)
        {
            SecondAbilityLabel.text = "Ability 2";
        }
    }

    private IEnumerator ThirdCooldownRoutine()
    {
        _isThirdOnCooldown = true;
        ThirdAbilityButton.interactable = false;

        if (TargetRenderer != null)
        {
            TargetRenderer.transform.position = _basePosition + Vector3.up * ThirdLiftHeight;
            yield return new WaitForSeconds(0.8f);
            TargetRenderer.transform.position = _basePosition;
        }

        float remaining = Mathf.Max(0f, ThirdCooldown - 0.8f);
        while (remaining > 0f)
        {
            if (ThirdAbilityLabel != null)
            {
                ThirdAbilityLabel.text = $"Ability 3 ({remaining:0.0}s)";
            }

            remaining -= Time.deltaTime;
            yield return null;
        }
        _isThirdOnCooldown = false;
        ThirdAbilityButton.interactable = true;

        if (ThirdAbilityLabel != null)
        {
            ThirdAbilityLabel.text = "Ability 3";
        }
    }
    private void ResetLabels()
    {
        if (FirstAbilityLabel != null)
        {
            FirstAbilityLabel.text = "Ability 1";
        }

        if (SecondAbilityLabel != null)
        {
            SecondAbilityLabel.text = "Ability 2";
        }

        if (ThirdAbilityLabel != null)
        {
            ThirdAbilityLabel.text = "Ability 3";
        }
    }
}