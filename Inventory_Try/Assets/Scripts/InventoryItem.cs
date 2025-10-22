using UnityEngine;
using System.Collections;

public class InventoryItem 
{
    public string itemName;
    public int itemAnzahl;
    public ItemType itemTyp;

    public InventoryItem(ItemType itemTyp, int itemAnzahl)
    {
        this.itemTyp = itemTyp;
        this.itemAnzahl = itemAnzahl;
    }
}
