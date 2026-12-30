//using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MusicPlayer : MonoBehaviour
{
    private AudioSource soundPlayer;

    public GlobalBool isGameOver;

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
            soundPlayer.playOnAwake = true;
            gameObject.SetActive(true);
        } 
    }
}