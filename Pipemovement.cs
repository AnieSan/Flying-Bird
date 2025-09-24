using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipemovement : MonoBehaviour
{
    public float movespeed = 5;
    private float deadzone = -25;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * movespeed) * Time.deltaTime;
        if (transform.position.x < deadzone)
        {
            Destroy(gameObject);
            Debug.Log("des");    
        }
    }
}
