using System.Collections;
using System.Collections.Generic;   
using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic; // Reference to the LogicScript to access scoring
    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    public void Update()
    {

    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3)
        {
            logic.addScore(1); // Call the addScore method from LogicScript when the pipe middle is 
        }
        
    }    
    
}
