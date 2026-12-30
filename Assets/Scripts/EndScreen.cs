using UnityEngine;

public class EndScreen : MonoBehaviour
{
    GameObject music;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        music = GameObject.FindGameObjectWithTag("Music");
        if (music != null) music.SetActive(false); //this allowed? //gonna get rid of other stuff idek
    }
}
