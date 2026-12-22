using Unity.VisualScripting;
using UnityEngine;

public class GPTLeg : EnemyBase
{
    private bool stretched = false;
    // this value is to reposition the legs as needed since the individual sprites/frames 
    // don't all have consistent boundaries
    private float stretchValue = 0.05715f;
    // Awake is used here instead of Start because the legs 
    // NEED to initialise before any other part of the boss
    void Awake()
    {
        Startup();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // the following two methods are to adjust the positioning of the leg since the animations move it around visually
    // they are called by animations set in the animator
    public void LegStretched()
    {
        if (!stretched)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y + stretchValue);
        }

        stretched = true;
    }

    public void LegExtended()
    {
        if (stretched)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y - stretchValue);
        }

        stretched = false;
    }
    // these methods are called primarily by animations events, 
    // the GPTBoss script, and, in the cast of PlayNeutral, each other
    // they are all used to give the legs the nice, fluid animations they have
    public void PlayNeutral()
    {
        LegExtended();
        animator.Play("LegNeutralStance");
    }

    public void ExtendWalk()
    {
        PlayNeutral();
        animator.Play("LegPrepareExtendWalk");
    }

    public void PlayExtendWalk()
    {
        animator.Play("LegExtendWalk");
    }

    public void ResetExtendWalk()
    {
        PlayNeutral();
        animator.Play("LegPrepareExtendReset");
    }

    public void PlayResetExtendWalk()
    {
        animator.Play("LegResetExtendWalk");
    }

    public void StretchWalk()
    {
        PlayNeutral();
        animator.Play("LegPrepareStretchWalk");
    }

    public void PlayStretchWalk()
    {
        animator.Play("LegStretchWalk");
    }

    public void ResetStretchWalk()
    {
        PlayNeutral();
        animator.Play("LegPrepareStretchReset");
    }

    public void PlayResetStretchWalk()
    {
        animator.Play("LegResetStretchWalk");
    }

    public void PrepareJump()
    {
        animator.Play("LegPrepareJump");
    }
}
