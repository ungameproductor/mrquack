using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountOfEggs : MonoBehaviour
{
    private TextMesh text;
    public int eggs;
    // Start is called before the first frame update
    void Start()
    {
        text = GetComponentInChildren<TextMesh>();
        eggs = PlayerPrefs.GetInt("Eggs");
        text.text = eggs.ToString() + " / 100";
    }
}
