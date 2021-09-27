using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Fungus;
using UnityEngine.Timeline;
using UnityEngine.Playables;

public class Cutscene1 : MonoBehaviour
{
    PlayableDirector playableDirector;

    [Header("GameObject")]
    public GameObject player;
    public GameObject gameManager;
    public GameObject dialogueManager;
    public GameObject oldNPC;
    public GameObject newNPC;
    public GameObject playerNPC;
    public GameObject dustEffect;
    public GameObject saveLoad;

    [Header("StandardFolder")]
    public GameObject CutsceneFolder;
    public GameObject NPCFolder;
    public GameObject CameraFolder;

    [Header("Panel")]
    public GameObject playerPanel;
    public GameObject introFlowchart;
    public GameObject intro2Flowchart;
    public Image fade;
    public Text skip;
    public GameObject sayDialogue1;
    public GameObject sayDialogue2;

    [Header("Var")]
    public Transform position;

    private QuestManager questManager;
    // Start is called before the first frame update
    void Start()
    {
        questManager = GameObject.FindGameObjectWithTag("QuestManager").GetComponent<QuestManager>();
        questManager.enabled = false;
        playableDirector = GetComponent<PlayableDirector>();
        skip.gameObject.SetActive(true);
        intro2Flowchart.SetActive(false);
        player.SetActive(false);
        playerPanel.SetActive(false);
        gameManager.SetActive(false);
        dialogueManager.SetActive(false);
        playerNPC.SetActive(false);
        skip.text = "Press Space to Skip";
    }
    private void Update()
    {
        CursorOff();
        if (PlayerPrefs.HasKey("Save"))
        {
            StartCoroutine(EndTimeline());
        }
        else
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

    void TransformPositionNPC()
    {
        oldNPC.SetActive(false);
        newNPC.SetActive(true);
    }
    void Mrquack()
    {
        playerNPC.SetActive(true);
        StartCoroutine(Intro2Flowchart());
    }
    IEnumerator Intro2Flowchart()
    {
        playerNPC.GetComponent<Animator>().SetBool("walk", true);
        yield return new WaitForSeconds(6f);
        playerNPC.GetComponent<Animator>().SetBool("walk", false);
        playerNPC.GetComponent<Animator>().SetBool("standing", true);
        Instantiate(dustEffect, playerNPC.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(3.5f);
        playerNPC.transform.position = position.position;
        yield return new WaitForSeconds(1.5f);
        intro2Flowchart.SetActive(true);
    }

    IEnumerator EndTimeline()
    {
        sayDialogue1.SetActive(false);
        sayDialogue2.SetActive(false);
        introFlowchart.SetActive(false);
        intro2Flowchart.SetActive(false);
        gameManager.GetComponent<GameManager>().FadeIn();
        skip.gameObject.SetActive(false);
        player.SetActive(true);
        playerPanel.SetActive(true);
        gameManager.SetActive(true);
        dialogueManager.SetActive(true);
        CameraFolder.SetActive(true);
        yield return new WaitForSeconds(2);
        CursorOff();
        yield return new WaitForSeconds(0.5f);
        saveLoad.SetActive(true);
        gameManager.GetComponent<GameManager>().FadeOut();
        questManager.enabled = true;
        CutsceneFolder.SetActive(false);
    }
}
