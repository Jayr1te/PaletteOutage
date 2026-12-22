using System.Collections;
using UnityEditor;
using UnityEngine;

public class GPTBoss : EnemyBase
{
    [SerializeField]
    private GameObject lCannon;
    [SerializeField]
    private GameObject rCannon;
    // this is to alternate which cannon fires; false is left, true is right
    private bool side = false;
    private bool jumping = false;
    private int cannonsRemaining = 2;
    private BoxCollider2D groundBox;
    [SerializeField]
    private BoxCollider2D heartBox;
    // array of attacks the boss uses; if it appears more frequently then it is more likely to be selected
    private string[] attacks =
    {
        "FireBullet",
        "FireBullet",
        "FireBullet",
        "FireZakato",
        "FireZakato",
        "JumpAttack"
    };
    // this array contains references, assigned in the editor, to the boss's four legs
    // the first two are left, the latter two are right
    [SerializeField]
    private GameObject[] legs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Startup();

        heartBox.enabled = false;
        direction = Vector2.left;

        for (int i = 0; i < 4; ++i)
        {
            string mode = i < 2 ? "Extend" : "Stretch";
            if (i % 2 == 0)
            {
                legs[i].SendMessage("Reset" + mode + "Walk");
            } else
            {
                legs[i].SendMessage(mode + "Walk");
            }
        }

        StartCoroutine(MoveTimer());
        StartCoroutine(AttackTimer());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        if (direction.x != 0)
        {
            rb.linearVelocity = direction * speed;
        }
        // if (!IsOnFloor())
        // {
        //     rb.linearVelocityY -= 0.016f;
        // } else
        // {
        //     rb.linearVelocityY = 0.0f;
        // }
    }

    private void OpenGrate()
    {
        animator.Play("BodyGrateLift");
    }

    private void StandStill()
    {
        direction = Vector2.zero;

        foreach (GameObject leg in legs)
        {
            leg.SendMessage("PlayNeutral");
        }
    }

    private IEnumerator MoveTimer()
    {
        while (true)
        {
            if (!jumping)
            {
                yield return new WaitForSeconds(Random.Range(3, 7));

                direction = -direction;

                for (int i = 0; i < 4; ++i)
                {
                    string mode = ((i < 2 && direction.x < 0) || (i >= 2 && direction.x > 0)) ? "Extend" : "Stretch";
                    if (i % 2 == 0)
                    {
                        legs[i].SendMessage("Reset" + mode + "Walk");
                    } else
                    {
                        legs[i].SendMessage(mode + "Walk");
                    }
                }
            }
        }
    }

    private IEnumerator AttackTimer()
    {
        while (true)
        {
            if (!jumping) {
                yield return new WaitForSeconds(2);

                if (cannonsRemaining > 0) {
                    int attackPick = Random.Range(0, attacks.Length - 1);

                    if (attacks[attackPick] != "JumpAttack") {
                        if (!side)
                        {
                            lCannon.SendMessage(attacks[attackPick]);
                        } else
                        {
                            rCannon.SendMessage(attacks[attackPick]);
                        }

                        if (cannonsRemaining == 2)
                        {
                            side = !side;
                        }
                    } else
                    {
                        StandStill();

                        foreach (GameObject leg in legs)
                        {
                            leg.SendMessage("PrepareJump");
                        }

                        // jumping = true;
                    }
                }
            }
        }
    }

    public void CannonDestroyed(string name)
    {
        if (name == "LeftCannon")
        {
            lCannon = null;
            side = true;
        } else if (name == "RightCannon")
        {
            rCannon = null;
            side = false;
        }

        --cannonsRemaining;

        if (cannonsRemaining == 0)
        {
            OpenGrate();
        }
    }

    public void HeartRevealed()
    {
        // enable heart hitbox
        // start movement again
    }

    // I copied this from the player script
    // simulating gravity had only the body move and none of the parts
    private bool IsOnFloor()
    {
        RaycastHit2D leftCast = Physics2D.BoxCast(
            groundBox.bounds.min,
            groundBox.bounds.size,
            0.0f,
            Vector2.down,
            0.5f,
            64
        );
        RaycastHit2D rightCast = Physics2D.BoxCast(
            groundBox.bounds.max,
            groundBox.bounds.size,
            0.0f,
            Vector2.down,
            0.5f,
            64
        );

        if (leftCast.collider == null || rightCast.collider == null)
        {
            return false;
        }

        return true;
    }
}
