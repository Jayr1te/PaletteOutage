using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public int health;   // how many hits it takes to kill the enemy
    public int damage;   // how much damage the enemy deals on hit
    public int speed;

    protected bool aggro = false;   // whether or not the enemy is aggroed
    protected Vector2 direction;   // direction vector for movement
    protected Rigidbody2D rb;
    protected SpriteRenderer sprite;
    protected Animator animator;
    protected GameObject player;

    protected AudioSource audioSource;

    // sets references to components common to every enemy
    protected virtual void Startup()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        player = GameObject.Find("Player");
        audioSource = GetComponent<AudioSource>();
        GetComponent<BoxCollider2D>().enabled = true;
    }

    // defines how to attack
    protected virtual void Attack()
    {

    }

    // deals damage to an enemy and kills it if health is low enough
    protected virtual void Die(int dmg)
    {
        health -= dmg;

        if (health <= 0)
        {
            audioSource.Play();

            sprite.color = new Color(1, 1, 1, 0f); //making it invisible
            GetComponent<BoxCollider2D>().enabled = false; //disabling box collider so it can't hurt you

            Destroy(gameObject, .5f); //still alive for a bit //make it invincible for a bit
        }
    }

    // defines what to do in response to player entering aggro range
    protected virtual void AggroResponse()
    {
        aggro = true;
    }

    // defines what to do in response to player leaving aggro range
    protected virtual void AggroLeave()
    {
        aggro = false;
    }

    // a function (should probably be defined elsewhere) to check if two values are
    // "close enough" to count as equivalent
    public bool CloseEnough(float a, float b, float error = 0.05f)
    {
        if (a >= b - error && a <= b + error)
        {
            return true;
        }

        return false;
    }

    public bool CloseEnough(Vector2 a, Vector2 b, float error = 0.05f)
    {
        if (a.x >= b.x - error && a.x <= b.x + error)
        {
            if (a.y >= b.y - error && a.y <= b.y + error)
            {
                return true;
            }
        }

        return false;
    }

    // how to respond to various triggers, such as being attacked
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "PlayerFireAttack") //what is this then
        {
            Die(1);
        }

    }
}
