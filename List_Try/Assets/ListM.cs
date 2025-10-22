using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ListM : MonoBehaviour
{
    List<EinButton> buttonItemsList; //LIST WIRD MIT MIT EINBUTTON OBJEKTE BEFÜLLT
    List<GameObject> buttonGosList; //LIST WIRD MIT BUTTONS -> DIE INSTANZIIERTEN GAMEOBJEKTE BEFÜLLT

    public GameObject buttonPref; //DAS PREFAB WAS NUR EIN EINFACHER UNMODIFIZIERTER BUTTON IST :)

    public GameObject contentImage; //PARENT VOM ABSTANDHALTERPANEL
    public GameObject abstandhalterPanel; //DA WERDEN DIE BUTTONS ALS CHILD REINGEBALLERT :D

    public float buttonAbstände = 5f; //DIE ABSTÄNDE DER BUTTONS VOM VORHERIGEN BUTTON

    //BEIM START WERDEN ZWEI NEUE LIST OBJEKTE ERZEUGT
    //DIE LIST DIE WERTE VOM TYP EINBUTTON ANNIMMT BEINHALTET DIE ERZEUGTEN EINBUTTON OBJEKTE WELCHE NUR SYMBOLISCH FÜR DIE BUTTONS STEHEN 
    //DIE LIST DIE WERTE VOM TYP GAMEOBJEKT ANNIMMT BEINHALTET DIE ERZEUGTEN BUTTONS ALSO DIE GAMEOBJEKTE AN SICH :)
    //PS: DU KANNST Z.B. ABER AUCH DEM BUTTON ÜBER DEN KONSTRUKTOR WERTE ÜBERGEBEN (MUSST DU DANN ÄNDERN WENN DU DAS MACHEN WILLST) UND DANN ZUM BEISPIEL add(New EinButton(String buttonName, String buttonLink)); 
    //UND KANNST DANN JEWEILS IN DER FOREACH SCHLEIFE DEN JEWEILIGEN BUTTON MODIFIZIEREN INDEM DU AUF DAS ERZEUGTE GAMEOBJEKT ZUGREIFST UND JEWEILS DIE CHILD/COMPONENT OBJEKTE MODIFIZIERST ABHÄNGIG VOM ERZEUGTEN EINBUTTON OBJEKT :) ZUM BEISPIEL : gameobject.getComponent<Text>().text = "" EinButton.buttonName
    
    void Start()
    {
        buttonItemsList = new List<EinButton>();
        buttonGosList = new List<GameObject>();
    }

    //FUNKTION UM EINEN BUTTON HINZUZUFÜGEN NIMMT EINEN INEGER ENTGEGEN DER ANGIBT WIEVIELE BUTTONS DU HINZUFÜGHEN MÖCHTEST
    public void addButtons(int buttonAnzahl)
    {
        for (int i = 0; i < buttonAnzahl; i++)
        {
            buttonItemsList.Add(new EinButton());
        }
    }

    //ENTWEDER MAN LÄSST DIE LISTE EINMAL PRO FRAME NEU ZEICHNEN WIE ICH ES HIER MACHE (ALLERDINGS GLAUBE ICH DAS DAS BEI GRÖßEREN PROJEKTEN SCHEIßE IST ^^)
    //ODER DU MUSST NACH JEDER ÄNDERUNG ALSO LÖSCHEN/HINZUFÜGEN VON BUTTONS ... DIE FUNKTION AUFRUFEN
    //PS : WENN DU DEN TEXT AUF EINEM BUTTON ODER SO VERÄNDERST MUSS DIE FUNKTION NICHT AUFGERUFEN WERDEN :)

    void Update()
    {
        refreshContentPanel();
    }

    void refreshContentPanel()
    {
        ////LÖSCHT ALLE BUTTON GAMEOBJEKTE (MUSS SEIN WEIL SONST WENN FOREACH DURCHLÄUFT WERDEN KOMPLETT ALLE BUTTONS ERNEUT ERZUEGT
        deleteButtonGos();

        //WIRD NUR AUSGEFÜHRT WENN EINBUTTON ELEMENTE IN DER LIST SIND
        if (!buttonItemsList.Count.Equals(0))
        {
            //FÜR JEDEN EINBUTTON EINTRAG IN DER LIST ERZEUGE EINEN NEUEN BUTTON UND SAMMEL DIESE IN EINER ANDEREN LIST
            foreach (EinButton btn in buttonItemsList)
            {
                //INSTANZIERT DEN BUTTON UND DEKLARIERT EINE VARIABLE DIE DIE REFERENZ ENTHÄLT
                GameObject erstellterButton = (GameObject)Instantiate(buttonPref);
                //FÜGT DAS ERZUEGTE BUTTON GAMEOBJECT ZUR LIST HINZU
                buttonGosList.Add(erstellterButton);
                //GIBT DEM BUTTON IN DER HIRARCHIE SEINEN NAMEN
                erstellterButton.name = "Button" + buttonItemsList.IndexOf(btn);
                //SETZT DEN BUTTON ALS CHILD VOM CONTENTIMAGE
                erstellterButton.transform.SetParent(contentImage.transform, false);

                //ÄNDERT DIE HÖHE DES CONTENTIMAGES ENTSPRECHEND DER BUTTONANZAHL
                //setNewContentPanelHeight(contentImage.GetComponent<RectTransform>(), contentImage.GetComponent<RectTransform>().rect.height - (buttonItemsList.Count * erstellterButton.GetComponent<RectTransform>().rect.height));
                //SOLLTE EIGENTLICH GENAU DAS AUCH MACHEN FUNKTIONIERTE ABER IRGENDWIE NICHT :D
                //contentImage.GetComponent<RectTransform>().rect.Set(contentImage.GetComponent<RectTransform>().rect.x, contentImage.GetComponent<RectTransform>().rect.y, contentImage.GetComponent<RectTransform>().rect.width, contentImage.GetComponent<RectTransform>().rect.height + erstellterButton.GetComponent<RectTransform>().rect.height + buttonAbstände); 

                //WENN ES DAS ERSTE ELEMENT IN DER LIST IST
                if (buttonItemsList[0].Equals(btn))
                {
                    float yVal = contentImage.GetComponent<RectTransform>().position.y + (contentImage.GetComponent<RectTransform>().rect.height / 2) - (erstellterButton.GetComponent<RectTransform>().rect.height / 2);
                    erstellterButton.GetComponent<RectTransform>().position = new Vector3(contentImage.GetComponent<RectTransform>().position.x, yVal, contentImage.GetComponent<RectTransform>().position.z);
                }
                //ERKLÄRT SICH VON SELBST :D (SETZT DIE POSITION ABHÄNGIG VOM VOHERIG ERZEUGTEN BUTTON AUS DER LIST)
                else
                {
                    float yVal = buttonGosList[buttonItemsList.IndexOf(btn) - 1].GetComponent<RectTransform>().position.y - buttonGosList[buttonItemsList.IndexOf(btn) - 1].GetComponent<RectTransform>().rect.height - buttonAbstände;
                    erstellterButton.GetComponent<RectTransform>().position = new Vector3(contentImage.GetComponent<RectTransform>().position.x, yVal, contentImage.GetComponent<RectTransform>().position.z);
                }
            }
        }
    }

    //void setNewContentPanelHeight(RectTransform Rtrans, float newHeight)
    //{
    //    setContentPanelSize(Rtrans, new Vector2(Rtrans.rect.size.x, newHeight));
    //}

    //void setContentPanelSize(RectTransform Rtrans, Vector2 newSize)
    //{
    //    Vector2 oldSize = Rtrans.rect.size;
    //    Vector2 deltaSize = newSize - oldSize;
    //    Rtrans.offsetMin = Rtrans.offsetMin = new Vector2(deltaSize.x * Rtrans.pivot.x, deltaSize.y * Rtrans.pivot.y);
    //    Rtrans.offsetMax = Rtrans.offsetMax = new Vector2(deltaSize.x * (1f - Rtrans.pivot.x), deltaSize.y * (1f - Rtrans.pivot.y));
    //}

    void deleteButtonGos()
    {
        //LÖSCHT NUR DIE ERZEUGTEN BUTTONS ALSO DIE GOS AUS DER HIERACHRY
        foreach (GameObject button in buttonGosList)
        {
            Destroy(button);
        }
        //EXTREM WICHTIG !!!! :D LÖSCHT ERGÄNZEND ALLE REFERENZEN AUF GAMEOBJEKTE DIE NOCH IN DER LIST SIND (UND NULL SIND WEIL JEDER BUTTON GELÖSCHT WURDE OBEN)!!!
        buttonGosList.Clear();
    }

    //FÜGT NEUEN BUTTON HINZU UND AKTUALISIERT DIE LISTE
    public void newButton()
    {
        addButtons(1);
        refreshContentPanel();
    }

    //LÖSCHT SOWOHL ALLE BUTTON GAMEOBJEKTE ALS AUCH DIE EINTRÄGE IN DER GOSLIST UND ALLE EINBUTTON OBJEKTE AUS DER ITEMSLIST
    public void deleteAllButtons()
    {
        deleteButtonGos();
        buttonItemsList.Clear();
    }
}

//PS : HOFFENTLICH HAST DU DAS SOWEIT VERSTANDEN :) WENN NICHT FRAG EINFACH !
//KLEINES BEISPIEL NOCH WENN DU JETZT EINZELNE BUTTONS MODIFIZIEREN WILLST ALSO :
//WENN DU ZUM BEISPIEL 5 BUTTONS HAST DANN MACHST DU DIR ERSTMAL NE FUNKTION "modifiziereButtons" ODER SOWAS :D
//DANN SCHREIBSTE DA FOLGENDES REIN UM ZUM BEISPIEL BEIM 2. WAS ZU ÄNDERN
//
//              public void modifiziereButton()
//  {
//          buttonGosList[3].getComponent<Text>().text = "Ein String der auf dem Button steht"; //VERÄNDERT DEN TEXT AUF DEM 2. BUTTON
//          buttonsGosList[3].getComponent<RectTransform>().rect.height = 500; //VERÄNDERT DIE HÖHE DES 2. BUTTONS
//
//
//  }
//WICHTIG IST HALT DAS DU DIE FUNKTION BZW DIE ÄNDERUNG ERST AUFRUFST NACHDEM DIE FOREACH SCHLEIFE KOMPLETT DURCH IST 
//WEIL DU DANN SICHER SEIN KANNST DAS DEIN BUTTON EXISTIERT UND NICHT DAVOR WEIL JA DORT ERSTMAL ALLE BUTTONS GELÖSCHT WERDEN
//ES GIBT VIELE WEGE WIE MAN DAS NOCH ANDERST MACHEN KANN ABER ICH FIND DIE LÖSUNG IM MOMENT AM EINFACHSEN :)
//FALLS DU ABER KEIN DYNAMISCHES SYSTEM WILLST BZW DU WILLST GLEICH BUTTONS MIT WERTEN INSTANZIIEREN DANN KANNST DU DAS SO WIE OBEN BESCHRIEBEN MACHEN ALSO :
// new(EinButton(werte, balabala, balabal));
//UND DANN IN DER FOREACH SCHLEIFE EBEN
//variableDesErzeugtenButtons.getComponent<Text>().text = button.balabala; -> DAS OBJEKT BEKOMMST DU JA WEIL DU IN DER FOR EACH SCHLEIFE (EinButton button in buttonsItemsList) SAGST

//HOFFE DAS HILFT DIR EIN WENIG :)