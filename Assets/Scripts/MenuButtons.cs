using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip selectionSound;
    public float actionDelay = 1f;

    public void startGame()
    {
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
}
