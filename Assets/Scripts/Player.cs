using System;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//using static RoomTransition;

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
    //testing
    public AudioClip runSound;
    public AudioClip fallSound;
    public AudioClip windSound;
    public AudioClip hurtSound;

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

    //testing for run sound
    private int runTimes = 0;
    private int attackTimes = 0;

    //TESTING
    public GlobalBool checkpointGot;
    public GlobalBool isGameOver;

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

        RespawnScene.str = setRespawnRoom; //i don't even think this works bc i always go back to start
        checkpointGot.b = false;
        isGameOver.b = false; //why does this not always read

        if (RoomManager.Instance.playerSpawnSet)
        {
            Debug.Log("PLAYER SCRIPT X" + RoomManager.Instance.playerSpawnX);
            Debug.Log("PLAYER SCRIPT Y" + RoomManager.Instance.playerSpawnY);
            float x = RoomManager.Instance.playerSpawnX;
            float y = RoomManager.Instance.playerSpawnY;
            //transform.position = new Vector3(RoomManager.Instance.playerSpawnX,RoomManager.Instance.playerSpawnY,0);

            transform.position = new Vector3(x,y, 0); //this is ok sometimes

            Debug.Log(transform.position.x);
            Debug.Log(transform.position.y);
            //WHY ISN'T IT GOING THERE RAHHHHHHHHHHH

            //gonna try one more thing and then make teleporter objects //no ok that's actually hard



            //transform.position = new Vector3(RoomTransition.Instance.playerTargetX, RoomTransition.Instance.playerTargetY, 0);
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
                //audioSource.PlayOneShot(swingSound); //ok this ain't it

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
                    //audioSource.PlayOneShot(runSound); //this plays like 10 billion times, try getkeydown and getkeyup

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
                    audioSource.PlayOneShot(swingSound); //try this

                    //attackTimes = 0;
                }

                if (jumpAction.WasPressedThisFrame())
                {
                    rb.linearVelocityY += 9.5f;
                    audioSource.PlayOneShot(jumpSound);
                    state = 1;
                    break;
                }

                /*if (moveAction.WasPressedThisFrame()) //i added this idk if it'll work //only plays once
                {
                    audioSource.PlayOneShot(runSound);
                    break;
                } */

                //might have to do an if/else

                
                if ((Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)) && (runTimes != 1 && runTimes != 0))
                {
                    //audioSource.Play(); //does this work
                    audioSource.PlayOneShot(runSound); //is this gonna loop? 
                    if (state != 0)
                    {
                        break;
                    }
                }

                if ((Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow))) //does this work
                {
                    audioSource.Stop(); //is this gonna break things? //GONNA TRY SOME SHIT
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

                    //IDK IF THIS IS IT
                    audioSource.PlayOneShot(fallSound);
                }

                if (rb.linearVelocityY < maxFallSpeed)
                {
                    rb.linearVelocityY = maxFallSpeed;
                }

                if (attackAction.WasPressedThisFrame() && CanAttack.b)
                {
                    animator.SetBool("StartAttack",true);
                    audioSource.PlayOneShot(swingSound);
                }

                if (jumpAction.WasPressedThisFrame() && CanGlide.b)
                {
                    rb.linearVelocityY = 5.0f;
                    state = 2;
                    break;
                }

                if(rb.linearVelocityY < 0 && checkWall() && CanWalljump.b)
                {
                    //audioSource.PlayOneShot(jumpSound);
                    state = 3;
                }

                /*if (state != 0) //testing
                {
                    audioSource.Pause(); //did this work better as pause? //this works for the RUN but not EVERYTHING ELSE

                    if (state == 0)
                    {
                        audioSource.Play(); //ok now the jump is broken
                    }
                } */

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

                    //stopping. idk if this'll work
                    audioSource.Stop();
                }

                if (rb.linearVelocityY < maxFallSpeed)
                {
                    rb.linearVelocityY = maxFallSpeed;
                }

                if (attackAction.WasPressedThisFrame() && CanAttack.b)
                {
                    animator.SetBool("StartAttack",true);
                    audioSource.Stop();
                    audioSource.PlayOneShot(swingSound);
                    state = 1;
                }

                if(rb.linearVelocityY < 0 && checkWall() && CanWalljump.b)
                {
                    audioSource.Stop();
                    audioSource.PlayOneShot(jumpSound);
                    state = 3;
                }

                /*if (state != 0) //testing
                {
                    audioSource.Stop();
                } */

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
                    audioSource.PlayOneShot(jumpSound);
                    rb.linearVelocityY = 9.5f;
                    rb.linearVelocityX = 8.0f * -direction;
                    direction = -direction;
                    state = 1;
                    break;
                }

                /*if (state != 0) //testing
                {
                    audioSource.Stop();
                } */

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
            //isGameOver.b = true; //everything is backwards for some reason what if we made this false //THIS DOES NOTHING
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
            audioSource.PlayOneShot(hurtSound);
            PlayerHealth.i -= 1;
            invTime = 1.5f;
        }

        if (other.CompareTag("Projectile") && invTime <= 0)
        {
            print("ouch");
            audioSource.PlayOneShot(hurtSound);
            PlayerHealth.i -= 1;
            invTime = 1.5f;
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Checkpoint")) {
            Debug.Log("checkpoint got");
            checkpointGot.b = true;
        }
    }

    public void PlayRun()
    {
        //probably check if not playing first
        runTimes++;

        if (runTimes == 1)
        {
            audioSource.PlayOneShot(runSound);
        } 

        if ((Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow))) //does this work //this do ANYTHING??
        {
            audioSource.Stop(); //is this gonna break things? //GONNA TRY SOME SHIT
        }
    } 

    public void StopRun()
    {
        audioSource.Stop();
        audioSource.PlayOneShot(jumpSound);
        runTimes = 0;
    }

    public void MidAir()
    {
        audioSource.Stop();
        runTimes = 0;
    }

    public void IdleTest()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
            runTimes = 0;
        }
    }

    public void AttackSound() //i think this is unused now?
    {
        attackTimes++;
        Debug.Log(attackTimes); //WHY DOES THIS GO UP SO MANY TIMES
        audioSource.Stop(); //so the swing kinda works with this but then it breaks EVERYTHING
        audioSource.PlayOneShot(swingSound);
        Debug.Log("play");

        runTimes = 0;
    }

    public void Wind()
    {
        audioSource.PlayOneShot(windSound); //i'm unsure if i need to add anything else //possibly volume
        //audioSource.Stop();
    }

}
