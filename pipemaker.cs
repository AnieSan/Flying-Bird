using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipemaker : MonoBehaviour
{
    public GameObject pipe;
    private int genrate = 2;
    private float timer = 0;
    // Start is called before the first frame update
    void Start()
    {
        gen();
    }
    void gen()
    {      float y;
        y = transform.position.y + Random.Range(-5, 5);
        Instantiate(pipe, new Vector3(transform.position.x,y,transform.position.z), transform.rotation);
    }
    // Update is called once per frame
    void Update()
    {
        if (timer < genrate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            timer = 0;
            gen();
        }
    }
}
