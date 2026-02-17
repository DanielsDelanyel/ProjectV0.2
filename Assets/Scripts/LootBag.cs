using UnityEngine;
using System.Collections.Generic;

public class LootBag : MonoBehaviour
{
    // Klasa pomocnicza, ¿eby ³adnie widzieæ listê w Unity
    [System.Serializable]
    public class LootItem
    {
        public ItemData item;
        [Range(0, 100)] public int dropChance; // Szansa w % (0-100)
    }

    public List<LootItem> lootTable = new List<LootItem>();

    // Funkcja wywo³ywana przy œmierci wroga
    public void InstantiateLoot(Vector3 spawnPosition)
    {
        foreach (LootItem loot in lootTable)
        {
            // Losujemy liczbê od 1 do 100
            int roll = Random.Range(1, 101);

            if (roll <= loot.dropChance)
            {
                SpawnItem(loot.item, spawnPosition);
            }
        }
    }

    void SpawnItem(ItemData item, Vector3 spawnPos)
    {
        if (item != null && item.itemPrefab != null)
        {
            // Tworzymy przedmiot
            GameObject droppedItem = Instantiate(item.itemPrefab, spawnPos, Quaternion.identity);

            // Dodajemy mu ma³y podskok (animacja wyrzutu)
            Rigidbody2D rb = droppedItem.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float dropForce = 5f;
                // Losowy kierunek w górê
                Vector2 dropDirection = new Vector2(Random.Range(-1f, 1f), 1f);
                rb.AddForce(dropDirection * dropForce, ForceMode2D.Impulse);
            }

            Debug.Log($"Wypad³ przedmiot: {item.itemName}!");
        }
        else
        {
            Debug.LogWarning("Przedmiot nie ma przypisanego Prefaba! Nie mo¿na go upuœciæ na ziemiê.");
        }
    }
}