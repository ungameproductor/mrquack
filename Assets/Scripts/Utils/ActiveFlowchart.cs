using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;
public class ActiveFlowchart : MonoBehaviour
{
    //SCRIPT CHE SERVE PER ATTIVARE UN FLOWCHART PREMENDO IL TASTO DESTRO DEL MOUSE
    public GameObject interactPanel;
    public Flowchart flowchart;
    private bool interact;
    private GameObject player;
    private PlayerInput playerInput;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
             interactPanel.SetActive(true);
             flowchart.SetBooleanVariable("interact", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        interactPanel.SetActive(false);
        flowchart.SetBooleanVariable("interact", false);
    }

    public void CloseFlowchart()
    {
        playerInput.PlayMovement();
        flowchart.SetBooleanVariable("interact", false);
    }
}
