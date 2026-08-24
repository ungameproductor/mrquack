using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeathByHurt : MonoBehaviour
{
    public Transform checkpoint1, checkpoint2, checkpoint3;
    public GameObject soundtrack;
    private GameObject player;
    public AudioClip gameoverSound;
    public AudioClip quackSound;
    public AudioClip hurtSound;

    [Header("GameObject")]
    public GameObject hurtEffect;
    private GameObject targetHurt;
    public string animTriggerName; // Set trigger dell'animazione dopo la morte.

    [Header("Boolean")]
    private bool tele;
    public bool activeCheckpoint1;
    public bool activeCheckpoint2;
    public bool activeCheckpoint3;

    [Header("UI")]
    public GameObject gameoverPanel;
    public Image fade;

    GameManager gameManager;
    PlayerInput playerInput;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        targetHurt = GameObject.FindGameObjectWithTag("Head");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    private void LateUpdate()
    {
        if (tele == true)
        {
            Teleport();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && PlayerPrefs.GetInt("Life") > 1)
        {
            StartCoroutine(FadeAndReturn());
        }
        else if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(FadeAndGoback());
        }
    }
    IEnumerator FadeAndReturn()
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        Instantiate(hurtEffect, targetHurt.transform.position, Quaternion.identity);
        player.GetComponent<AudioSource>().PlayOneShot(hurtSound,0.7f);
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger(animTriggerName);
        yield return new WaitForSeconds(1f);
        FadeIn();
        yield return new WaitForSeconds(2f);
        playerInput.LoseLife(1);
        tele = true;
        soundtrack.GetComponent<AudioSource>().PlayOneShot(quackSound, 0.8f);
        yield return new WaitForSeconds(2f);
        tele = false;
        this.gameObject.GetComponent<BoxCollider>().enabled = true;
        FadeOut();
    }
    public void Teleport()
    {
        if (checkpoint1.gameObject.activeSelf == true)
        {
            player.transform.position = checkpoint1.transform.position;
        }
        else if (checkpoint2.gameObject.activeSelf == true)
        {
            player.transform.position = checkpoint2.transform.position;
        }
        else if (checkpoint3.gameObject.activeSelf == true)
        {
            player.transform.position = checkpoint3.transform.position;
        }
    }
    IEnumerator FadeAndGoback()
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger(animTriggerName);
        yield return new WaitForSeconds(1f);
        FadeIn();
        playerInput.LoseLife(1);
        soundtrack.GetComponent<AudioSource>().PlayOneShot(gameoverSound, 0.8f);
        yield return new WaitForSeconds(1f);
        gameManager.CursorOn();
        gameoverPanel.SetActive(true);
        this.gameObject.GetComponent<BoxCollider>().enabled = true;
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
    public void ControlCheckpoint()
    {
        if (checkpoint1)
        {
            activeCheckpoint1 = true;
            activeCheckpoint2 = false;
            activeCheckpoint3 = false;
        }
        if (checkpoint2)
        {
            activeCheckpoint2 = true;
            activeCheckpoint1 = false;
            activeCheckpoint3 = false;
        }
        if (checkpoint3)
        {
            activeCheckpoint3 = true;
            activeCheckpoint2 = false;
            activeCheckpoint1 = false;
        }
    }
}
