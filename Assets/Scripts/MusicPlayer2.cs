//using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicPlayer2 : MonoBehaviour
{
    private AudioSource soundPlayer;

    public GlobalBool isGameOver;

    private GameObject delete;

    private void Awake()
    {
        delete = GameObject.Find("ForestSounds"); //find forestsounds
        Destroy(delete);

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
            soundPlayer.playOnAwake = true;
            gameObject.SetActive(true);
        }

    }
}
