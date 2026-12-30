using UnityEngine;

public class AggroTrigger : MonoBehaviour //initially MonoBehavior
{
    void OnTriggerEnter2D(Collider2D other)      //not sure if these even work
    {
        if (other.tag == "Player")
        {
            SendMessageUpwards("AggroResponse");
        }
    }

    /*void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            //SendMessageUpwards("AggroLeave");
            gameObject.SendMessage("AggroLeave");
        }
    } */
}
