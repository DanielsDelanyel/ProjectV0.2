using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance;

    [Header("UI")]
    public GameObject inventoryWindow;
    public GameObject tooltipWindow;
    public Transform backpackArea;
    public PlayerMovement playerMovement;

    [Header("Sloty Ekwipunku (Equipment Area)")]
    // --- NOWE POLA DO PRZYPISANIA ---
    public InventorySlot weaponSlot;    // RightHand
    public InventorySlot helmetSlot;    // Head
    public InventorySlot armorSlot;     // Chest
    public InventorySlot legsSlot;      // Legs
    public InventorySlot bootsSlot;     // Boots
    public InventorySlot offhandSlot;   // LeftHand

    [Header("Drag & Drop")]
    public Image dragImage;
    public ItemData draggedItem;

    InventorySlot[] slots;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        slots = backpackArea.GetComponentsInChildren<InventorySlot>();

        if (dragImage != null) dragImage.enabled = false;
        foreach (var slot in slots) slot.ClearSlot();

        inventoryWindow.SetActive(false);
        if (tooltipWindow != null) tooltipWindow.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)) ToggleInventory();

        if (draggedItem != null && dragImage != null)
        {
            dragImage.transform.position = Input.mousePosition;
        }
    }

    // Zmieñ zmienn¹ inventoryWindow na publiczn¹, jeœli by³a prywatna, 
    // aby CharacterWindowUI móg³ sprawdziæ czy jest otwarta!

    public void ToggleInventory() // Upewnij siê, ¿e funkcja jest publiczna
    {
        bool isActive = !inventoryWindow.activeSelf;

        // --- NOWOŒÆ: Jeœli otwieramy plecak -> Zamykamy okno postaci ---
        if (isActive)
        {
            if (CharacterWindowUI.instance != null && CharacterWindowUI.instance.characterPanel.activeSelf)
            {
                CharacterWindowUI.instance.ToggleCharacterWindow();
            }
        }
        // ---------------------------------------------------------------

        inventoryWindow.SetActive(isActive);

        if (!isActive)
        {
            if (tooltipWindow != null) tooltipWindow.SetActive(false);
            if (draggedItem != null)
            {
                Add(draggedItem);
                ClearDraggedItem();
            }
        }

        if (playerMovement != null)
        {
            playerMovement.enabled = !isActive;
            if (isActive) playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    public void OnEquipmentChanged()
    {
        PlayerEquipment playerEq = playerMovement.GetComponent<PlayerEquipment>();

        if (playerEq != null)
        {
            // Pobieramy przedmioty ze slotów (lub null, jeœli slot pusty)
            ItemData w = (weaponSlot != null) ? weaponSlot.item : null;
            ItemData h = (helmetSlot != null) ? helmetSlot.item : null;
            ItemData a = (armorSlot != null) ? armorSlot.item : null;
            ItemData l = (legsSlot != null) ? legsSlot.item : null;
            ItemData b = (bootsSlot != null) ? bootsSlot.item : null;
            ItemData s = (offhandSlot != null) ? offhandSlot.item : null;

            // Wysy³amy komplet do gracza
            playerEq.UpdateEquipment(w, h, a, l, b, s);
        }
    }
    public void UseItem(ItemData item)
    {
        if (item == null) return;

        // 1. Sprawdzamy typ (Consumable)
        if (item.itemType != ItemType.Consumable)
        {
            Debug.Log("Tego nie da siê zjeœæ!");
            // Jeœli nie jadalne -> oddajemy do plecaka
            ClearDraggedItem();
            Add(item);
            return;
        }

        // 2. Efekt dzia³ania (Leczenie)
        if (item.healAmount > 0)
        {
            PlayerStats.instance.Heal(item.healAmount);
            Debug.Log($"U¿yto: {item.itemName}. Uleczono: {item.healAmount}");
        }

        // --- ZMIANA TUTAJ ---
        // Usunêliœmy pêtlê foreach, która szuka³a przedmiotu w plecaku.
        // Przedmiot zosta³ ju¿ wyjêty ze slotu w momencie, gdy wziêliœmy go na myszkê (w InventorySlot.cs).
        // Wiêc jedyne co musimy zrobiæ, to "zniszczyæ" go z myszki.

        // 3. Czyœcimy kursor (przedmiot znika bezpowrotnie - zosta³ zu¿yty)
        ClearDraggedItem();

        // Opcjonalnie: Odtwórz dŸwiêk picia mikstury (kiedyœ dodamy)
    }

    // ... Reszta funkcji (Add, SetDraggedItem, ClearDraggedItem) bez zmian ...
    public bool Add(ItemData item)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].iconDisplay.enabled == false)
            {
                slots[i].AddItem(item);
                return true;
            }
        }
        return false;
    }

    public void SetDraggedItem(ItemData item)
    {
        draggedItem = item;
        dragImage.sprite = item.icon;
        dragImage.preserveAspect = true;
        dragImage.enabled = true;
    }

    public void ClearDraggedItem()
    {
        draggedItem = null;
        dragImage.enabled = false;
    }
    public void ThrowItem(ItemData item)
    {
        if (item == null) return;

        // --- USUNIÊTO: Pêtlê przeszukuj¹c¹ plecak i sprawdzanie slotów wyposa¿enia ---
        // Przedmiot zosta³ ju¿ usuniêty ze slotu w momencie podniesienia go kursorem.
        // Dlatego nie musimy szukaæ go w tablicy 'slots' ani w 'weaponSlot' itp.
        // Unikamy w ten sposób usuniêcia duplikatu przedmiotu, który zosta³ w plecaku.

        // 1. Fizyczne wyrzucenie (Spawn) - To zostaje bez zmian
        if (item.itemPrefab != null && playerMovement != null)
        {
            float kierunek = Mathf.Sign(playerMovement.transform.localScale.x);
            Vector3 spawnPos = playerMovement.transform.position + new Vector3(kierunek * 1.5f, 1f, 0);

            GameObject droppedItem = Instantiate(item.itemPrefab, spawnPos, Quaternion.identity);

            Rigidbody2D rb = droppedItem.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 throwForce = new Vector2(kierunek * 5f, 3f);
                rb.AddForce(throwForce, ForceMode2D.Impulse);
            }
        }
        else
        {
            Debug.LogWarning("Nie mo¿na wyrzuciæ! Brak przypisanego 'Item Prefab' w ItemData: " + item.itemName);
        }

        // 2. Czyœcimy kursor (przedmiot znika z UI myszki)
        ClearDraggedItem();

        // 3. Odœwie¿amy statystyki (na wypadek, gdybyœmy wyrzucali za³o¿ony przedmiot prosto ze slotu zbroi)
        OnEquipmentChanged();
    }
}