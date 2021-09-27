using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class IronGateQuest : MonoBehaviour
{
    public Flowchart bobFlowchart;
    public Flowchart irongateFlowchart;
    private GameManager gameManager;
    private PlayerInput playerInput;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;
    public Image Fade;

    [Header("Sound")]
    public AudioSource effectAudiosource;
    public AudioClip barrelsSound;
    public AudioClip explosionSound;
    public AudioClip confirm;

    [Header("GameObject")]
    private GameObject player;
    private GameObject mainCam;
    public GameObject irongateCam;
    public GameObject irongateDestroyed;
    public GameObject irongate;
    public GameObject barrelsToExplode;
    public GameObject dustEffect;
    public GameObject bob;

    [Header("Bob's Ability")]
    public GameObject chargeAttack;
    public GameObject firebomb;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");

        ResetQuest();
    }

    public void ResetQuest()
    {
        barrelsToExplode.SetActive(false);
        irongateDestroyed.SetActive(false);
        irongate.SetActive(true);
        chargeAttack.SetActive(false);
        firebomb.SetActive(false);
        irongateFlowchart.gameObject.SetActive(false);
        infoPanel.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && bobFlowchart.GetBooleanVariable("questDone")== true)
        {
            StartCoroutine(SceneIronGate());
        }
    }
    public void Talking()
    {
        playerInput.StopMovement();
        playerInput.enabled = false;
        gameManager.CursorOn();
    }
    public void EndTalking()
    {
        playerInput.PlayMovement();
        playerInput.enabled = true;
        gameManager.CursorOff();
    }
    IEnumerator SceneIronGate()
    {
        Talking();
        yield return new WaitForSeconds(1f);
        mainCam.GetComponent<Animator>().SetBool("irongateCam", true);
        yield return new WaitForSeconds(1f);
        irongateFlowchart.gameObject.SetActive(true);
    }
    public void BarrelActive()
    {
        StartCoroutine(BarrelsAndZoom());
    }
    IEnumerator BarrelsAndZoom()
    {
        irongateCam.GetComponent<Animator>().SetBool("gate", true);
        yield return new WaitForSeconds(1f);
        Instantiate(dustEffect, barrelsToExplode.transform.position, Quaternion.identity);
        barrelsToExplode.SetActive(true);
        effectAudiosource.PlayOneShot(barrelsSound, 1f);
        yield return new WaitForSeconds(1f);
        irongateCam.GetComponent<Animator>().SetBool("gate", false);
    }

    public void AttackAndExplosion()
    {
        StartCoroutine(SceneExplosion());
    }
    IEnumerator SceneExplosion()
    {
        irongateCam.GetComponent<Animator>().SetBool("bob", true);
        yield return new WaitForSeconds(1f);
        bob.GetComponent<Animator>().SetTrigger("back");
        yield return new WaitForSeconds(1f);
        bob.GetComponent<Animator>().SetTrigger("attack");
        Charge();
        yield return new WaitForSeconds(4f);
        Attack();
        yield return new WaitForSeconds(2f);
        bob.GetComponent<Animator>().SetTrigger("back");
        yield return new WaitForSeconds(2.5f);
        ExplosiveObject[] explosiveObjects = barrelsToExplode.GetComponentsInChildren<ExplosiveObject>();
        foreach (ExplosiveObject explosive in explosiveObjects)
        {
            explosive.FireOn();
        }
        yield return new WaitForSeconds(4f);
        effectAudiosource.PlayOneShot(explosionSound, 1f);
        irongate.SetActive(false);
        irongateDestroyed.SetActive(true);
        Instantiate(dustEffect, irongateDestroyed.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1f);
        irongateCam.GetComponent<Animator>().SetBool("bob", false);
        yield return new WaitForSeconds(1f);
        mainCam.GetComponent<Animator>().SetBool("irongateCam", false);
    }


    public void DeleteScene()
    {
        bob.SetActive(false);
        this.gameObject.SetActive(false);
    }

    public void FinishQuest()
    {
        StartCoroutine(Finish());
    }
    IEnumerator Finish()
    {
        infoPanel.SetActive(true);
        infoText.text = "the irong gate is broken!";
        effectAudiosource.PlayOneShot(confirm, 1f);
        yield return new WaitForSeconds(1f);
        questText.text = "Quest Completed";
        questText.color = Color.green;
        questText.GetComponent<Shadow>().effectColor = Color.black;
        yield return new WaitForSeconds(1f);
        infoPanel.SetActive(false);
    }
    public void Charge()
    {
        chargeAttack.SetActive(true);
    }
    public void Attack()
    {
        firebomb.SetActive(true);
    }
}
