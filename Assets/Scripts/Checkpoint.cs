using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Checkpoint : MonoBehaviour
{
    public Transform checkpoint1,checkpoint2,checkpoint3;
    public GameObject soundtrack;
    private GameObject player;
    GameManager gameManager;
    PlayerInput playerInput;
    public AudioClip gameoverSound;
    public AudioClip quackSound;
    public GameObject effectAfterDeath, effectAfterDeath2, effectAfterDeath3;

    [Header("Boolean")]
    public bool tele;
    public bool activeCheckpoint1;
    public bool activeCheckpoint2;
    public bool activeCheckpoint3;

    [Header("UI")]
    public GameObject gameoverPanel;
    public Image fade;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    private void LateUpdate()
    {
        if(tele == true)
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

    public void DamagePlayer()
    {
        if (PlayerPrefs.GetInt("Life") > 1)
        {
            StartCoroutine(FadeAndReturn());
        }
        else
        {
            StartCoroutine(FadeAndGoback());
        }
    }
    public void DamagePlayer2()
    {
        if (PlayerPrefs.GetInt("Life") > 1)
        {
            StartCoroutine(FadeAndReturn2());
        }
        else
        {
            StartCoroutine(FadeAndGoback2());
        }
    }
    public void DamagePlayer3()
    {
        if (PlayerPrefs.GetInt("Life") > 1)
        {
            StartCoroutine(FadeAndReturn3());
        }
        else
        {
            StartCoroutine(FadeAndGoback3());
        }
    }
    IEnumerator FadeAndReturn()
    {
        GameObject target = GameObject.FindGameObjectWithTag("Head");
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("death");
        Instantiate(effectAfterDeath, target.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        this.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        FadeIn();
        yield return new WaitForSeconds(1.5f);
        playerInput.LoseLife(1);
        tele = true;
        soundtrack.GetComponent<AudioSource>().PlayOneShot(quackSound, 0.8f);
        yield return new WaitForSeconds(2f);
        tele = false;
        this.GetComponent<BoxCollider>().enabled = true;
        FadeOut();
    }
    IEnumerator FadeAndReturn2()
    {
        GameObject target = GameObject.FindGameObjectWithTag("Head");
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("death");
        Instantiate(effectAfterDeath2, target.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        this.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        FadeIn();
        yield return new WaitForSeconds(1.5f);
        playerInput.LoseLife(1);
        tele = true;
        soundtrack.GetComponent<AudioSource>().PlayOneShot(quackSound, 0.8f);
        yield return new WaitForSeconds(2f);
        tele = false;
        this.GetComponent<BoxCollider>().enabled = true;
        FadeOut();
    }
    IEnumerator FadeAndReturn3()
    {
        GameObject target = GameObject.FindGameObjectWithTag("Head");
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("death");
        Instantiate(effectAfterDeath3, target.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        this.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        FadeIn();
        yield return new WaitForSeconds(1.5f);
        playerInput.LoseLife(1);
        tele = true;
        soundtrack.GetComponent<AudioSource>().PlayOneShot(quackSound, 0.8f);
        yield return new WaitForSeconds(2f);
        tele = false;
        this.GetComponent<BoxCollider>().enabled = true;
        FadeOut();
    }
    public void Teleport()
    {
        GameObject play = GameObject.FindGameObjectWithTag("Player");
        if (checkpoint1.gameObject.activeSelf == true)
        {
            play.transform.position = checkpoint1.transform.position;
        }
        else if (checkpoint2.gameObject.activeSelf == true)
        {
            play.transform.position = checkpoint2.transform.position;
        }
        else if (checkpoint3.gameObject.activeSelf == true)
        {
            play.transform.position = checkpoint3.transform.position;
        }
    }
    IEnumerator FadeAndGoback()
    {
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("die");
        Instantiate(effectAfterDeath, player.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        this.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        FadeIn();
        playerInput.LoseLife(1);
        soundtrack.GetComponent<AudioSource>().PlayOneShot(gameoverSound, 0.8f);
        yield return new WaitForSeconds(3f);
        gameManager.CursorOn();
        gameoverPanel.SetActive(true);
        gameManager.StopTime();
        this.GetComponent<BoxCollider>().enabled = true;
    }
    IEnumerator FadeAndGoback2()
    {
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("die");
        Instantiate(effectAfterDeath2, player.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        this.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        FadeIn();
        playerInput.LoseLife(1);
        soundtrack.GetComponent<AudioSource>().PlayOneShot(gameoverSound, 0.8f);
        yield return new WaitForSeconds(3f);
        gameManager.CursorOn();
        gameoverPanel.SetActive(true);
        gameManager.StopTime();
        this.GetComponent<BoxCollider>().enabled = true;
    }
    IEnumerator FadeAndGoback3()
    {
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("die");
        Instantiate(effectAfterDeath3, player.transform.TransformPoint(Vector3.zero), Quaternion.identity);
        this.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        FadeIn();
        playerInput.LoseLife(1);
        soundtrack.GetComponent<AudioSource>().PlayOneShot(gameoverSound, 0.8f);
        yield return new WaitForSeconds(3f);
        gameManager.CursorOn();
        gameoverPanel.SetActive(true);
        gameManager.StopTime();
        this.GetComponent<BoxCollider>().enabled = true;
    }
    public void FadeIn()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(1, 1, false);
    }
    public void FadeOut()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(0, 1, false);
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

    public void OpenGameOverPanel()
    {
        gameoverPanel.SetActive(true);
    }
    public void CloseGameOverPanel()
    {
        gameoverPanel.SetActive(false);
    }
}
