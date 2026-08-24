using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Fungus;
using UnityEngine.Timeline;
using UnityEngine.Playables;

public class Cutscene2 : MonoBehaviour
{
    PlayableDirector playableDirector;

    [Header("GameObjects")]
    public GameObject flowchart;
    public GameObject dialogueManager;
    private GameObject player;
    private GameObject deathzone;
    private GameObject questManager;
    private GameObject gameManager;
    public GameObject playerScene;
    public GameObject saveLoad;
    public GameObject dayNpc, nightNPC;
    public GameObject insegna;
    public GameObject finalCutScene;

    [Header("StandardFolder")]
    public GameObject objectSceneFolder;
    public GameObject CameraFolder;

    [Header("Panels")]
    public GameObject playerPanel;
    public Image fade;
    public Text skip;

    [Header("Light Setting")]
    public Material skyboxSpriteNight;
    public GameObject directionLight;
    public Color colorNightLight;
    public Color ambientColorNight;

    private bool isFading;
    private void Awake()
    {
        if(PlayerPrefs.GetInt("finalcutscene")!= 1)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            gameManager = GameObject.FindGameObjectWithTag("GameManager");
            questManager = GameObject.FindGameObjectWithTag("QuestManager");
            deathzone = GameObject.FindGameObjectWithTag("Deathzone");
            questManager.GetComponent<QuestManager>().enabled = false;
            gameManager.GetComponent<GameManager>().enabled = false;
            PlayerPrefs.SetInt("finalcutscene", 0);
        }
        else
        {
            finalCutScene.SetActive(false);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.GetInt("finalcutscene") != 1)
        {
            playableDirector = GetComponent<PlayableDirector>();
            isFading = true;
            deathzone.SetActive(false);
            flowchart.SetActive(false);
            player.SetActive(false);
            playerPanel.SetActive(false);
            dialogueManager.SetActive(false);
            skip.gameObject.SetActive(true);
            saveLoad.SetActive(false);
            insegna.SetActive(false);
            DisactivePlayerScene();
            skip.text = "Press Space to Skip";
            CursorOff();
            dayNpc.SetActive(false);
            nightNPC.SetActive(false);

            FixLight();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playableDirector.state != PlayState.Playing)
        {
            StartCoroutine(EndTimeline());
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playableDirector.Pause();
            StartCoroutine(EndTimeline());
        }
    }
    public void LateUpdate()
    {
        if (!isFading)
        {
            FadeTimerIn();
        }
        else
        {
            FadeTimerOut(2f);
        }       
    }
    private void FixLight()
    {
        GameObject[] lights;
        lights = GameObject.FindGameObjectsWithTag("Light");
        foreach (GameObject light in lights)
        {
            Light lux = light.GetComponentInChildren<Light>();
            lux.enabled = true;
        }

        RenderSettings.skybox = skyboxSpriteNight;
        RenderSettings.ambientSkyColor = ambientColorNight;

        Light luce = directionLight.GetComponent<Light>();
        luce.color = colorNightLight;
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
    public void ActivePlayerScene()
    {
        playerScene.SetActive(true);
    }
    public void DisactivePlayerScene()
    {
        playerScene.SetActive(false);
    }
    IEnumerator EndTimeline()
    {
        PlayerPrefs.SetInt("finalcutscene", 1);
        skip.gameObject.SetActive(false);
        playerPanel.SetActive(true);
        dialogueManager.SetActive(true);
        deathzone.SetActive(true);
        insegna.SetActive(true);
        player.SetActive(true);
        yield return new WaitForSeconds(3);
        CameraFolder.SetActive(true);
        DisactivePlayerScene();
        CursorOff();
        yield return new WaitForSeconds(0.5f);
        saveLoad.SetActive(true);
        Light();
        objectSceneFolder.SetActive(false);
        questManager.GetComponent<QuestManager>().enabled = true;
        yield return new WaitForSeconds(3f);
        finalCutScene.SetActive(false);
    }

    public void Dark()
    {
        isFading = false;
    }
    public void Light()
    {
        isFading = true;
    }
    public void FadeTimerIn()
    {
        fade.gameObject.SetActive(true);
        float a = fade.color.a;
        a = 0;
        fade.CrossFadeAlpha(1, 2, false);
    }
    public void FadeTimerOut(float timeToFade)
    {
        fade.gameObject.SetActive(true);
        float a = fade.color.a;
        a = 1;
        fade.CrossFadeAlpha(0, timeToFade, false);
    }
}
