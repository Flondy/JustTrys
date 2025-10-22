using UnityEngine;
using System.Collections;

public class Instatiating : MonoBehaviour
{

    public Transform cubePrefab;

    public bool varianteEins, varianteZwei, varianteDrei, varianteVier;

    public bool refToDeleteBool = false;


    // Use this for initialization
    void Update()
    {
        if (GameObject.FindWithTag("cube"))
        {
            GameObject.FindWithTag("cube").GetComponent<DeleteCube>().deleteNow = refToDeleteBool;
        }


        if (refToDeleteBool)
        {
            refToDeleteBool = false;
        }

        //SPAWNT IN DER AUF DEM PREFAB FESTGELEGTEN POSITION UND ROTATION
        if (varianteEins)
        {
            varianteEins = false;
            Instantiate(cubePrefab);
        }

        //SPAWNT IN DER POSITION UND ROTATION VOM OBJECT MIT DEM SCRIPT IN DIESEM FALL DER CAMERA
        if (varianteZwei)
        {
            varianteZwei = false;
            Instantiate(cubePrefab, transform.position, transform.rotation);
        }

        //SELBES VERHALTEN WIE BEI VARIANTE ZWEI    
        if (varianteDrei)
        {
            varianteDrei = false;
            Instantiate(cubePrefab, transform.position, Quaternion.identity);
        }


        if (varianteVier)
        {
            varianteVier = false;
            Instantiate(cubePrefab, cubePrefab.transform.position, cubePrefab.transform.rotation);
        }

    }



}
