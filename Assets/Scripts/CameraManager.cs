using UnityEngine;

public class CameraManager : MonoBehaviour
{

    public static CameraManager Instance { get; private set; }
    public Vector2 cameraHorzBounds = new Vector2(-100,100);
    public Vector2 cameraVertBounds = new Vector2(-100,100);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
