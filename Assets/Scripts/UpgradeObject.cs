using UnityEngine;

public class UpgradeObject : MonoBehaviour
{

    public bool giveAttack = false;
    public bool giveWalljump = false;
    public bool giveGlide = false;

    public GlobalBool CanAttack;
    public GlobalBool CanGlide;
    public GlobalBool CanWalljump;
    public GlobalInt PlayerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (giveAttack && CanAttack.b)
        {
            Destroy(gameObject);
        }

        if (giveWalljump && CanWalljump.b)
        {
            Destroy(gameObject);
        }

        if (giveGlide && CanGlide.b)
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        print("a");

        if (other.CompareTag("Player"))
        {
            
            PlayerHealth.i = 6;

            if (giveAttack)
            {
                CanAttack.b = true;
            }

            if (giveWalljump)
            {
                CanWalljump.b = true;
            }

            if (giveGlide)
            {
                CanGlide.b = true;
            }

            Destroy(gameObject);

        }
    }
}
