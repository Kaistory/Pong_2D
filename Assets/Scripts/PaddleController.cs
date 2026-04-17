using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaddleController : MonoBehaviour {

    public float upperBoundary;
    public float lowerBoundary;

    public float speed;
    public string axis;

    void Start () {
       
    }
    
    void Update () {
        float movement = Input.GetAxis (axis) * speed * Time.deltaTime;
        float nextPos = transform.position.y + movement;

        if (nextPos > upperBoundary) {
            movement = 0;
        }

        if (nextPos < lowerBoundary) {
            movement = 0;
        }

        transform.Translate (0, movement, 0);
    }
}