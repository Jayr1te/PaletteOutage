using UnityEngine;
using UnityEngine.U2D;

public class UpgradeObject : MonoBehaviour
{

    public AudioSource soundPlayer;
    //public AudioClip itemsound;

    public bool giveAttack = false;
    public bool giveWalljump = false;
    public bool giveGlide = false;

    public GlobalBool CanAttack;
    public GlobalBool CanGlide;
    public GlobalBool CanWalljump;
    public GlobalInt PlayerHealth;

    private SpriteRenderer sprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        soundPlayer = GetComponent<AudioSource>();
        sprite = GetComponent<SpriteRenderer>();

        //gameObject.SetActive(true);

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

            if (gameObject != null) soundPlayer.Play();
            sprite.color = new Color(1, 1, 1, 0f); //making it invisible
            //soundPlayer.PlayOneShot(itemsound);
            //gameObject.SetActive(false);
            Destroy(gameObject, 1f);

        }
    }
}
