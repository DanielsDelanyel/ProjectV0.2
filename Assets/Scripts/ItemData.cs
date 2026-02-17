using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Ekwipunek/Przedmiot")]
public class ItemData : ScriptableObject
{
    public string itemName = "Nowy Przedmiot";
    public Sprite icon;
    [TextArea] public string description = "Opis przedmiotu...";

    public ItemType itemType;

    // --- NOWOŒÆ: RZADKOŒÆ ---
    public ItemRarity rarity;
    // ------------------------

    [Header("Konsumpcja")]
    public int healAmount = 0;

    [Header("Bonusy do Statystyk")]
    public int damageBonus = 0;
    public int armorBonus = 0;
    public int strengthBonus = 0;
    public int vitalityBonus = 0;
    public int agilityBonus = 0;
    public int intellegenceBonus = 0;

    [Header("Logika Gry")]
    public GameObject itemPrefab;
}

public enum ItemType
{
    General,
    Consumable,
    Weapon,
    Second_Hand,
    Helmet,
    Armor,
    Legs,
    Boots
}

// --- NOWY ENUM ---
public enum ItemRarity
{
    Common,     // Pospolity
    Rare,       // Rzadki
    Epic,       // Epicki
    Legendary   // Legendarny
}