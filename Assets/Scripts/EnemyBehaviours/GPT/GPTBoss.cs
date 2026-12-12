using System.Collections;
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
    [SerializeField]
    private Animator[] legAnims;
    [SerializeField]
    private BoxCollider2D[] legBoxes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Startup();
        StartCoroutine(AttackTimer());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OpenGrate()
    {
        animator.Play("BodyGrateLift");
    }

    private void StandStill()
    {
        direction = Vector2.zero;

        foreach (Animator leg in legAnims)
        {
            leg.Play("NeutralStance");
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

                        foreach (Animator leg in legAnims)
                        {
                            leg.Play("PrepareJump");
                        }

                        jumping = true;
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
}
