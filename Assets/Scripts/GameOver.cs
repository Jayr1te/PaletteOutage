using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GlobalBool CanAttack;
    public GlobalBool CanGlide;
    public GlobalBool CanWalljump;

    public GlobalBool checkpointGot;

    public GlobalString RespawnScene;

    //TESTING
    public GlobalBool isGameOver;

    GameObject music;

    private AudioSource soundPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        soundPlayer = GetComponent<AudioSource>();
    }

    private void Awake()
    {
        isGameOver.b = true; 

        music = GameObject.FindGameObjectWithTag("Music");
        if (music != null) music.SetActive(false);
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

        isGameOver.b = false;

        if (checkpointGot.b == false)
        {
            CanAttack.b = false;
            CanWalljump.b = false;
            CanGlide.b = false;
            //start with nothing
            SceneManager.LoadScene("Start");
        } else
        {
            CanAttack.b = true;
            CanWalljump.b = true;
            CanGlide.b = false;
            //start with attack and wall
            SceneManager.LoadScene("factory1");
        }
        
    }

    public void GiveUp()
    {
        isGameOver.b = false;

        if (RoomManager.Instance != null)
        {
            RoomManager.Instance.playerSpawnSet = false;
        }
        SceneManager.LoadScene("TitleScreen");
    }
}
