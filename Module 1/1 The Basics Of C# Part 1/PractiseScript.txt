using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PractiseScript : MonoBehaviour
{
    int Health = 5;
    float Speed = 0.5f;
    /*bool PlayerIsGrounded = true;
    string colour = "red";*/


    // Start is called before the first frame update
    void Start()
    {
        Health = 10;
        Debug.Log(Health);
    }

    // Update is called once per frame
    void Update()
    {
        Speed = Speed * 2;
        Debug.Log("Players Current Speed: " + Speed);
    }
}