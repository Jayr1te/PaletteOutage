using Unity.VisualScripting.FullSerializer;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransition : MonoBehaviour
{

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

        print("a");

        if (other.CompareTag("Player"))
        {

            RoomManager.Instance.playerSpawnSet = true;
            RoomManager.Instance.playerSpawnX = playerTargetX;
            RoomManager.Instance.playerSpawnY = playerTargetY;

            SceneManager.LoadScene(targetScene);
        }
    }
}
