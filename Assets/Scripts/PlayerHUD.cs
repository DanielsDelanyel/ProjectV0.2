using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("Paski Górne")]
    public Slider healthSlider;
    public Slider manaSlider;
    public Slider staminaSlider;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI staminaText;

    // --- NOWOŒÆ: Pasek EXP ---
    [Header("Pasek Doœwiadczenia (Dó³)")]
    public Slider expSlider;
    public TextMeshProUGUI expText;
    // -------------------------

    [Header("Awatar Postaci")]
    public Image faceImage;
    public Sprite faceHappy;
    public Sprite faceNeutral;
    public Sprite faceSad;

    void Start()
    {
        // Subskrybujemy oba eventy
        PlayerStats.instance.onHealthChangedCallback += UpdateHealthUI;
        PlayerStats.instance.onStatsChangedCallback += UpdateStatsUI; // <-- Tu podpinamy EXP

        InitHUD();
    }

    void Update()
    {
        UpdateStaminaUI();
    }

    void InitHUD()
    {
        UpdateHealthUI();
        UpdateStaminaUI();
        UpdateStatsUI(); // <-- Pierwsze odœwie¿enie expa
    }

    // Wywo³ywane przy zmianie HP
    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = PlayerStats.instance.maxHealth;
            healthSlider.value = PlayerStats.instance.currentHealth;
        }

        if (healthText != null)
            healthText.text = $"{PlayerStats.instance.currentHealth} / {PlayerStats.instance.maxHealth}";

        UpdateFace();
    }

    // Wywo³ywane co klatkê (p³ynna stamina)
    void UpdateStaminaUI()
    {
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = PlayerStats.instance.maxStamina;
            staminaSlider.value = PlayerStats.instance.currentStamina;
        }
        if (staminaText != null)
        {
            staminaText.text = $"{(int)PlayerStats.instance.currentStamina} / {(int)PlayerStats.instance.maxStamina}";
        }
    }

    // Wywo³ywane przy zmianie STATYSTYK (Ekwipunek lub EXP)
    void UpdateStatsUI()
    {
        // --- Obs³uga EXP ---
        if (expSlider != null)
        {
            expSlider.maxValue = PlayerStats.instance.expToNextLevel;
            expSlider.value = PlayerStats.instance.currentExp;
        }

        if (expText != null)
        {
            expText.text = $"EXP: {PlayerStats.instance.currentExp} / {PlayerStats.instance.expToNextLevel}";
        }
    }

    void UpdateFace()
    {
        if (faceImage == null) return;
        float maxHP = PlayerStats.instance.maxHealth <= 0 ? 1 : PlayerStats.instance.maxHealth;
        float percent = (float)PlayerStats.instance.currentHealth / maxHP;

        if (percent > 0.66f && faceHappy != null) faceImage.sprite = faceHappy;
        else if (percent > 0.33f && faceNeutral != null) faceImage.sprite = faceNeutral;
        else if (faceSad != null) faceImage.sprite = faceSad;
    }
}