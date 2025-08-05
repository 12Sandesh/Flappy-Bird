using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeScoreTrigger : MonoBehaviour
{
    public int scoreToAdd = 1; // Set this in the Inspector (1 for middle, 5 for close)
    private LogicScript logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3) // Assuming layer 3 is the bird
        {
            logic.addScore(scoreToAdd);
        }
    }
}