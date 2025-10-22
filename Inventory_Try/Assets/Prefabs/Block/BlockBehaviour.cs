using UnityEngine;
using System.Collections;

public class BlockBehaviour : MonoBehaviour
{
    //WENN WAHR IST DER BLOCK PLATZIERT WENN NICHT IST ER LOOT
    public bool isPlaced = false;
    //DEFINIERT DAS ITEM UND DEN ITEMTYP
    public InventoryItem item;

    //SAGT AUS WIEVIELE ITEMS VON DIESEM TYP IN DIESEM BLOCK SIND
    public int itemsAnzahl = 0;

    //SAGT AUS WANN DAS WEGGEWORFENE/FALLENGELASSENE ITEM VERSCHWINDET UND SICH SELBST LÖSCHT
    private int secondsToDisapear = 60;

    //ZERSTÖRT DAS GAMEOBJEKT NACH EINER BESTIMMTEN ZEIT 
    public IEnumerator DisapearDelay()
    {
        yield return new WaitForSeconds(secondsToDisapear);
        Destroy(gameObject);
    }

    void Start()
    {
        //STARTET DEN TIMER DER DAS GAMEOBJEKT LÖSCHT WENN ER ABGELAUFEN IST
        StartCoroutine("DisapearDelay");
        if (isPlaced)
        {
            //SETZT DIE GRÖßE DES BLOCKS
            transform.FindChild("Block").localScale = new Vector3(1f, 1f, 1f);
            //SETZT DAS VERHALTEN DES RIGIDBODYS
            rigidbody.useGravity = true;
            //SETZT DAS VERHALTEN DES ANIMATORS
            gameObject.GetComponent<Animator>().enabled = false;
        }
        else
        {
            //SETZT DIE GRÖßE DES BLOCKS
            transform.FindChild("Block").localScale = new Vector3(0.5f, 0.5f, 0.5f);
            //SETZT DAS VERHALTEN DES RIGIDBODYS
            rigidbody.useGravity = true;
            //SETZT DAS VERHALTEN DES ANIMATORS
            gameObject.GetComponent<Animator>().enabled = true;
        }
    }

    void OnCollisionStay(Collision colInfo)
    {
        if (!isPlaced && colInfo.gameObject.name.Equals("MainTerrain"))
        {
            Debug.Log(gameObject.name + " berührt den Boden !");
            //WENN DAS OBJEKT DEN BODEN BERÜHRT SOLL ES KEINE WEITERE GRAVITATION MEHR GEBEN
            rigidbody.useGravity = false;
        }
    }

    void OnCollisionExit(Collision colInfo)
    {
        if (!isPlaced && colInfo.gameObject.name.Equals("MainTerrain"))
        {
            Debug.Log(gameObject.name + " berührt den Boden nichtmehr !");
            //WENN DAS OBJEKT DEN BODEN NICHT BERÜHRT SOLL ES ZU BODEN FALLEN
            rigidbody.useGravity = true;
        }
    }

    void OnCollision(Collision colInfo)
    {
        if (!isPlaced && colInfo.gameObject.tag.Equals("Player"))
        {
            
        }
    }
}
