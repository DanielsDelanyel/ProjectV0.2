using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterWindowUI : MonoBehaviour
{
    public static CharacterWindowUI instance;

    [Header("G³ówne Elementy")]
    public GameObject characterPanel;
    public PlayerMovement playerMovement;

    [Header("Wizualizacja Nowa")]
    public Image avatarImage;
    public TextMeshProUGUI levelText;

    // --- NOWOŒÆ: Wyœwietlanie punktów ---
    public TextMeshProUGUI pointsText; // Napis "PKT: 3"
    // ------------------------------------

    [Header("Przyciski Rozdawania (Plusy)")]
    // --- NOWOŒÆ: Przyciski ---
    public Button strBtn;
    public Button witBtn;
    public Button intBtn;
    public Button zrBtn;
    // --------------------------

    [Header("Statystyki Tekstowe")]
    public TextMeshProUGUI strText;
    public TextMeshProUGUI witText;
    public TextMeshProUGUI intText;
    public TextMeshProUGUI zrText;

    public TextMeshProUGUI hpText;
    public TextMeshProUGUI dmgText;
    public TextMeshProUGUI defText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        characterPanel.SetActive(false);
        PlayerStats.instance.onStatsChangedCallback += UpdateUI;

        // Wa¿ne: Przypisujemy funkcje do przycisków kodem (¿eby nie klikaæ w Inspectorze)
        // Mo¿esz to te¿ zrobiæ rêcznie w Unity (OnClick), ale kodem jest bezpieczniej.
        if (strBtn) strBtn.onClick.AddListener(() => AddStat("STR"));
        if (witBtn) witBtn.onClick.AddListener(() => AddStat("WIT"));
        if (intBtn) intBtn.onClick.AddListener(() => AddStat("INT"));
        if (zrBtn) zrBtn.onClick.AddListener(() => AddStat("ZR"));

        UpdateUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            ToggleCharacterWindow();
        }
    }

    public void ToggleCharacterWindow()
    {
        bool isActive = !characterPanel.activeSelf;

        if (isActive)
        {
            if (InventoryUI.instance != null && InventoryUI.instance.inventoryWindow.activeSelf)
            {
                InventoryUI.instance.ToggleInventory();
            }
        }

        characterPanel.SetActive(isActive);

        if (playerMovement != null)
        {
            playerMovement.enabled = !isActive;
            if (isActive)
            {
                Rigidbody2D rb = playerMovement.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }
        }
    }

    // Funkcja wywo³ywana przez przyciski
    void AddStat(string type)
    {
        PlayerStats.instance.IncreaseAttribute(type);
        // UI samo siê odœwie¿y, bo w IncreaseAttribute jest RecalculateStats, 
        // które wywo³uje onStatsChangedCallback -> UpdateUI
    }

    void UpdateUI()
    {
        PlayerStats stats = PlayerStats.instance;

        if (levelText != null) levelText.text = "Poziom " + stats.level.ToString();

        // --- Aktualizacja Punktów ---
        if (pointsText != null)
            pointsText.text = "PKT: " + stats.attributePoints.ToString();

        // --- Obs³uga Przycisków (Aktywne/Szare) ---
        bool canSpend = stats.attributePoints > 0;

        UpdateButtonState(strBtn, canSpend);
        UpdateButtonState(witBtn, canSpend);
        UpdateButtonState(intBtn, canSpend);
        UpdateButtonState(zrBtn, canSpend);

        // --- Statystyki ---
        strText.text = FormatAttribute(stats.baseSTR, stats.equipSTR);
        witText.text = FormatAttribute(stats.baseWIT, stats.equipWIT);
        intText.text = FormatAttribute(stats.baseINT, stats.equipINT);
        zrText.text = FormatAttribute(stats.baseZR, stats.equipZR);

        hpText.text = $"P¯: {stats.maxHealth}";
        dmgText.text = $"Atak: {stats.totalDamage}";
        defText.text = $"Obrona: {stats.defense}";
    }

    void UpdateButtonState(Button btn, bool active)
    {
        if (btn == null) return;

        // To sprawia, ¿e przycisk nie da siê klikn¹æ
        btn.interactable = active;

        // Opcjonalnie: Zmiana koloru na szary (jeœli Unity samo tego nie zrobi wystarczaj¹co mocno)
        Image btnImg = btn.GetComponent<Image>();
        if (btnImg != null)
        {
            // Jeœli aktywny -> Bia³y (oryginalny kolor grafiki)
            // Jeœli nieaktywny -> Szary i pó³przezroczysty
            btnImg.color = active ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.5f);
        }
    }

    string FormatAttribute(int baseVal, int bonusVal)
    {
        string bonusText = "";
        if (bonusVal > 0) bonusText = $"<color=green>(+{bonusVal})</color>";
        else if (bonusVal < 0) bonusText = $"<color=red>({bonusVal})</color>";
        else bonusText = $"<color=grey>(+0)</color>";

        return $"{baseVal} {bonusText}";
    }
}