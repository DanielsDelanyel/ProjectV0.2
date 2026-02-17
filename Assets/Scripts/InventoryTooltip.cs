using UnityEngine;
using UnityEngine.UI; // Potrzebne do Image
using TMPro;

public class InventoryTooltip : MonoBehaviour
{
    public static InventoryTooltip instance;

    [Header("Komponenty UI")]
    public TextMeshProUGUI headerField;   // Nazwa
    public TextMeshProUGUI contentField;  // Opis
    public TextMeshProUGUI rarityField;   // Tekst rzadkoœci (np. "Epicki")

    // --- NOWOŒÆ: Obrazek na ikonê rzadkoœci ---
    public Image rarityIconImage;
    // -----------------------------------------

    [Header("Grafiki Rzadkoœci (Przypisz swoje ikonki)")]
    // --- NOWOŒÆ: Miejsca na Twoje sprite'y ---
    public Sprite commonIcon;
    public Sprite rareIcon;
    public Sprite epicIcon;
    public Sprite legendaryIcon;
    // ----------------------------------------

    [Header("Ustawienia")]
    public float offsetX = 15f;
    public float offsetY = -15f;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Na starcie wy³¹czamy tooltip i ikonkê
        if (rarityIconImage != null) rarityIconImage.enabled = false;
        gameObject.SetActive(false);
    }

    void Update()
    {
        transform.position = Input.mousePosition + new Vector3(offsetX, offsetY, 0);
    }

    public void ShowTooltip(ItemData item)
    {
        // Ustawiamy teksty
        headerField.text = item.itemName;
        contentField.text = item.description;

        if (rarityField != null)
        {
            rarityField.text = GetRarityName(item.rarity);
            rarityField.color = GetRarityColor(item.rarity);
        }

        // --- NOWOŒÆ: Ustawiamy ikonê rzadkoœci ---
        if (rarityIconImage != null)
        {
            // Pobieramy odpowiedni obrazek
            Sprite iconToShow = GetRaritySprite(item.rarity);

            if (iconToShow != null)
            {
                // Jeœli mamy grafikê, przypisujemy j¹ i w³¹czamy obrazek
                rarityIconImage.sprite = iconToShow;
                rarityIconImage.enabled = true;
            }
            else
            {
                // Jeœli nie przypisa³eœ grafiki dla tej rzadkoœci, ukrywamy obrazek
                rarityIconImage.enabled = false;
            }
        }
        // -----------------------------------------

        gameObject.SetActive(true);
    }

    public void HideTooltip()
    {
        gameObject.SetActive(false);
        // Wy³¹czamy ikonkê przy chowaniu
        if (rarityIconImage != null) rarityIconImage.enabled = false;
    }

    // Pomocnicza funkcja do nazw
    string GetRarityName(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Common: return "Pospolity";
            case ItemRarity.Rare: return "Rzadki";
            case ItemRarity.Epic: return "Epicki";
            case ItemRarity.Legendary: return "Legendarny";
            default: return "";
        }
    }

    // Pomocnicza funkcja do kolorów
    Color GetRarityColor(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Common: return Color.white;
            case ItemRarity.Rare: return Color.cyan;
            case ItemRarity.Epic: return new Color(0.6f, 0f, 1f); // Fioletowy
            case ItemRarity.Legendary: return Color.yellow;
            default: return Color.white;
        }
    }

    // --- NOWOŒÆ: Pomocnicza funkcja do grafik ---
    Sprite GetRaritySprite(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Common: return commonIcon;
            case ItemRarity.Rare: return rareIcon;
            case ItemRarity.Epic: return epicIcon;
            case ItemRarity.Legendary: return legendaryIcon;
            default: return null;
        }
    }
}