using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    Rigidbody2D EnemyBody;
    BoxCollider2D Enemyleg;
    void Start()
    {
        EnemyBody = GetComponent<Rigidbody2D>();
        Enemyleg = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        EnemyBody.velocity = new Vector2 (moveSpeed,0);
    }
    void OnTriggerExit2D(Collider2D other) {
        moveSpeed = -moveSpeed;
        FlipEnemyFacing();
    }

    void FlipEnemyFacing(){
        transform.localScale = new Vector2 (-(Mathf.Sign(EnemyBody.velocity.x)), 1f);
    }
}
