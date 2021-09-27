using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;
public class Bob : MonoBehaviour
{
    public Flowchart bobFlowchart;
    private GameManager gameManager;
    private PlayerInput playerInput;

    [Header("Sound")]
    public AudioSource effectAudiosource;
    public AudioClip doorSound;
    public AudioClip confirm;

    [Header("GameObject")]
    public GameObject barrelsToCollect;
    public GameObject doors;
    private GameObject player;
    private GameObject mainCam;
    public GameObject warehouseCam;
    public GameObject interactPanel;
    public GameObject bobIronGate;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");

        interactPanel.SetActive(false);
        infoPanel.SetActive(false);

        ResetQuest();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(true);
            bobFlowchart.SetBooleanVariable("interact", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(false);
            bobFlowchart.SetBooleanVariable("interact", false);
        }
    }
    public void DoorsOpen()
    {
        StartCoroutine(OpenWarehouse());
    }
    public void QuestDone()
    {
        bobIronGate.SetActive(true);
    }
    public void Talking()
    {
        interactPanel.SetActive(false);
        playerInput.StopMovement();
        playerInput.enabled = false;
        gameManager.CursorOn();
        ChangeCamera();
    }
    public void EndTalking()
    {
        playerInput.PlayMovement();
        playerInput.enabled = true;
        gameManager.CursorOff();
        ChangeCamera();
    }
    public void ChangeCamera()
    {
        if (mainCam.GetComponent<Animator>().GetBool("bobCam")== false)
            mainCam.GetComponent<Animator>().SetBool("bobCam", true);
        else
            mainCam.GetComponent<Animator>().SetBool("bobCam", false);
    }

    public void QuestTextDestroyGate()
    {
        questText.text = "Quest : Destroy the Iron Gate with the explosive barrels";
    }
    public void ResetQuest()
    {
        barrelsToCollect.SetActive(false);
        bobIronGate.SetActive(false);
        questText.text = "Quest : ???";
        bobFlowchart.SetBooleanVariable("questAvailable", false);
        bobFlowchart.SetBooleanVariable("questDone", false);
        bobFlowchart.SetBooleanVariable("bobAllDone", false);
        bobFlowchart.SetIntegerVariable("barrel", 0);
    }
    IEnumerator OpenWarehouse()
    {
        mainCam.GetComponent<Animator>().SetBool("warehouseCam", true);
        yield return new WaitForSeconds(2f);
        warehouseCam.GetComponent<Animator>().SetTrigger("zoom");
        yield return new WaitForSeconds(1f);
        doors.GetComponent<Animator>().SetBool("open", true);
        effectAudiosource.PlayOneShot(doorSound, 1f);
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(true);
        effectAudiosource.PlayOneShot(confirm, 1f);
        infoText.text = "The Warehouse is open!";
        questText.text = "Quest : Go to the warehouse and get some explosive barrels";
        yield return new WaitForSeconds(3f);
        mainCam.GetComponent<Animator>().SetBool("warehouseCam", false);
        infoPanel.SetActive(false);
        barrelsToCollect.SetActive(true);
    }
}
