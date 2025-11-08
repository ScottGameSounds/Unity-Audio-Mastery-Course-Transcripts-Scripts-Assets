using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PractiseScript : MonoBehaviour
{
    [HideInInspector] public int Health = 5;
    [SerializeField] private float Speed = 0.5f;
    //bool PlayerIsGrounded = true;
    //string color = "red";

    // Start is called before the first frame update
    public void Start()
    {
        Health = 10;
        
    }

    // Update is called once per frame
    void Update()
    {
        Speed = Speed + 0.5f;
        //Debug.Log("Players Current Speed: " + Speed);
        MyNewFunction();
    }

    void MyNewFunction()
    {
        if (Speed > 100)
        {
            Health++;
        }
        else
        {
            Health--;
            Debug.Log(Health);
        }
    }
}