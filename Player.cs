using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Unity.VisualScripting;
using System.Runtime.CompilerServices;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update
    public Rigidbody2D rb;
    public GameOver logic;
    public bool birdisalive = true;
    void Start()
    {
        rb.position = new Vector2(-5, 0);
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<GameOver>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdisalive)
        {
            rb.velocity = new Vector2(rb.velocity.x, 7);
        }
        if (rb.position.y < -13 || rb.position.y > 11)
        {
            birdisalive = false;
            logic.gameover();
        }
    }
       private void OnCollisionEnter2D(Collision2D collision)
    {
        birdisalive = false;
        logic.gameover();
    }
}
