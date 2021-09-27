using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;

    [Header("Panel")]
    public GameObject pausePanel;
    public GameObject commandsPanel;
    public GameObject optionPanel;
    public GameObject helpPanel;
    public GameObject tutorialPanel;
    public GameObject instructionPanel;
    public GameObject eggPanel;
    public Image fade;

    [Header("EggsSetting")]
    public GameObject[] eggs;
    public Text eggText;
    public int totalEggs;

    [Header("EnergySetting")]
    public int energy;
    public Text energyText;

    [Header("Tutorial")]
    public bool tutorial;
    public Text instruction;
    public string state;
    public bool activeBool;
    public bool pause;

    // Start is called before the first frame update
    void Start()
    {
        tutorialPanel.SetActive(true);
        activeBool = false;
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        playerInput.enabled = false;
        CursorOn();

        //Close Panel
        pausePanel.SetActive(false);
        commandsPanel.SetActive(false);
        helpPanel.SetActive(false);
        optionPanel.SetActive(false);

        //test iniziale
        //PlayerPrefs.SetInt("Energy", 0);
        //PlayerPrefs.SetInt("inventory", 1);
        //PlayerPrefs.SetInt("glasses", 0);
        //PlayerPrefs.SetInt("goldflower", 0);
        //PlayerPrefs.SetInt("statue", 0);
        //PlayerPrefs.SetInt("chest", 0);
        //PlayerPrefs.SetInt("Power", 0);
        //PlayerPrefs.SetInt("Skin", 0);
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();
        ControlEnergy();

        if (tutorial == true)
        {
            Tutorial();
        }

        if(eggs != null)
        {
            eggs = GameObject.FindGameObjectsWithTag("Egg");
            eggText.text = " " + playerInput.egg.ToString() + "/" + totalEggs.ToString();
        }
    }
    
    private void GetInput()
    {
        if (Input.GetKeyDown(KeyCode.P) && pause == false)
        {
            pause = true;
            playerInput.Invoke("StopMovement", 0f);
            CursorOn();
            Pause();
            Invoke("StopTime",1f);
        }
    }
    public void StopTime()
    {
        Time.timeScale = 0f;
        playerInput.enabled = false;
    }
    public void PlayTime()
    {
        Time.timeScale = 1f;
        playerInput.enabled = true;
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
        PlayerInput playerInput = player.GetComponent<PlayerInput>();
        playerInput.Invoke("PlayMovement", 0.5f);
        pausePanel.SetActive(false);
        pause = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        PlayTime();
    }

    // Tutorial Question
    public void YesTutorial()
    {
        tutorial = true;
        CursorOff();
        state = "tutorial";
        FadeOut();
        playerInput.enabled = true;
        playerInput._throw = false;
        playerInput._cast = false;
        playerInput._jump = false;
        playerInput._pickup = false;
        playerInput.movement = false;
        tutorialPanel.SetActive(false);
    }
    public void NoTutorial()
    {
        playerInput.enabled = true;
        playerInput._throw = true;
        playerInput._cast = true;
        playerInput._jump = true;
        playerInput._pickup = true;
        playerInput.movement = true;
        tutorialPanel.SetActive(false);
        CursorOff();
        tutorial = false;
        SceneManager.LoadScene("Farm");
        PlayerPrefs.SetInt("Eggs", 0);
    }
    //---------------TUTORIAL-----------
    public void Tutorial()
    {
        if(state == "tutorial")
        {
            instructionPanel.SetActive(true);
            if(activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            instruction.text = "Try to move using the A, S, W, D buttons!".ToString();
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.D))
            {
                playerInput.movement = true;
                state = "jump";
                activeBool = false;
            }
        }

        if(state == "jump")
        {
            if (activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            playerInput._jump = true;
            instruction.text = "Well! Now try to jump by pressing the space bar!";
            if (Input.GetKeyDown(KeyCode.Space))
            {
                state = "pickup";
                activeBool = false;
            }
        }
        if (state == "pickup")
        {
            if (activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            playerInput._pickup = true;
            instruction.text = "Excellent! Keep it up! Why don't you try to collect items you find around? Two stones should suffice. Use the F key when you are close enough.";

            if (Input.GetKeyDown(KeyCode.F) && playerInput.ammo > 0)
            {
                state = "throw";
                activeBool = false;
            }
        }
        if(state == "throw")
        {
            if (activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            playerInput._throw = true;
            instruction.text = "Now press the left mouse button to throw the stone!";
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                state = "cast";
                activeBool = false;
            }
        }
        if(state == "cast")
        {
            if (activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            playerInput._cast = true;
            instruction.text = "Wow! You've learned almost everything .. Now comes the coolest part .. Try pressing the C key!";
            if (Input.GetKeyDown(KeyCode.C))
            {
                state = "rock";
                activeBool = false;
            }
        }
        if(state == "rock")
        {
            if (activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            instruction.text = "Now that you've got this new skill, try to break one of those rocks! Use the C key to launch the attack.";
            if (GameObject.FindGameObjectWithTag("Distruttibile") == null)
            {
                state = "egg";
                activeBool = false;
            }
            else
            {
                GameObject rock = GameObject.FindGameObjectWithTag("Distruttibile");
                GameObject hit = GameObject.Find("Hit");
                rock.GetComponent<Destructible>().enabled = true;
                hit.GetComponent<MeshRenderer>().enabled = true;
            }
        }
        else
        {
            if (GameObject.FindGameObjectWithTag("Distruttibile") != null)
            {
                GameObject rock = GameObject.FindGameObjectWithTag("Distruttibile");
                GameObject hit = GameObject.Find("Hit");
                rock.GetComponent<Destructible>().enabled = false;
                hit.GetComponent<MeshRenderer>().enabled = false;
            }
        }
        if(state == "egg")
        {
            if (activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            instruction.text = "Great go ahead. There is something waiting for you!";
            if (GameObject.FindGameObjectWithTag("Egg") == null)
            {
                state = "end";
                activeBool = false;
            }
        }
        if(state == "end")
        {
            if (activeBool == false)
            {
                instructionPanel.GetComponent<Animator>().SetTrigger("active");
                activeBool = true;
            }
            instruction.text = "Now that you have learned everything you are ready to start a new adventure!! (Press X to Start)";
            if (Input.GetKeyDown(KeyCode.X))
            {
                instructionPanel.SetActive(false);
                PlayerPrefs.SetInt("Eggs", 0);
                StartCoroutine(StartGame());
            }
        }
    }
    //---------------------------------

    public void ControlEnergy()
    {
        if (PlayerPrefs.HasKey("Energy"))
        {
            if(energy > PlayerPrefs.GetInt("Energy"))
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

    IEnumerator StartGame()
    {
        FadeIn();
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("Farm");
    }
}
