using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkinDisplay : MonoBehaviour
{
    public Skin skin;
    GameManager gameManager;
    private GameObject player;
    public AudioClip soundError;
    public AudioClip soundBuy;
    private bool bought;
    private string ID;
    public string effetto;

    [Header("UI")]
    public new TextMeshProUGUI name;
    public TextMeshProUGUI description;
    public TextMeshProUGUI cost;
    public Image image;
    public int effect;
    public Button buyButton;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        name.text = skin.name;
        description.text = skin.description;
        image.sprite = skin.image;
        cost.text = skin.cost.ToString();
        effect = skin.effect;
        ID = skin.ID;

        if (PlayerPrefs.GetInt("BoughtSkin" + ID) == 1)
        {
            bought = true;
        }
    }
    private void LateUpdate()
    {
        if(bought)
        {
            skin.cost = 0;
            cost.text = "bought";
            TextMeshProUGUI text = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            text.text = "Equip";
            text.color = Color.green;
        }
    }

    public void Buy()
    {
        if (bought == false)
        {
            TextMeshProUGUI text = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            if (gameManager.energy >= skin.cost)
            {
                PlayerPrefs.SetInt("Skin", effect);
                player.GetComponent<AudioSource>().PlayOneShot(soundBuy, 1f);
                gameManager.energy -= skin.cost;
                PlayerPrefs.SetInt("Energy", gameManager.energy);
                text.text = "Equip";
                bought = true;
                PlayerPrefs.SetInt("BoughtSkin" + ID, 1);
            }
            else
            {
                player.GetComponent<AudioSource>().PlayOneShot(soundError, 1f);
            }
        }
        else
        {
            PlayerPrefs.SetInt("Skin", effect);
            player.GetComponent<AudioSource>().PlayOneShot(soundBuy, 1f);
        }
    }
}
