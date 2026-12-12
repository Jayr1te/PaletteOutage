using UnityEngine;

public class UpgradeObject : MonoBehaviour
{

    public bool giveAttack = false;
    public bool giveWalljump = false;
    public bool giveGlide = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (giveAttack && RoomManager.Instance.canAttack)
        {
            Destroy(gameObject);
        }

        if (giveWalljump && RoomManager.Instance.canWallJump)
        {
            Destroy(gameObject);
        }

        if (giveGlide && RoomManager.Instance.canGlide)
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
            
            if (giveAttack)
            {
                RoomManager.Instance.canAttack = true;
            }

            if (giveWalljump)
            {
                RoomManager.Instance.canWallJump = true;
            }

            if (giveGlide)
            {
                RoomManager.Instance.canGlide = true;
            }

            Destroy(gameObject);

        }
    }
}
