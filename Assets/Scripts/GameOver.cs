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
        /*foreach (AudioSource audio in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) //is it gonna let me
            audio.Stop(); //i think pause and stop work the same (broken)
        */

        //isGameOver.b = true; //yeah so this plays on start what the hell
        //Debug.Log("hey the game is over now idiot");

        //can you disable other objects
        //fuck it can't see dontdestroyonload apparently
    }

    private void Awake()
    {
        isGameOver.b = true; //better but this variable is useless apparently
        Debug.Log("hey the game is over now idiot"); //OK AT LEAST THIS WORKS

        music = GameObject.FindGameObjectWithTag("Music");
        if (music != null) music.SetActive(false); //this allowed? //gonna get rid of other stuff idek




        //wait hold on
        //OK SO THIS STOPS THE AUDIO IN GAMEOVER (GOOD)
        //AND THE START SAYS CANNOT PLAY A DISABLED AUDIO SOURCE
        //BUT THIS DIDN'T DO THE DISABLING
        //SO WHAT DID??????????????????????????
        //foreach (AudioSource audio in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) 
            //audio.Pause(); //i think pause and stop work the same (broken)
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
        //CanAttack.b = false;
        //CanWalljump.b = false;
        //CanGlide.b = false;

        //stop sound //by destroying objects?
        //music = GameObject.FindGameObjectWithTag("Music"); //does this work
        /*music = GameObject.Find("DataSounds"); //and then if this works also do ForestSounds
        Debug.Log(music);
        
        if (music != null)
        {
            Debug.Log("found music:" + music);
            Destroy(music);
        }*/

        //new train of thought
        //soundPlayer.Stop();



        isGameOver.b = false;



        //SceneManager.LoadScene(RespawnScene.str); //couldn't get this to work so we're going back to start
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
