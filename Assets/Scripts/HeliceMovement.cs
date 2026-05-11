using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HeliceMovement : MonoBehaviour
{
    public float speed = 1;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,speed * Time.deltaTime, 0);
    }
}
