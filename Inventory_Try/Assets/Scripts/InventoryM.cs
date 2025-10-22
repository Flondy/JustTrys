using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class InventoryM : MonoBehaviour
{

    public GameObject itemContainerPref;
    public GameObject blockItemPref;

    public List<InventoryItem> itemsList;
    public List<GameObject> containerList;

    public bool inventoryShown = false;

    public GameObject noItemsText;
    public GameObject scrollableContentImage;

    public GameObject playerController;
    public GameObject camOnPlayerController;

    public GameObject inventar;

    float itemConAbstand = 10f;
    public float itemConAbstandX = 10f;

    public Texture woodText;
    public Texture stoneText;
    public Texture metalText;

    private Sprite woodSprite;
    private Sprite stoneSprite;
    private Sprite metalSprite;

    //GIBT AN WIE STARK DAS ITEM WEGGEWORFEN WERDEN SOLL
    public float throwForce = 500f;
    //VARIABLE DIE DEN ABSTAND VOM INSTANZIIERTEN OBJEKT ZUM PLAYER FESTLEGT AUF DER Z ACHSE FESTLEGT
    public float distFromCam = 5f;

    // Use this for initialization
    void Start()
    {
        //WANDELT DIE TEXTUREN IN SPRITES UM
        woodSprite = Sprite.Create((Texture2D)woodText, new Rect(0, 0, woodText.width, woodText.height), new Vector2(0.5f, 0.5f));
        stoneSprite = Sprite.Create((Texture2D)stoneText, new Rect(0, 0, stoneText.width, stoneText.height), new Vector2(0.5f, 0.5f));
        metalSprite = Sprite.Create((Texture2D)metalText, new Rect(0, 0, stoneText.width, stoneText.height), new Vector2(0.5f, 0.5f));

        //ERSTELLT DIE NEUEN LIST OBJEKTE UND WEIST SIE ZU
        itemsList = new List<InventoryItem>();
        containerList = new List<GameObject>();

        //FÜGT NEUE ITEMS ZUM INVENTAR HINZU
        addItemsToInv(new InventoryItem(ItemType.STONE, 5));
        addItemsToInv(new InventoryItem(ItemType.WOOD, 10));
        addItemsToInv(new InventoryItem(ItemType.STONE, 5));
        addItemsToInv(new InventoryItem(ItemType.METAL, 20));
    }

    void Update()
    {
        inventarUpdateLogic();
    }

    public void inventarUpdateLogic()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            openCloseInven();
        }
    }

    public void setLookAroundAble(bool wert)
    {
        playerController.GetComponent<MouseLook>().enabled = wert;
        camOnPlayerController.GetComponent<MouseLook>().enabled = wert;
    }

    public bool isInventarEmpty()
    {
        if (itemsList.Count <= 0)
        {
            noItemsText.SetActive(true);
            return true;
        }
        else
        {
            noItemsText.SetActive(false);
            return false;
        }
    }

    public void addItemsToInv(InventoryItem item)
    {
        //SETZT DIE NAMEN DER ITEMS IM OBJEKT
        item.itemName = getRightItemName(item.itemTyp);
        //WENN ITEM MIT SELBIGEM TYP SCHON VORHANDEN DANN ERHÖHE NUR DIE ANZAHL
        if (listContainsSameType(item.itemTyp))
        {
            InventoryItem itemWithSameType = getItemOfType(item.itemTyp);
            itemWithSameType.itemAnzahl += item.itemAnzahl;
        }
        //WENN NICHT FÜGE NEUEN CONTAINER ZUR INVENTARLISTE HINZU
        else
        {
            itemsList.Add(item);
        }
    }

    void openCloseInven()
    {
        if (inventoryShown)
        {
            //SPIELT ANIMATION DIE DAS INVENTORY VERBIRGT
            inventar.GetComponent<Animator>().Play("SwipeInvPanelOut");
            //SETZT DIE MAUSSTEUERUNG WIEDER AUF ERLAUBT
            setLookAroundAble(true);
        }
        else
        {
            //INSTANZIERT DIE CONTAINER UND SAMMELT ALLE IN EINER LIST
            setContainers();
            //SPIELT ANIMATION DIE DAS INVENTORY ZEIGT
            inventar.GetComponent<Animator>().Play("SwipeInvPanelIn");
            //SETZT DIE MAUSSTEUERUNG VORÜBERGEHEND AUF NICHT ERLAUBT
            setLookAroundAble(false);
        }

        //SETZT DIE BOOLEN AUF DEN WERT DER SIE NICHT ENTHÄLT
        inventoryShown = !inventoryShown;
    }

    public void setContainers()
    {
        //LÖSCHT VORHERIGE INSTANZIERTE OBJEKTE UND EINTRÄGE IN DER LIST
        deleteStuff();

        //WENN INVENTAR NICHT LEER IST ...
        if (!isInventarEmpty())
        {
            //AKTUALISIERT DIE LISTE 
            foreach (InventoryItem item in itemsList)
            {
                InventoryItem itemVar = item;

                //INSTANZIERT DEN NEUEN CONTAINER (DAS PANELPREFAB)
                GameObject container = (GameObject)Instantiate(itemContainerPref);
                //FÜGT DAS NEUE PANEL ZUR CONTAINERLIST HINZU
                containerList.Add(container);
                //GIBT DEM INSTANZIERTEN CONTAINERS DEN NAMEN 
                container.name = item.itemName;
                //SETZT ALS PARENT DES CONTAINERS DAS CONTENTIMAGE
                container.transform.SetParent(scrollableContentImage.transform, false);
                //MOFIFIZIERT DEN CONTAINER PASSEND
                modifyGos(itemVar, container);

                //WENN DER CONTAINER DER ERSTE IN DER LIST IST DANN SETZE POSITION ABHÄNGIG VOM CONTENTIMAGE
                if (containerList[0].Equals(containerList[containerList.IndexOf(container)]))
                {
                    float yVal = scrollableContentImage.GetComponent<RectTransform>().position.y + (scrollableContentImage.GetComponent<RectTransform>().rect.height / 2) - (container.GetComponent<RectTransform>().rect.height / 2) - itemConAbstand;
                    container.GetComponent<RectTransform>().position = new Vector3(scrollableContentImage.GetComponent<RectTransform>().position.x + itemConAbstandX, yVal, scrollableContentImage.GetComponent<RectTransform>().position.z);
                }
                //WENN NICHT DANN SETZE POSITION ABHÄNGIG VOM VORHERIGEN ELEMENT IN DER LIST
                else
                {
                    float yVal = containerList[containerList.IndexOf(container) - 1].GetComponent<RectTransform>().position.y - (containerList[containerList.IndexOf(container) - 1].GetComponent<RectTransform>().rect.height) - itemConAbstand;
                    container.GetComponent<RectTransform>().position = new Vector3(scrollableContentImage.GetComponent<RectTransform>().position.x + itemConAbstandX, yVal, containerList[containerList.IndexOf(container) - 1].GetComponent<RectTransform>().position.z);
                }
            }
        }
    }

    public void deleteStuff()
    {
        //LÖSCHT ALLE VORHANDENEN ITEMCONTAINER AUS DER HISTORY
        foreach (GameObject itemContainer in containerList)
        {
            Destroy(itemContainer);
        }
        //LÖSCHT ALLE EINTRÄGE AUS DER LIST
        containerList.Clear();
    }

    //MODIFIZIERT DIE CONTAINER
    void modifyGos(InventoryItem item, GameObject container)
    {
        //FINDET DIE ZU MODIFIZIERENDEN GOS
        Image iconImage = container.transform.FindChild("ItemImage").GetComponent<Image>();
        Text nameText = container.transform.FindChild("ItemNameText").GetComponent<Text>();
        Text anzahlText = container.transform.FindChild("ItemAnzahlText").GetComponent<Text>();
        Button throwButton = container.transform.FindChild("ThrowButton").GetComponent<Button>();

        //MODIFIZIERT
        iconImage.sprite = getRightSprite(item.itemTyp);
        nameText.text = item.itemName;
        anzahlText.text = item.itemAnzahl.ToString();
        throwButton.onClick.AddListener(() => throwItems(item, 1));
    }

    //WIRFT EIN ITEM WEG
    public void throwItems(InventoryItem item, int throwAnzahl)
    {
        //SETZT EINEN POSITIONS WERT DER IN DER VORDEREN RICHTUNG DER KAMERA LIEGT
        Vector3 spawnPos = camOnPlayerController.transform.forward * distFromCam + camOnPlayerController.transform.position;

        //INSTANZIERT DAS OBJEKT
        GameObject thrownItem = (GameObject)Instantiate(blockItemPref, spawnPos, camOnPlayerController.transform.rotation);
        //PASST DAS OBJEKT AN
        GameObject blockPrefChild = thrownItem.transform.FindChild("Block").gameObject;
        //SETZT DIE BOOLEAN AUF DEM BLOCK DIE ANGIBT OB DAS OBJEKT PLATZIERT WURDE ODER NICHT
        thrownItem.GetComponent<BlockBehaviour>().isPlaced = false;
        //SETZT DAS RICHTIGE ITEM AUF DEM BLOCK
        thrownItem.GetComponent<BlockBehaviour>().item = item;
        //GIBT AN WIEVIELE ITEMS WEGGEWORFEN WERDEN SOLLEN
        thrownItem.GetComponent<BlockBehaviour>().itemsAnzahl = throwAnzahl;
        //SETZT DIE TEXTUR
        blockPrefChild.renderer.material.mainTexture = getRightTexture(item.itemTyp);
        //SETZT DEN NAMEN DES GAMEOBJECTS
        thrownItem.name = item.itemName;
        //GIBT DEM INSTANZIERTEN OBJEKT EINEN STOß DAMIT ES SO RÜBER KOMMT ALS OB ES WEG GEWORFEN WIRD
        thrownItem.rigidbody.AddForce(camOnPlayerController.transform.forward * throwForce);
        //FINDET DAS INVENTORYITEM AUS DER LIST VOM TYP
        InventoryItem itemOfType = getItemOfType(item.itemTyp);
        //WEIST EINER NEUEN VARIABLE DIE ANZAHL ZU
        int neueAnzahl = itemOfType.itemAnzahl -= throwAnzahl;
        //AKTUALISIERT DIE ANGEZEIGTE ANZAHL UND PRÜFT OB SIE 0 IST
        refreshAnzahl(item, neueAnzahl);
    }

    //AKTUALISIERT DEN ANZAHLTEXT IM JEWEILIGEN CONTAINER
    public void refreshAnzahl(InventoryItem item, int neueAnzahl)
    {
        //FINDET DAS CONTAINER OBJEKT AUS DER LIST
        GameObject itemContainer = getContainerWithName(item.itemName);
        //FINDET DAS TEXTOBJECT ÜBER DAS CONTAINER OBJECT
        Text itemAnzahl = itemContainer.transform.FindChild("ItemAnzahlText").GetComponent<Text>();
        //WEIST DEM TEXTOBJEKT DEN NEUEN STRING ZU
        itemAnzahl.text = "" + neueAnzahl;

        //WENN DIE ANZAHL KLEINER ODER GLEICH 0 IST
        if (neueAnzahl.Equals(0))
        {
            //ZERSTÖRT DAS CONTAINER GAMEOBJECT
            Destroy(itemContainer);
            //FINDET DAS INVENTORYITEM AUS DER LIST VOM TYP
            InventoryItem itemOfType = getItemOfType(item.itemTyp);
            //ENTFERNT DAS INVENTORYITEM AUS DER LISTE
            itemsList.Remove(itemOfType);
            //SETZT LISTE NEU AUF
            setContainers();
        }
    }      

    //GIBT TRUE ZURÜCK WENN ITEMLIST EIN INVENTORYITEM VOM SELBEN TYP ENTHÄLT
    public bool listContainsSameType(ItemType itemTyp)
    {
        foreach (InventoryItem i in itemsList)
        {
            if (i != null && i.itemTyp.Equals(itemTyp))
            {
                return true;
            }
        }
        return false;
    }

    //GIBT DAS INVENTORYITEM ZURÜCK DAS VOM TYP IST
    public InventoryItem getItemOfType(ItemType itemTyp)
    {
        foreach (InventoryItem item in itemsList)
        {
            if (item != null && item.itemTyp.Equals(itemTyp))
            {
                return item;
            }
        }
        return null;
    }

    //GIBT DAS CONTAINER GAMEOBJECT ZURÜCK DAS DEN NAMEN TRÄGT
    public GameObject getContainerWithName(string containerName)
    {
        foreach (GameObject container in containerList)
        {
            if (container != null && container.name.Equals(containerName))
            {
                return container;
            }
        }
        return null;
    }

    //GIBT FÜR JEDEN TYP DIE PASSENDE TEXTUR ZURÜCK
    public Texture getRightTexture(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.WOOD:
                return woodText;
            case ItemType.STONE:
                return stoneText;
            case ItemType.METAL:
                return metalText;
        }
        return null;
    }

    //GIBT FÜR JEDEN TYP DAS PASSENDE SPRITE ZURÜCK
    public Sprite getRightSprite(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.WOOD:
                return woodSprite;
            case ItemType.STONE:
                return stoneSprite;
            case ItemType.METAL:
                return metalSprite;
        }
        return null;
    }

    public string getRightItemName(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.WOOD:
                return "Wood";
            case ItemType.STONE:
                return "Stone";
            case ItemType.METAL:
                return "Metal";
        }
        return null;
    }

}
