using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;
public class MiniGame : MonoBehaviour
{
    private ParticleSystem[] pss;
    private GameObject[] moles;
    private GameObject hazard;
    private Camera Cam;
    public float speedMole;
    public int valueMole;
    public int point;
    public int addPoint;
    public bool startGame;
    public bool moleUp;
    public bool countdownBool;
   // public bool newPower;
    public float countdownTime;
    private float timeToNextMole;
    public string state;
    private bool disableMole;

    [Header("UI")]
    public GameObject billy;
    public GameObject playerPanel;
    public GameObject pressPlayPanel;
    public GameObject darkpanelInfoPanel;
    public GameObject gamePanel;
    public GameObject pointsUI;
    public GameObject addPointsUI;
    public GameObject textInfo;
    public GameObject winnerScreen;
    public Text oldEnergies;
    public Text wonEnergies;
    public Text totalEnergies;
    public Text countdownUI;
    public LayerMask minigameMask;

    [Header("Effects and Sounds")]
    public AudioClip winSound;
    public AudioClip hitSound;
    public AudioClip missSound;
    public AudioClip StartSound;
    public AudioClip EndSound;
    public AudioClip soundtrackGame;
    public AudioClip farmSoundtrackGame;

    private Duck1 billyScript;
    private GameObject player;
    private PlayerInput playerInput;
    private GameManager gameManager;
    private GameObject mainCam;
    private Animator camAnim;
    private AudioSource audioSource;
    private GameObject soundtrack;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        audioSource = GetComponent<AudioSource>();
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        camAnim = mainCam.GetComponent<Animator>();
        moles = GameObject.FindGameObjectsWithTag("Talpa");
        pss = GetComponentsInChildren<ParticleSystem>();
        Cam = GameObject.Find("Main Camera").GetComponent<Camera>();
        startGame = false;
        if(PlayerPrefs.GetInt("darkpower") != 1)
            PlayerPrefs.SetInt("darkpower", 0);

        RestartGame();
      //  newPower = false; // DA CANCELLARE
        MusicOn();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && !startGame && state == "stop")
        {
            MusicOn();

            StartCoroutine(WaitToStart());
            pressPlayPanel.SetActive(false);
        }
        if (startGame)
        {
            //Ciclo di gioco
            if(state == "start")
            {
                countdownTime -= 1 * Time.deltaTime;
                pointsUI.SetActive(true);
                Text textPoint = pointsUI.GetComponent<Text>();
                textPoint.text = point.ToString();

                if (Input.GetMouseButtonDown(0))
                {
                    RaycastHit hit;
                    Ray ray = Cam.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(ray, out hit,100.0f, minigameMask))
                    {
                        if (hit.transform.gameObject.CompareTag("Talpa") && hit.transform.gameObject.GetComponent<CapsuleCollider>().enabled == true)
                        {
                            hazard = hit.transform.gameObject;
                            Animator animTalpa = hazard.GetComponent<Animator>();
                            animTalpa.SetTrigger("hit");
                            animTalpa.SetBool("up", false);
                            audioSource.PlayOneShot(hitSound, 1f);
                            if (animTalpa.GetInteger("value") > 0)
                            {
                                int value = animTalpa.GetInteger("value");
                                addPoint = value;
                                AddPoint();
                            }
                        }
                    } 
                }

                if (countdownTime > 0 && !countdownBool)
                {
                    countdownUI.text = "Time:" + countdownTime.ToString("0");
                    Timer();
                }
                else if (countdownTime <= 0.1)
                {
                    countdownTime = 0;
                    countdownUI.text = "Stop time!";
                    state = "end";
                }

                if (!moleUp)
                {
                    moleUp = true;
                    StartCoroutine(MolesUp());
                }
            }
            else if (state == "end")
            {
                if (!disableMole)
                {
                    disableMole = true;
                    StartCoroutine(DisableMole());
                }
            }
        }
    }
    private void AddPoint()
    {
        point += addPoint;
        Animator animPoint = addPointsUI.GetComponent<Animator>();
        Text text = addPointsUI.GetComponent<Text>();
        text.text = "+" + addPoint.ToString();
        animPoint.SetTrigger("add");
    }
    IEnumerator MolesUp()
    {
        int i = Random.Range(0, moles.Length);
        GameObject mole = moles[i];
        Animator animMole = mole.GetComponent<Animator>();
        animMole.SetBool("up",true);
        CheckMoleVariable();
        animMole.SetInteger("value", valueMole);

        yield return new WaitForSeconds(speedMole);
        if(hazard != null)
        {
            animMole.SetBool("up", false);
            animMole.SetInteger("value", 1);
            mole.GetComponent<CapsuleCollider>().enabled = false;
            hazard = null;
        }
        yield return new WaitForSeconds(timeToNextMole);
        moleUp = false;
    }
    IEnumerator DisableMole()
    {
        foreach (GameObject mole in moles)
        {
            Animator animMole = mole.GetComponent<Animator>();
            animMole.SetBool("up", false);
            mole.GetComponent<CapsuleCollider>().enabled = false;
        }
        yield return new WaitForSeconds(2);
        PS();
        audioSource.PlayOneShot(EndSound,1f);
        yield return new WaitForSeconds(3);
        if (point > 0 && point < 100)
        {
            playerInput.WinSound();
            gameManager.energy += point;

        }
        else if(point >= 100)
        {
            playerInput.WinSound();
            gameManager.energy += point;

            if (PlayerPrefs.GetInt("darkpower") != 1)
            {
                //Aggiungere Nuovo potere allo Shop
                darkpanelInfoPanel.SetActive(true);

                PlayerPrefs.SetInt("darkpower", 1);
               // newPower = true;
            }
        }
        else
        {
            playerInput.TiredSound();
        }
        winnerScreen.SetActive(true);
        winnerScreen.GetComponent<Animator>().SetBool("close", false);
        oldEnergies.text = "Old Energies: " + PlayerPrefs.GetInt("Energy").ToString();
        wonEnergies.text = "+" + point.ToString();
        totalEnergies.text = "Total Energies: " + (PlayerPrefs.GetInt("Energy") + point).ToString();
        audioSource.PlayOneShot(winSound,1f);
        yield return new WaitForSeconds(5f);
        winnerScreen.GetComponent<Animator>().SetBool("close",true);
        yield return new WaitForSeconds(2f);
        winnerScreen.SetActive(false);
        PS();
        yield return new WaitForSeconds(1f);
       // PlayerPrefs.SetInt("Energy", PlayerPrefs.GetInt("Energy") + point);
        AudioSource audio = soundtrack.GetComponent<AudioSource>();
        audio.clip = farmSoundtrackGame;
        audio.Play();
        playerPanel.SetActive(true);
        gamePanel.SetActive(false);
        RestartGame();
        state = "stop";
        billyScript = billy.GetComponent<Duck1>();
        billyScript.EndTalking();
    }
    private void CheckMoleVariable()
    {
        if (countdownTime >= 80)
        {
            valueMole = 1;
            speedMole = 2;
            timeToNextMole = 1.5f;
        }
        else if (countdownTime >= 60)
        {
            valueMole = 2;
            speedMole = 1.5f;
            timeToNextMole = 1f;
        }
        else if (countdownTime >= 40)
        {
            valueMole = 3;
            speedMole = 1;
            timeToNextMole = 1f;
        }
        else if (countdownTime >= 20)
        {
            valueMole = 4;
            speedMole = 1;
            timeToNextMole = 0.7f;
        }
        else
        {
            valueMole = 5;
            speedMole = 0.7f;
            timeToNextMole = 0.65f;
        }
    }
    public void Timer()
    {

        if (countdownTime > 0)
        {
            countdownBool = false;
        }
        if (countdownTime <= 0)
        {
            InfoText("End Game!");
            audioSource.PlayOneShot(EndSound, 1f);
            countdownBool = true;
        }
    }
    public void InfoText(string x)
    {
        Text info = textInfo.GetComponentInChildren<Text>();
        Animator animInfo = textInfo.GetComponent<Animator>();
        info.text = x;
        animInfo.SetTrigger("info");
    }
    public void PlayerMove()
    {
        billyScript = billy.GetComponent<Duck1>();
        billyScript.EndTalking();
        gameManager.CursorOff();
    }
    IEnumerator WaitToStart()
    {
        InfoText("Start Game");
        audioSource.PlayOneShot(StartSound, 1f);
        yield return new WaitForSeconds(0.5f);
        state = "start";
        startGame = true;
    }
    public void PS()
    {
        foreach(ParticleSystem ps in pss)
        {
            if (ps.isPlaying)
            {
                ps.Stop();
            }
            else
                ps.Play();
        }
    }

    public void RestartGame()
    {
        addPointsUI.SetActive(true);
        pointsUI.SetActive(false);
        winnerScreen.SetActive(false);
        pressPlayPanel.SetActive(true);
        darkpanelInfoPanel.SetActive(false);

        countdownUI.text = "TIME!";

        state = "stop";
        point = 0;
        addPoint = 0;
        valueMole = 0;
        countdownTime = 100;

        startGame = false;
        moleUp = false;
        countdownBool = false;
        disableMole = false;
       // newPower = false;
        hazard = null;

        playerInput.enabled = false;
    }
    private void MusicOn()
    {
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack");
        AudioSource audio = soundtrack.GetComponent<AudioSource>();
        audio.clip = soundtrackGame;
        audio.Play();
    }
}
