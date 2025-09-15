using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OneTime : MonoBehaviour
{
    Rigidbody2D myRigidBody;

    void Start() {
        myRigidBody = GetComponent<Rigidbody2D>();
    }
    void OnCollisionEnter2D(Collision2D other) {
        if(myRigidBody.IsTouchingLayers(LayerMask.GetMask("player"))){
            Invoke("changeType",0.1f);
        }
    }

    void changeType(){
        myRigidBody.bodyType = RigidbodyType2D.Dynamic;
    }
}
