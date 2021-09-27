using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevaQuest : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    [Header("GameObject")]
    public GameObject leverToPickUp;
    public GameObject leva;
    public GameObject mainCam;
    public GameObject dustColonne;
    public GameObject colonne;
    private GameObject player;
    private PlayerInput playerInput;

    [Header("Variables")]
    public int levaQuest;
    public AudioClip quakeSound;
    public AudioClip leverSound;
    public AudioClip missionSound;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        levaQuest = 0;
        leverToPickUp.SetActive(false);
        infoPanel.SetActive(false);
        PlayerPrefs.SetInt("leva",levaQuest);
    }

    private void LateUpdate()
    {
        if (PlayerPrefs.GetInt("leva") == 1)
        {
            questText.text = "Find the lever";
        }
        if(PlayerPrefs.GetInt("leva") == 2)
        {
            questText.text = "Insert the wall lever";
        }
        if(PlayerPrefs.GetInt("leva") == 3)
        {
            questText.text = "Quest Completed";
            questText.color = Color.green;
            questText.GetComponent<Shadow>().effectColor = Color.black;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(PlayerPrefs.GetInt("leva") == 0)
        {
            float distance = (player.transform.position - this.transform.position).magnitude;
            Material mate = this.GetComponentInChildren<MeshRenderer>().material;
            if (distance <= 5)
            {
                mate.SetFloat("_OutlineWidth", 0.1f);
                if (Input.GetKeyDown(KeyCode.F))
                {
                    infoPanel.SetActive(true);
                    infoText.text = "The lever is missing";
                    player.GetComponent<AudioSource>().PlayOneShot(missionSound, 0.7f);
                    leverToPickUp.SetActive(true);
                    PlayerPrefs.SetInt("leva", 1);
                    StartCoroutine(InfoPanelOff());
                }
            }
            else
            {
                mate.SetFloat("_OutlineWidth", 0f);
            }
        }
        else if(PlayerPrefs.GetInt("leva") == 1)
        {
            float distance = (player.transform.position - this.transform.position).magnitude;
            Material mate = this.GetComponentInChildren<MeshRenderer>().material;
            if (distance <= 5)
            {
                mate.SetFloat("_OutlineWidth", 0.1f);
                if (Input.GetKeyDown(KeyCode.F))
                {
                    player.GetComponent<Animator>().SetTrigger("sad");
                    infoPanel.SetActive(true);
                    infoText.text = "Find the missing lever";
                    StartCoroutine(InfoPanelOff());
                }
            }
            else
            {
                mate.SetFloat("_OutlineWidth", 0f);
            }
        }
        else if (PlayerPrefs.GetInt("leva") == 2)
        {
            float distance = (player.transform.position - this.transform.position).magnitude;
            Material mate = this.GetComponentInChildren<MeshRenderer>().material;
            if (distance <= 5)
            {
                mate.SetFloat("_OutlineWidth", 0.1f);
                if (Input.GetKeyDown(KeyCode.F))
                {
                    StartCoroutine(LevaInserita());
                }
            }
            else
            {
                mate.SetFloat("_OutlineWidth", 0f);
            }
        }
        else if (PlayerPrefs.GetInt("leva") == 3)
        {
            Material mate = this.GetComponentInChildren<MeshRenderer>().material;
            mate.SetFloat("_OutlineWidth", 0f);
        }

    }

    IEnumerator InfoPanelOff()
    {
        yield return new WaitForSeconds(2.2f);
        infoPanel.SetActive(false);
    }
    IEnumerator LevaInserita()
    {
        playerInput.enabled = false;
        leva.SetActive(true);
        leva.GetComponent<Animator>().SetTrigger("down");
        player.GetComponent<AudioSource>().PlayOneShot(leverSound, 0.7f);
        yield return new WaitForSeconds(1f);
        mainCam.GetComponent<Animator>().SetBool("cam1", true);
        yield return new WaitForSeconds(0.5f);
        player.GetComponent<AudioSource>().PlayOneShot(quakeSound, 0.7f);
        dustColonne.SetActive(true);
        colonne.GetComponent<Animator>().SetBool("up",true);
        yield return new WaitForSeconds(3f);
        mainCam.GetComponent<Animator>().SetBool("cam1", false);
        playerInput.enabled = true;
        PlayerPrefs.SetInt("leva", 3);
        this.GetComponent<SphereCollider>().enabled = false;
    }
}
