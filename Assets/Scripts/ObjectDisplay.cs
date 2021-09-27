using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectDisplay : MonoBehaviour
{
    public ObjectShop objectShop;
    GameManager gameManager;
    private GameObject player;
    public AudioClip soundError;
    public AudioClip soundBuy;
    private bool bought;
    public int ID;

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
        name.text = objectShop.name;
        description.text = objectShop.description;
        image.sprite = objectShop.image;
        cost.text = objectShop.cost.ToString();
        effect = objectShop.effect;

        if (PlayerPrefs.GetInt("Bought" + ID) == 1)
        {
            bought = true;
        }
    }
    private void LateUpdate()
    {
        if (bought)
        {
            objectShop.cost = 0;
            cost.text = "bought";
            TextMeshProUGUI text = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            text.text = "Equip";
            text.color = Color.green;
        }
    }
    public void Buy()
    {
        if(bought == false)
        {
            TextMeshProUGUI text = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            if (gameManager.energy >= objectShop.cost)
            {
                PlayerPrefs.SetInt("Power", effect);
                player.GetComponent<AudioSource>().PlayOneShot(soundBuy, 1f);
                gameManager.energy -= objectShop.cost;
                PlayerPrefs.SetInt("Energy", gameManager.energy);
                PlayerPrefs.SetInt("Bought" + ID, 1);
                text.text = "Equip";
                bought = true;
            }
            else
            {
                player.GetComponent<AudioSource>().PlayOneShot(soundError, 1f);
            }
        }
        else
        {
            PlayerPrefs.SetInt("Power", effect);
            player.GetComponent<AudioSource>().PlayOneShot(soundBuy, 1f);
        }
    }
}
