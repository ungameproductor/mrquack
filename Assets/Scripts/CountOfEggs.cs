using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountOfEggs : MonoBehaviour
{
    private TextMesh text;
    public int eggs;

    public void Eggs()
    {
        text = GetComponentInChildren<TextMesh>();
        eggs = PlayerPrefs.GetInt("Eggs");
        text.text = eggs.ToString() + " / 100";
    }
}
