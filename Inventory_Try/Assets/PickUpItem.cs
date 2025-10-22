using UnityEngine;
using System.Collections;

public class PickUpItem : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit hitInfo)
    {
        if (hitInfo.gameObject.tag.Equals("Item"))
        {
            //LÖSCHT DAS AUFGENOMMENE GAMEOBJECT
            Destroy(hitInfo.gameObject);
            //HOLT ITEM AUS DEM BLOCK ZWECKS ITEMTYPS
            InventoryItem item = hitInfo.gameObject.GetComponent<BlockBehaviour>().item;
            //WIEVIELE ITEMS BEINHALTET DER AUFGENOMMENE BLOCK
            int itemsAnzahl = hitInfo.gameObject.GetComponent<BlockBehaviour>().itemsAnzahl;
            //FÜGT DAS NEUE ITEM ZUM INVENTAR HINZU
            GameObject.FindGameObjectWithTag("invMan").GetComponent<InventoryM>().addItemsToInv(new InventoryItem(item.itemTyp, itemsAnzahl));

            Debug.Log("x" + itemsAnzahl + " " + item.itemName + " wurde aufgenommen !");
        }
    }
}
