using UnityEngine;
using System.Collections;

public class cubeRot : MonoBehaviour
{
    public bool buttonged;
    

    public GameObject cube;
    public GameObject  middlesphere;

    public float radius;

    public float minRad;
    public float maxRad;

    public float flapSpeed;
    public float rotationSpeed;

    public float fallSpeed;
    public float flapHeight;

    public Vector3 desiredPosition;


    void Start()
    {
        //Setzt Werte der Variablen
        flapHeight = 2f;
        flapSpeed = 2.0f;

        radius = 2f;

        minRad =1.2f;
        maxRad=5f;

        fallSpeed = 4f;

        rotationSpeed = 80f;

        //Weißt die Variablen den Objekten zu
        cube = gameObject;
        middlesphere = GameObject.Find("MitteSphere");

        //Setzt die Position des Würfels
        transform.position = (transform.position - middlesphere.transform.position).normalized * radius + middlesphere.transform.position;
    }

    void Update()
    {
        //Rotiert den Würfel um die Position der Sphere
        transform.RotateAround(middlesphere.transform.position, Vector3.back, rotationSpeed * Time.deltaTime);

        //Setzt die Variable für die Position zu der hin bewegt werden soll
        desiredPosition = (transform.position - middlesphere.transform.position).normalized * radius + middlesphere.transform.position;
        //Bewegt die Position des Cubes zur desiredPosition
        transform.position = Vector3.MoveTowards(transform.position, desiredPosition, Time.deltaTime * fallSpeed);

        //Wenn der Radius größer als ... ist dann täusche Anziehungskraft vor
        if (radius > minRad)
        {
            radius -= fallSpeed;
        }

        //Wenn der Radius kleiner als ... ist dann mache radius = ...
        if (radius < minRad)
        {
            radius = minRad;
        }

        //Wenn der Radius größer als ... ist dann mache radius = ...
        if (radius > maxRad)
        {
            radius = maxRad;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.name == "NoOutCube")
        {
            Debug.Log(""+ collision.collider.gameObject.name);
            maxRad = radius;
        }
    }

    public void Flap()
    {
        radius += flapHeight;
    }
}
