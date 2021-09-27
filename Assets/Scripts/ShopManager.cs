using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject skinsPanel;
    public GameObject objectsPanel;
    public AudioSource effectAudiosource;
    public AudioClip bookSound1, bookSound2;

    [Header("other")]
    private int energies;
    public TextMeshProUGUI energyText;
    // Start is called before the first frame update
    void Start()
    {
        OpenSkinsPanel();
    }

    // Update is called once per frame
    void Update()
    {
        ControlEnergy();
    }

    void ControlEnergy()
    {
        energies = PlayerPrefs.GetInt("Energy");
        energyText.text = energies.ToString();
    }
    public void OpenSkinsPanel()
    {
        skinsPanel.SetActive(true);
        objectsPanel.SetActive(false);
        BookSound();
    }
    public void OpenObjectsPanel()
    {
        skinsPanel.SetActive(false);
        objectsPanel.SetActive(true);
        BookSound();
    }
    public void BookSound()
    {
        int i = Random.Range(0, 2);
        switch (i)
        {
            case 0:
                effectAudiosource.PlayOneShot(bookSound1, 1);
                break;
            case 1:
                effectAudiosource.PlayOneShot(bookSound2, 1);
                break;
        }
    }
}
