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
    public float countdownTime;
    private float timeToNextMole;
    public string state;
    private bool disableMole;

    [Header("UI")]
    public GameObject billy;
    public GameObject playerPanel;
    public GameObject pressPlayPanel;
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
        PS();

        addPointsUI.SetActive(false);
        pointsUI.SetActive(false);
        winnerScreen.SetActive(false);

        state = "stop";
        point = 0;
        addPoint = 0;
        valueMole = 0;
        startGame = false;
        moleUp = false;
        countdownBool = false;
        disableMole = false;
        hazard = null;

        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack");
        AudioSource audio = soundtrack.GetComponent<AudioSource>();
        audio.clip = soundtrackGame;
        audio.Play();

        playerInput.enabled = false;
        Cam = GameObject.Find("Main Camera").GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && !startGame && state == "stop")
        {
            InfoText("Start Game");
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
            playerInput.AddEnergy(point);

        }
        else if(point >= 100)
        {
            playerInput.AddEnergy(point);

        }
        else
        {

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
        billyScript = billy.GetComponent<Duck1>();
        billyScript.EndTalking();
        yield return new WaitForSeconds(1f);
        PlayerPrefs.SetInt("Energy", PlayerPrefs.GetInt("Energy") + point);
        AudioSource audio = soundtrack.GetComponent<AudioSource>();
        audio.clip = farmSoundtrackGame;
        audio.Play();
        playerPanel.SetActive(true);
        gamePanel.SetActive(false);
        state = "stop";
    }
    private void CheckMoleVariable()
    {
        if (countdownTime >= 50)
        {
            valueMole = 1;
            speedMole = 2;
            timeToNextMole = 2;
        }
        else if (countdownTime >= 40)
        {
            valueMole = 2;
            speedMole = 2;
            timeToNextMole = 1.5f;
        }
        else if (countdownTime >= 30)
        {
            valueMole = 3;
            speedMole = 1;
            timeToNextMole = 1f;
        }
        else if (countdownTime >= 20)
        {
            valueMole = 4;
            speedMole = 1;
            timeToNextMole = 0.5f;
        }
        else
        {
            timeToNextMole = 0.2f;
            speedMole = 0.5f;
            valueMole = 5;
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
}
