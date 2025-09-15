using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class secondworld : MonoBehaviour
{
    [SerializeField] Vector3 a;
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.tag == "Door"){
            transform.Translate(a);
        }
    }
}
