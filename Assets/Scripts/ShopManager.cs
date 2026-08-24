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

    public GameObject darkpowerObject;
    // Start is called before the first frame update
    void Start()
    {
        OpenSkinsPanel();
        if (PlayerPrefs.HasKey("darkpower"))
        {
            if (PlayerPrefs.GetInt("darkpower") == 1)
                darkpowerObject.SetActive(true);
            else
                darkpowerObject.SetActive(false);
        }
        else
            darkpowerObject.SetActive(false);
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
