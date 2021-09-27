using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;
public class Tom : MonoBehaviour
{
    [Header("GameObject")]
    public Flowchart tomFlowchart;
    public GameObject interactPanel;
    public GameObject mainCam;
    private GameObject player;

    private GameManager gameManager;
    private PlayerInput playerInput;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        tomFlowchart.SetBooleanVariable("interact", false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(true);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && Input.GetKeyDown(KeyCode.Mouse1))
        {
            tomFlowchart.SetBooleanVariable("interact", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactPanel.SetActive(false);
            tomFlowchart.SetBooleanVariable("interact", false);
        }
    }

    public void Talking()
    {
        ChangeCamera();
        interactPanel.SetActive(false);
        playerInput.StopMovement();
        playerInput.enabled = false;
        gameManager.CursorOn();
    }
    public void EndTalking()
    {
        ChangeCamera();
        playerInput.PlayMovement();
        playerInput.enabled = true;
        gameManager.CursorOff();
    }
    public void ChangeCamera()
    {
        if (mainCam.GetComponent<Animator>().GetBool("tomCam") == false)
            mainCam.GetComponent<Animator>().SetBool("tomCam", true);
        else
            mainCam.GetComponent<Animator>().SetBool("tomCam", false);
    }
}
