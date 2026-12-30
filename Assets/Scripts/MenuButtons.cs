using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip selectionSound;
    public float actionDelay = 1f;

    public GlobalBool CanAttack;
    public GlobalBool CanGlide;
    public GlobalBool CanWalljump;
    public GlobalInt PlayerHealth;

    public void startGame()
    {
        CanAttack.b = false; //this is the only time they are set to false ever
        CanWalljump.b = false;
        CanGlide.b = false;
        //PlayerHealth.i = 6;
        if (RoomManager.Instance != null)
        {
            RoomManager.Instance.playerSpawnSet = false;
        }
        StartCoroutine(PlaySoundAndAct(selectionSound, 4));
    }

    public void optionsList()
    {
        StartCoroutine(PlaySoundAndAct(selectionSound, 1));
    }

    public void creditsList()
    {
        StartCoroutine(PlaySoundAndAct(selectionSound, 2));
    }

    public void backToMain()
    {
        StartCoroutine(PlaySoundAndAct(selectionSound, 0));
    }
    private IEnumerator PlaySoundAndAct(AudioClip clip, int sceneIndex)
    {
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(actionDelay);
        SceneManager.LoadScene(sceneIndex);
    }

    public void quitGame()
    {
        Debug.Log("quit game");
        StartCoroutine(PlaySoundAndAct(selectionSound, 0));
        Application.Quit();
    }
}
