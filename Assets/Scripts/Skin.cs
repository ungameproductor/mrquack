using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName ="New Skin", menuName = "Shop/ShopSkins")] 
public class Skin : ScriptableObject
{
    public new string name;
    public Sprite image;
    public string description;
    public int cost;
    public int effect;
    public string ID; // parola che indica l'effettivo acquisto dell'oggetto
}
