using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour {

    private float moveSpeed = 4;
    private float jumpHeight = 400;
    private Vector3 moveDir;
    public GameObject centerObj;
	
	// Update is called once per frame
	void Update () 
    {
        moveDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized;
        transform.RotateAround(centerObj.transform.position, Vector3.forward, 50 * Time.deltaTime);
        if(Input.GetKey(KeyCode.Space))
        {
            rigidbody.velocity = new Vector3(rigidbody.velocity.x, rigidbody.velocity.y + 10, rigidbody.velocity.z);    
        }
	}

    void FixedUpdate()
    {
        rigidbody.MovePosition(rigidbody.position + transform.TransformDirection(moveDir) * moveSpeed * Time.deltaTime);
    }
}
