//using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicPlayer2 : MonoBehaviour
{
    private AudioSource soundPlayer;

    private Scene scene; //is this used

    public GlobalBool isGameOver;

    //more testing
    private GameObject delete;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    //private AudioSource soundPlayer;
    private void Awake()
    {
        delete = GameObject.Find("ForestSounds"); //find forestsounds
        Destroy(delete); //initially after nummusicplayers, is this ok?

        soundPlayer = GetComponent<AudioSource>(); //gets audio source from the object

        int numMusicPlayers = FindObjectsByType(typeof(MusicPlayer2)).Length; //this all prevents duplicating the musicplayer
        if (numMusicPlayers != 1)
        {
            Destroy(this.gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }


        if (numMusicPlayers >= 1 && isGameOver.b == true)
        {
            isGameOver.b = false;
        }

        if (!isGameOver.b)
        {
            Debug.Log("yes sound");
            soundPlayer.playOnAwake = true; //idk if i need this
            gameObject.SetActive(true);
        }

    }
}
