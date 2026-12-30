//using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MusicPlayer : MonoBehaviour
{
    private AudioSource soundPlayer;

    public GlobalBool isGameOver;

    private Scene scene;
    private string sceneName; //are any of these used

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
        soundPlayer = GetComponent<AudioSource>(); 

        Debug.Log(isGameOver.b);

        int numMusicPlayers = FindObjectsByType(typeof(MusicPlayer)).Length; //this all prevents duplicating the musicplayer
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