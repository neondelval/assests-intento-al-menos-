using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tarea : MonoBehaviour
{
    [SerializeField]
    private int health = 10;
    [SerializeField]
    private float moveSpeed = 1.5f;



    // Start is called before the first frame update
    void Start()
    {
        health = health - 1;


        
    }

    // Update is called once per frame
    void Update()
    {
        //position = position + moveSpeed; 
        Vector3 newPosition = transform.position;
        newPosition.x += moveSpeed * Time.deltaTime;
        transform.position = newPosition;

        


    }
}