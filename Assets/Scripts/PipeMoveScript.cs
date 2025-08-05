using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{

    public float mypipeSpeed;
    public float deadZone = -45f; // Dead zone for the pipe
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + mypipeSpeed * Time.deltaTime * Vector3.left;

        if (transform.position.x < deadZone)
        {
            Debug.Log("Pipe has passed the dead zone and will be destroyed.");
            Destroy(gameObject); // Destroy the pipe if it goes past the dead zone
        }
    }
}
    