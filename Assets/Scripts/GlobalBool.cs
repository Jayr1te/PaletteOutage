using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "GlobalBool", menuName = "Global/GlobalBool")]
public class GlobalBool : ScriptableObject
{
    public bool b;
}