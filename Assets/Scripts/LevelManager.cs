using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    GameManager gameManager;
    PlayerInput playerInput;
    WaterBoat waterBoat;
    Scene scene;
    private GameObject player;
    public GameObject gameoverPanel;
    public AudioClip okSound;
    public AudioClip buzzer;
    public int levelID;

    [Header("Eggs System")]
    public GameObject[] eggs;
    public Transform[] eggsPoint;
    public string allEggsFound;

    private void Awake()
    {
        scene = SceneManager.GetActiveScene();
    }
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (scene.buildIndex == 11)
            waterBoat = player.GetComponent<WaterBoat>();
        else
            playerInput = player.GetComponent<PlayerInput>();
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        gameManager.FadeOut();
        gameoverPanel.SetActive(false);
        ControlCompleteLevel();
    }
    public void Update()
    {
        if (scene.buildIndex == 11)
        {
            if (waterBoat.egg == 10 || PlayerPrefs.HasKey("Complete" + levelID.ToString()))
            {
                PlayerPrefs.SetString(allEggsFound, "Complete" + levelID.ToString());
                allEggsFound = PlayerPrefs.GetString(allEggsFound);
            }
            else
            {
                PlayerPrefs.SetString(allEggsFound, "NoComplete" + levelID.ToString());
                allEggsFound = PlayerPrefs.GetString(allEggsFound);
            }
        }
        else
        {
            if (playerInput.egg == 10 || PlayerPrefs.HasKey("Complete" + levelID.ToString()))
            {
                PlayerPrefs.SetString(allEggsFound, "Complete" + levelID.ToString());
                allEggsFound = PlayerPrefs.GetString(allEggsFound);
            }
            else
            {
                PlayerPrefs.SetString(allEggsFound, "NoComplete" + levelID.ToString());
                allEggsFound = PlayerPrefs.GetString(allEggsFound);
            }
        }
    }
    public void ContinueButton()
    {
        StartCoroutine(Continue());
    }
    IEnumerator Continue()
    {
        player.GetComponent<AudioSource>().PlayOneShot(okSound, 0.8f);
        gameManager.CursorOff();
        gameManager.PlayTime();
        yield return new WaitForSeconds(1);
        PlayerPrefs.SetInt("Life", 3);
        SceneManager.LoadScene(levelID);
    }
    public void ExitButton()
    {
        StartCoroutine(Exit());
    }
    IEnumerator Exit()
    {
        player.GetComponent<AudioSource>().PlayOneShot(buzzer, 0.8f);
        gameManager.CursorOn();
        gameManager.PlayTime();
        yield return new WaitForSeconds(1);
        PlayerPrefs.SetInt("Life", 3);
        SceneManager.LoadScene(0);
    }

    public void EggPosition()
    {
        for(int j = 0; j < eggs.Length; j++)
        {
            Instantiate(eggs[j]);
            eggs[j].transform.position = eggsPoint[j].position;
        }    
    }
    public void ControlCompleteLevel()
    {
        if (PlayerPrefs.HasKey("Complete" + levelID.ToString()))
        {
            allEggsFound = PlayerPrefs.GetString("Complete" + levelID.ToString());
        }
        else
        {
            PlayerPrefs.SetString(allEggsFound, "NoComplete" + levelID.ToString());
            allEggsFound = PlayerPrefs.GetString(allEggsFound);
            EggPosition();
        }
    }
}
