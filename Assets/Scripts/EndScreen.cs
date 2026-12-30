using UnityEngine;

public class EndScreen : MonoBehaviour
{
    GameObject music;
    private void Awake()
    {
        music = GameObject.FindGameObjectWithTag("Music");
        if (music != null) music.SetActive(false);
    }
}
