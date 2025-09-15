using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destroyy : MonoBehaviour
{
    SpriteRenderer sp;

    void Start() {
        sp = GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Destroy"){
            Destroy(other.gameObject,0f);
        }
    }
}
