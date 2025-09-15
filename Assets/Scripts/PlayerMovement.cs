using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    Vector2 moveInput;
    Rigidbody2D myRigidBody;
    Animator myAnimator;
    CapsuleCollider2D myBodyCollider;
    BoxCollider2D myFeetCollider;
    [SerializeField] float Runspeed = 7f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float climbSpeed = 1f;
    [SerializeField] Vector2 deathKick = new Vector2 (20f,20f);
    [SerializeField] GameObject Bullet;
    [SerializeField] Transform gun;
    float gravityScaleAtStart;
    bool playerCanClimb = false;
    bool isAlive = true;
    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        myBodyCollider = GetComponent<CapsuleCollider2D>();
        myFeetCollider = GetComponent<BoxCollider2D>();
        gravityScaleAtStart = myRigidBody.gravityScale;
    }
    void Update()
    {
        if(!isAlive){ return;}
        Run();
        FlipSprite();
        ClimbLadder();
        Die();
    }
    void OnMove(InputValue value){
        moveInput = value.Get<Vector2>();
    }
    void OnFire(InputValue value){
        if(!isAlive){ return;}
        Instantiate(Bullet , gun.position , transform.rotation);
    }

    void OnJump(InputValue value){
        if(!isAlive){ return;}
        if(!myFeetCollider.IsTouchingLayers(LayerMask.GetMask("Ground"))){ return;}
        if(value.isPressed){
            myRigidBody.velocity += new Vector2 (0f, jumpSpeed);
        }
    }
    void Run()
    {
        Vector2 playerVelocity = new Vector2 (moveInput.x * Runspeed, myRigidBody.velocity.y);
        myRigidBody.velocity = playerVelocity;

        bool playerHasHorizontalSpeed = Mathf.Abs(myRigidBody.velocity.x) > Mathf.Epsilon;
        myAnimator.SetBool("isRunning", playerHasHorizontalSpeed);
    }
    void FlipSprite()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(myRigidBody.velocity.x) > Mathf.Epsilon;

        if(playerHasHorizontalSpeed){
        transform.localScale = new Vector2 (Mathf.Sign(myRigidBody.velocity.x), 1f);
    }

    }
    
    void ClimbLadder(){
        if(!myFeetCollider.IsTouchingLayers(LayerMask.GetMask("Climb"))){ 
            myRigidBody.gravityScale = gravityScaleAtStart;
            myAnimator.SetBool("isClimbing", false);
            return;
            }
            Vector2 climbVelocity = new Vector2 (myRigidBody.velocity.x,moveInput.y * climbSpeed );
            myRigidBody.velocity = climbVelocity;
            myRigidBody.gravityScale=0f;

            playerCanClimb = Mathf.Abs(myRigidBody.velocity.y) > Mathf.Epsilon;
            myAnimator.SetBool("isClimbing", playerCanClimb);
    }

    void Die(){
        if(myRigidBody.IsTouchingLayers(LayerMask.GetMask("enemy"))){
            isAlive = false;
            myAnimator.SetTrigger("Dye");
            myRigidBody.velocity = deathKick;
            FindObjectOfType<GameSession>().processPlayerDeath();
        }
        if(myRigidBody.IsTouchingLayers(LayerMask.GetMask("spikes"))){
            isAlive = false;
            myAnimator.SetTrigger("Dye");
            myRigidBody.velocity = deathKick;
            FindObjectOfType<GameSession>().processPlayerDeath();
        }
        if(myRigidBody.IsTouchingLayers(LayerMask.GetMask("CanonBullet"))){
            isAlive = false;
            myAnimator.SetTrigger("Dye");
            myRigidBody.velocity = deathKick;
            FindObjectOfType<GameSession>().processPlayerDeath();
        }
    }

    void OnCollisionEnter2D(Collision2D other) {
        if(myRigidBody.IsTouchingLayers(LayerMask.GetMask("fall"))){
        myRigidBody.mass = 0;
        }
    }

    void FinishLine(){
        
    }
    
}
