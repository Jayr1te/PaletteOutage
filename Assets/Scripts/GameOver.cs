using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{

    public GlobalString RespawnScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TryAgain()
    {
        if (RoomManager.Instance != null)
        {
            RoomManager.Instance.playerSpawnSet = false;
        }
        SceneManager.LoadScene(RespawnScene.str);
    }

    public void GiveUp()
    {
        if (RoomManager.Instance != null)
        {
            RoomManager.Instance.playerSpawnSet = false;
        }
        SceneManager.LoadScene("TitleScreen");
    }
}
