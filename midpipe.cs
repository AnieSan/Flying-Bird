using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class midpipe : MonoBehaviour
{
    public score_adder adder;
    // Start is called before the first frame update
    void Start()
    {
        adder = GameObject.FindGameObjectWithTag("Logic").GetComponent<score_adder>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        adder.score_add();
    }
}
