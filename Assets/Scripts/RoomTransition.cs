using Unity.VisualScripting.FullSerializer;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class RoomTransition : MonoBehaviour
{
    //public static RoomTransition Instance { get; private set; }

    public string targetScene = "Start";
    public float playerTargetX = 0;
    public float playerTargetY = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            RoomManager.Instance.playerSpawnSet = true;
            RoomManager.Instance.playerSpawnX = playerTargetX;
            RoomManager.Instance.playerSpawnY = playerTargetY; //idk what the hell anything is anymore

            //TESTING
            //other.transform.position = new Vector3(playerTargetX, playerTargetY, 0); //this is supposed to move player

            SceneManager.LoadScene(targetScene);
        }
    }

    void OnTriggerExit(Collider other) //might not be this one. idk if this does anything
    {
        if (other.CompareTag("Player"))
        {
            RoomManager.Instance.playerSpawnSet = false;
        }
    }
}
