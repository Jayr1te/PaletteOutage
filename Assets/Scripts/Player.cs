using System;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{

    private float gravity = 15.0f;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private Animator animator;
    private SpriteRenderer sprite;

    public AudioSource audioSource;
    public AudioClip swingSound;
    public AudioClip jumpSound;

    private float direction = 1.0f;
    private float maxFallSpeed = -20.0f;
    private float maxSpeed = 6.0f;
    private float groundSpeed = 0.0f;
    private int state = 0; // 0 = grounded, 1 = airborne

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction attackAction;

    public GameObject CameraObject;
    public GlobalInt PlayerHealth;
    public GlobalBool CanAttack;
    public GlobalBool CanGlide;
    public GlobalBool CanWalljump;
    public GlobalString RespawnScene;
    public String setRespawnRoom = "Start";
    public TMP_Text healthText;
    private float invTime = 0;

    GameObject player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");

        // Get Rigidbody2D and BoxCollider2D and store them in easy to access variables
        // This is to make code cleaner hopefully
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = player.GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        attackAction = InputSystem.actions.FindAction("Attack");

        RespawnScene.str = setRespawnRoom;

        if (RoomManager.Instance.playerSpawnSet)
        {
            transform.position = new Vector3(RoomManager.Instance.playerSpawnX,RoomManager.Instance.playerSpawnY,0);
        }

        if (PlayerHealth.i <= 0)
        {
            PlayerHealth.i = 6;
        }

    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("StartAttack",false);

        switch (state)
        {
            case 0: // grounded

                maxSpeed = 6.0f;
                animator.SetBool("OnFloor",true);
                animator.SetBool("onWall",false);
                audioSource.PlayOneShot(swingSound);

                rb.linearVelocityY = 0.0f;

                if (direction == 1 && groundSpeed < maxSpeed)
                {
                    groundSpeed += moveAction.ReadValue<float>() * 12.0f * Time.deltaTime;
                    if (groundSpeed < 0)
                    {
                        groundSpeed += moveAction.ReadValue<float>() * 12.0f * Time.deltaTime;
                    }
                }

                if (direction == -1 && groundSpeed > -maxSpeed)
                {
                    groundSpeed += moveAction.ReadValue<float>() * 12.0f * Time.deltaTime;
                    if (groundSpeed > 0)
                    {
                        groundSpeed += moveAction.ReadValue<float>() * 12.0f * Time.deltaTime;
                    }
                }

                if (Mathf.Abs(moveAction.ReadValue<float>()) < 0.25)
                {
                    if (groundSpeed > 0)
                    {
                        groundSpeed += -1 * 24.0f * Time.deltaTime;
                    }

                    if (groundSpeed < 0)
                    {
                        groundSpeed += 1 * 24.0f * Time.deltaTime;
                    }

                    if (Mathf.Abs(groundSpeed) < 0.1)
                    {
                        groundSpeed = 0;
                    }
                }

                rb.linearVelocityX = groundSpeed;

                var snap = snapFloor();

                if (moveAction.ReadValue<float>() != 0.0)
                {
                    direction = Mathf.Sign(moveAction.ReadValue<float>());
                }

                if (!snap)
                {
                    state = 1;
                    break;
                }

                if (attackAction.WasPressedThisFrame() && CanAttack.b)
                {
                    animator.SetBool("StartAttack",true);
                }

                if (jumpAction.WasPressedThisFrame())
                {
                    rb.linearVelocityY += 9.5f;
                    audioSource.PlayOneShot(jumpSound);
                    state = 1;
                    break;
                }

                
                break;
            
            case 1: // airborne

                maxSpeed = 6.0f;
                animator.SetBool("OnFloor",false);
                animator.SetBool("onWall",false);
                maxFallSpeed = -20.0f;
                rb.linearVelocityY -= gravity * Time.deltaTime; // Apply gravity

                if (moveAction.ReadValue<float>() != 0.0)
                {
                    direction = Mathf.Sign(moveAction.ReadValue<float>());
                }

                if (direction == 1 && rb.linearVelocityX < maxSpeed)
                {
                    rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    if (rb.linearVelocityX < 0)
                    {
                        rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    }
                }

                if (direction == -1 && rb.linearVelocityX > -maxSpeed)
                {
                    rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    if (rb.linearVelocityX > 0)
                    {
                        rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    }
                }

                if (Mathf.Abs(moveAction.ReadValue<float>()) < 0.25)
                {

                    if (Mathf.Abs(rb.linearVelocityX) < 0.25)
                    {
                        rb.linearVelocityX = 0;
                    }
                }

                if (IsOnFloor() && rb.linearVelocityY <= 0)
                {
                    groundSpeed = rb.linearVelocityX;
                    state = 0;
                }

                if (rb.linearVelocityY < maxFallSpeed)
                {
                    rb.linearVelocityY = maxFallSpeed;
                }

                if (attackAction.WasPressedThisFrame() && CanAttack.b)
                {
                    animator.SetBool("StartAttack",true);
                }

                if (jumpAction.WasPressedThisFrame() && CanGlide.b)
                {
                    rb.linearVelocityY = 5.0f;
                    state = 2;
                    break;
                }

                if(rb.linearVelocityY < 0 && checkWall() && CanWalljump.b)
                {
                    state = 3;
                }

                break;
            
            case 2: // gliding

                maxSpeed = 8.0f;
                animator.SetBool("OnFloor",false);
                animator.SetBool("onWall",false);
                player.GetComponent<Animator>().Play("Glide");
                Debug.Log("gliding");

                maxFallSpeed = -2.0f;
                rb.linearVelocityX += 8.0f * Time.deltaTime * direction;
                rb.linearVelocityY -= gravity * Time.deltaTime; // Apply gravity

                if (rb.linearVelocityX > 8.0f)
                {
                    rb.linearVelocityX = 8.0f;
                }

                if (rb.linearVelocityX < -8.0f)
                {
                    rb.linearVelocityX = -8.0f;
                }

                if (rb.linearVelocityX < 0.0f && direction == 1)
                {
                    rb.linearVelocityX += 8.0f * Time.deltaTime * direction;
                }

                if (rb.linearVelocityX > 0.0f && direction == -1)
                {
                    rb.linearVelocityX += 8.0f * Time.deltaTime * direction;
                }

                if (moveAction.ReadValue<float>() != 0.0)
                {
                    direction = Mathf.Sign(moveAction.ReadValue<float>());
                }

                if (IsOnFloor() && rb.linearVelocityY <= 0)
                {
                    groundSpeed = rb.linearVelocityX;
                    state = 0;
                }

                if (rb.linearVelocityY < maxFallSpeed)
                {
                    rb.linearVelocityY = maxFallSpeed;
                }

                if (attackAction.WasPressedThisFrame() && CanAttack.b)
                {
                    animator.SetBool("StartAttack",true);
                    state = 1;
                }

                if(rb.linearVelocityY < 0 && checkWall() && CanWalljump.b)
                {
                    state = 3;
                }

                break;
            
            case 3: // wallsliding

                maxSpeed = 6.0f;
                animator.SetBool("OnFloor",false);
                gameObject.GetComponent<Animator>().Play("Wall");
                animator.SetBool("onWall",true);
                Debug.Log("on wall");

                maxFallSpeed = -2.5f;
                rb.linearVelocityY -= gravity * Time.deltaTime; // Apply gravity

                if (moveAction.ReadValue<float>() != 0.0)
                {
                    direction = Mathf.Sign(moveAction.ReadValue<float>());
                }

                if (direction == 1 && rb.linearVelocityX < maxSpeed)
                {
                    rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    if (rb.linearVelocityX < 0)
                    {
                        rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    }
                }

                if (direction == -1 && rb.linearVelocityX > -maxSpeed)
                {
                    rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    if (rb.linearVelocityX > 0)
                    {
                        rb.linearVelocityX += moveAction.ReadValue<float>() * 6.0f * Time.deltaTime;
                    }
                }

                if (Mathf.Abs(moveAction.ReadValue<float>()) < 0.25)
                {

                    if (Mathf.Abs(rb.linearVelocityX) < 0.25)
                    {
                        rb.linearVelocityX = 0;
                    }
                }

                if (rb.linearVelocityY < maxFallSpeed)
                {
                    rb.linearVelocityY = maxFallSpeed;
                }

                if (!checkWall())
                {
                    state = 1;
                }

                if (IsOnFloor() && rb.linearVelocityY <= 0)
                {
                    groundSpeed = rb.linearVelocityX;
                    state = 0;
                }

                if (jumpAction.WasPressedThisFrame())
                {
                    rb.linearVelocityY = 9.5f;
                    rb.linearVelocityX = 8.0f * -direction;
                    direction = -direction;
                    state = 1;
                    break;
                }

                break;

        }

        transform.localScale = new Vector3(direction,1.0f,1.0f); // If moving left, then the player is flipped horizontally
        animator.SetFloat("xVel",rb.linearVelocityX);
        animator.SetFloat("yVel",rb.linearVelocityY);

        CameraObject.transform.position = new Vector3(transform.position.x,transform.position.y,-10);
        float cameraX = Mathf.Clamp(CameraObject.transform.position.x,CameraManager.Instance.cameraHorzBounds.x,CameraManager.Instance.cameraHorzBounds.y);
        float cameraY = Mathf.Clamp(CameraObject.transform.position.y,CameraManager.Instance.cameraVertBounds.x,CameraManager.Instance.cameraVertBounds.y);
        CameraObject.transform.position = new Vector3(cameraX,cameraY,-10);

        if (invTime > 0)
        {
            invTime -= Time.deltaTime;
            sprite.color = new Color(1,1,1,0.5f);
        }
        else
        {
            sprite.color = new Color(1,1,1,1);
        }

        if (PlayerHealth.i == 0)
        {
            SceneManager.LoadScene("GameOver");
        }

        healthText.text = "Health - " + PlayerHealth.i.ToString() + " / 6";
        

    }

    private bool checkWall()
    {
        // Raycast downward to check for ground
        RaycastHit2D cast = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0.0f,
            Vector2.right * direction,
            0.1f,
            64
        );

        if (cast.collider != null)
        {
            return true;
        }
        return false;
    }

    // Checks if the Player is on the floor
    private bool IsOnFloor()
    {

        // Raycast downward to check for ground
        RaycastHit2D cast = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0.0f,
            Vector2.down,
            0.15f,
            64
        );

        if (cast.collider != null)
        {
            return true;
        }
        return false;

    }

    private bool snapFloor()
    {
        RaycastHit2D cast = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0.0f,
            Vector2.down,
            0.15f,
            64
        );

        if (cast.collider != null)
        {
            rb.transform.position = cast.centroid;
            return true;
        }
        return false;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && invTime <= 0)
        {
            print("ouch");
            PlayerHealth.i -= 1;
            invTime = 1.5f;
        }

        if (other.CompareTag("Projectile") && invTime <= 0)
        {
            print("ouch");
            PlayerHealth.i -= 1;
            invTime = 1.5f;
            Destroy(other.gameObject);
        }
    }

}
