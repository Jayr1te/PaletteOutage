using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "GlobalString", menuName = "Global/GlobalString")]
public class GlobalString : ScriptableObject
{
    public string str;
}
