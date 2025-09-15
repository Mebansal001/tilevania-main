using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanonBullet : MonoBehaviour
{
    Rigidbody2D myRigidBody2D;
    [SerializeField] float Bulletspeed = 20f;
    float xSpeed;
    void Start()
    {
        myRigidBody2D = GetComponent<Rigidbody2D>();
        xSpeed = Bulletspeed;
    }

    // Update is called once per frame
    void Update()
    {
        myRigidBody2D.velocity = new Vector2 (xSpeed,0f);
        FlipSprite();
    }

    void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Enemy"){
            Destroy(other.gameObject);
        }
        //Destroy(gameObject,3f);
    }

    void OnCollisionEnter2D(Collision2D other) {
        Destroy(gameObject,1f);
    }
    void FlipSprite(){
        bool playerHasHorizontalSpeed = Mathf.Abs(myRigidBody2D.velocity.x) > Mathf.Epsilon;

        if(playerHasHorizontalSpeed){
        transform.localScale = new Vector2 (Mathf.Sign(myRigidBody2D.velocity.x), 1f);
    }
    }
}
