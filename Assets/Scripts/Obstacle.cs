using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("hgfds");
    }

    // Update is called once per frame
  

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("1");
        HandleHit(collision.gameObject);
    }

    private void HandleHit (GameObject other)
    {
        Debug.Log("2");
        if (other.tag == "Player") { Destroy(other); Debug.Log("3"); }
       
    }

}
