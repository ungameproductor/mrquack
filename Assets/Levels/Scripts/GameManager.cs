using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;
    private WaterBoat waterBoat;
    private CountOfEggs countOfEggs;
    public GameObject FinalSceneObject;

    [Header("Panel")]
    public GameObject pausePanel;
    public GameObject commandsPanel;
    public GameObject optionPanel;
    public GameObject helpPanel;
    public GameObject instructionPanel;
    public GameObject eggPanel;
    public GameObject insegnaEggs;
    public Image fade;

    [Header("EggsSetting")]
    public GameObject[] eggs;
    public Text eggText;
    public int totalEggs;

    [Header("EnergySetting")]
    public int energy;
    public Text energyText;

    private bool isFading;
    public bool pause;
    public Transform returnPosition;
    private Scene scene;

    private QuestManager questManager;
    private MiniGame miniGame;
    private void Awake()
    {
        scene = SceneManager.GetActiveScene();
    }

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        CursorOff();

        //Close Panel
        pausePanel.SetActive(false);
        commandsPanel.SetActive(false);
        helpPanel.SetActive(false);
        optionPanel.SetActive(false);

        //Scena River
        if (scene.buildIndex == 11)
            waterBoat = player.GetComponent<WaterBoat>();
        else
            playerInput = player.GetComponent<PlayerInput>();

        //Scena Farm
        if (scene.buildIndex == 2)
        {
            if (PlayerPrefs.GetInt("Eggs") >= 100 && PlayerPrefs.GetInt("finalcutscene") != 1)
            {
                FinalSceneObject.SetActive(true);
            }
            else if (FinalSceneObject.gameObject.activeInHierarchy == false)
            {
                FinalSceneObject.SetActive(false);
                questManager = GameObject.FindGameObjectWithTag("QuestManager").GetComponent<QuestManager>();
                if (questManager.state == "night")
                {
                    miniGame = GameObject.FindGameObjectWithTag("MiniGame").GetComponent<MiniGame>();
                }

                if (PlayerPrefs.GetInt("Eggs") % 10 == 0 && PlayerPrefs.HasKey("Eggs"))
                {
                    player.transform.position = returnPosition.position;
                }

                ControlEggs();
                countOfEggs = insegnaEggs.GetComponent<CountOfEggs>();
                countOfEggs.Eggs();
            }
        }
        isFading = true;
    }
    // Update is called once per frame
    void LateUpdate()
    {
        if(scene.buildIndex == 2 && questManager.state == "night")
        {
            if (miniGame.startGame == false)
            {
                    GetInput();
                    ControlEnergy();
                    ControlEggs();
            }
        }
        else if (scene.buildIndex == 2 && questManager.state == "day")
        {
                GetInput();
                ControlEnergy();
                ControlEggs();
        }
        else if (scene.buildIndex != 2)
        {
            GetInput();
            ControlEnergy();
            ControlEggs();
        }
    }
    private void Update()
    {
        if (isFading)
        {
            FadeOut();
            if (fade.color.a == 0)
                isFading = false;
        }
    }
    private void GetInput()
    {
        if (Input.GetKeyDown(KeyCode.P) && pause == false)
        {
            pause = true;
            if (scene.buildIndex == 11)
                waterBoat.StopMovement();
            else
                playerInput.StopMovement();
            CursorOn();
            Pause();
            Invoke(nameof(StopTime), 1f);
        }
    }
    public void StopTime()
    {
        Time.timeScale = 0f;
        if (scene.buildIndex != 11)
            playerInput.enabled = false;
        else
            waterBoat.enabled = false;
    }
    public void PlayTime()
    {
        Time.timeScale = 1f;
        if (scene.buildIndex != 11)
            playerInput.enabled = true;
        else
            waterBoat.enabled = true;
    }
    public void CursorOn()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
    }
    public void CursorOff()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void Pause()
    {
        pausePanel.SetActive(true);
        commandsPanel.SetActive(false);
        helpPanel.SetActive(false);
        optionPanel.SetActive(false);
    }
    public void Back()
    {
        pausePanel.GetComponentInChildren<Animator>().enabled = false;
        pausePanel.SetActive(true);
        commandsPanel.SetActive(false);
        helpPanel.SetActive(false);
        optionPanel.SetActive(false);
    }
    public void Commands()
    {
        pausePanel.SetActive(false);
        commandsPanel.SetActive(true);
        helpPanel.SetActive(false);
        optionPanel.SetActive(false);
    }
    public void Help()
    {
        pausePanel.SetActive(false);
        commandsPanel.SetActive(false);
        helpPanel.SetActive(true);
        optionPanel.SetActive(false);
    }
    public void Option()
    {
        pausePanel.SetActive(false);
        commandsPanel.SetActive(false);
        helpPanel.SetActive(false);
        optionPanel.SetActive(true);
    }
    public void Home()
    {
        PlayTime();
        SceneManager.LoadScene(0);
    }
    public void Exit()
    {
        pausePanel.GetComponentInChildren<Animator>().enabled = true;
        if (scene.buildIndex != 11)
            playerInput.PlayMovement();
        else
            waterBoat.PlayMovement();
        pausePanel.SetActive(false);
        pause = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        PlayTime();
    }

    //-------------------Control

    public void ControlEggs()
    {
        if (PlayerPrefs.HasKey("Eggs"))
        {
            if (totalEggs < PlayerPrefs.GetInt("Eggs"))
            {
                totalEggs = PlayerPrefs.GetInt("Eggs");
            }
            else
            {
                PlayerPrefs.SetInt("Eggs", totalEggs);
                totalEggs = PlayerPrefs.GetInt("Eggs");
            }
        }
        else
        {
            totalEggs = 0;
            PlayerPrefs.SetInt("Eggs", totalEggs);
        }

        eggs = GameObject.FindGameObjectsWithTag("Egg");
        switch (scene.buildIndex)
        {
            case 1:
                eggText.text = " " + playerInput.egg.ToString() + "/1";
                break;
            case 2:
                eggText.text = " " + totalEggs + "/100";
                break;
            case 13:
                eggText.text = " " + playerInput.egg.ToString() + "/0";
                break;
            default:
                if(PlayerPrefs.HasKey("Complete"+ scene.buildIndex.ToString()))
                {
                    eggText.text = " 10/10";
                }
                else
                {
                    if(scene.buildIndex != 11)
                        eggText.text = " " + playerInput.egg.ToString() + "/10";
                    else
                        eggText.text = " " + waterBoat.egg.ToString() + "/10";
                }
            break;
        }
    }
    public void ControlEnergy()
    {
        if (PlayerPrefs.HasKey("Energy"))
        {
            if (energy > PlayerPrefs.GetInt("Energy"))
            {
                PlayerPrefs.SetInt("Energy", energy);
            }
            else
                energy = PlayerPrefs.GetInt("Energy");
        }
        else
        {
            energy = 0;
            PlayerPrefs.SetInt("Energy", energy);
        }
        energyText.text = energy.ToString();
    }
    //--------------
    public void DisablePlayerInputs()
    {
        playerInput._throw = false;
        playerInput._cast = false;
        playerInput._jump = false;
        playerInput._pickup = false;
        playerInput.movement = false;
    }
    public void EnablePlayerInputs()
    {
        playerInput._throw = true;
        playerInput._cast = true;
        playerInput._jump = true;
        playerInput._pickup = true;
        playerInput.movement = true;
    }
    public void FadeIn()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(1, 2, false);
    }
    public void FadeOut()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(0, 2, false);
    }
}
