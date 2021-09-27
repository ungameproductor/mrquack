using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Object", menuName = "Shop/ShopObjects")]
public class ObjectShop : ScriptableObject
{
    public new string name;
    public Sprite image;
    public string description;
    public int cost;
    public int effect;
}
