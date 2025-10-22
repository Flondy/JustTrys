using UnityEngine;
using System.Collections;

public class CameraMovement : MonoBehaviour
{
    public float zoomSpeed = 0.5f;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //PC CONTROLS ZOOM
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            Camera.main.transform.position += Camera.main.transform.forward * Time.deltaTime * zoomSpeed;
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            Camera.main.transform.position -= Camera.main.transform.forward * Time.deltaTime * zoomSpeed;
        }
        //PC CONTROLS MOVE
        if (Input.GetAxis("Mouse X") > 0 && Input.GetKey(KeyCode.M))
        {
            Camera.main.transform.position += Camera.main.transform.right * Time.deltaTime * zoomSpeed;
        }
        if (Input.GetAxis("Mouse X") < 0 && Input.GetKey(KeyCode.M))
        {
            Camera.main.transform.position -= Camera.main.transform.right * Time.deltaTime * zoomSpeed;
        }
        if (Input.GetAxis("Mouse Y") > 0 && Input.GetKey(KeyCode.M))
        {
            Camera.main.transform.position += Camera.main.transform.up * Time.deltaTime * zoomSpeed;
        }
        if (Input.GetAxis("Mouse Y") < 0 && Input.GetKey(KeyCode.M))
        {
            Camera.main.transform.position -= Camera.main.transform.up * Time.deltaTime * zoomSpeed;
        }
    }
}
