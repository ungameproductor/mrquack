using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Level", menuName = "Levels")]
public class Level : ScriptableObject
{
    public new string name;
    public Sprite image;
    public string description;
    public int ID;
}
