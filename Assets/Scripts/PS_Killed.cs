using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PS_Killed : MonoBehaviour
{
    public GameObject checkpoint1, checkpoint2, checkpoint3;
    public GameObject effectAfterHurt;
    public GameObject effectNull;
    public GameObject playerEffectAfterHurt;

    [Header("Audio")]
    private GameObject soundtrack;
    public AudioClip gameoverSound;
    public AudioClip quackSound;
    public AudioClip collisionSound;
    private AudioSource audioSource;

    [Header("Variable")]
    private bool tele;
    public bool infinityEffect;
    public int skinEffectNull;
    public int skin;
    public bool inCollision;
    public bool collisionFloor;

    public List<ParticleCollisionEvent> collisionEvents;
    private GameObject player;
    private GameManager gameManager;
    private PlayerInput playerInput;
    private ParticleSystem ps;
    private Checkpoint checkpoint;
    private Image fade;

    // Start is called before the first frame update
    void Start()
    {
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack");
        audioSource = GetComponent<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        inCollision = false;
        checkpoint = GameObject.FindGameObjectWithTag("Deathzone").GetComponent<Checkpoint>();
        fade = GameObject.Find("Fade").GetComponent<Image>();
        if (skin != PlayerPrefs.GetInt("Skin"))
            skin = PlayerPrefs.GetInt("Skin");
    }

    private void LateUpdate()
    {
        if (tele == true)
        {
            Teleport();
        }
    }
    void OnEnable()
    {
        ps = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();
        FindCheckpoint();
    }

    private void OnParticleCollision(GameObject other)
    {
        if (skin != skinEffectNull)
        {
            if (other.gameObject.CompareTag("Player") && PlayerPrefs.GetInt("Life") > 1 && inCollision == false)
            {
                inCollision = true;
                audioSource.PlayOneShot(collisionSound, 1f);
                StartCoroutine(FadeAndReturn());
            }
            else if (other.gameObject.CompareTag("Player") && inCollision == false)
            {
                inCollision = true;
                audioSource.PlayOneShot(collisionSound, 1f);
                StartCoroutine(FadeAndGoback());
            }
        }
        else if (skin == skinEffectNull && other.gameObject.CompareTag("Player"))
        {
            audioSource.PlayOneShot(collisionSound, 1f);
            GameObject target = GameObject.FindGameObjectWithTag("Head");
            Instantiate(effectNull, target.transform.TransformPoint(Vector3.zero), Quaternion.identity);
            if(infinityEffect == false)
                Invoke(nameof(DestroyGamObject), 2);
        }

        if(other.gameObject.CompareTag("Floor") && collisionFloor == true && inCollision == false)
        {

            int numCollisionEvents = ps.GetCollisionEvents(other, collisionEvents);

            int i = 0;

            while (i < numCollisionEvents)
            {
                    Vector3 pos = collisionEvents[i].intersection;
                    Instantiate(effectAfterHurt, pos, Quaternion.identity);
                    i++;
            }

            if (infinityEffect == false)
                Invoke(nameof(DestroyGamObject), 2);
        }
    }

    IEnumerator FadeAndReturn()
    {
        GameObject head = GameObject.FindGameObjectWithTag("Head");
        Instantiate(playerEffectAfterHurt, head.transform.position, Quaternion.identity);
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("die");
        HurtScript hurtscript = player.GetComponent<HurtScript>();
        hurtscript.isHurt = true;
        StartCoroutine(hurtscript.HurtRoutine());
        yield return new WaitForSeconds(2f);
        FadeIn();
        yield return new WaitForSeconds(2f);
        playerInput.LoseLife(1);
        tele = true;
        FindCheckpoint();
        yield return new WaitForSeconds(2f);
        tele = false;
        inCollision = false;
        FadeOut();
        yield return new WaitForSeconds(2f);
        if (infinityEffect == false)
            Destroy(this.gameObject);
    }
    
    private void FindCheckpoint()
    {
        checkpoint1 = GameObject.Find("Point of Check/check1");
        checkpoint2 = GameObject.Find("Point of Check/check2");
        checkpoint3 = GameObject.Find("Point of Check/check3");
    }
    public void Teleport()
    {
        if (checkpoint1 != null)
        {
            player.transform.position = checkpoint1.transform.position;
        }
        else if (checkpoint2 != null)
        {
            player.transform.position = checkpoint2.transform.position;
        }
        else if (checkpoint3 != null)
        {
            player.transform.position = checkpoint3.transform.position;
        }
    }
    IEnumerator FadeAndGoback()
    {
        GameObject head = GameObject.FindGameObjectWithTag("Head");
        Instantiate(playerEffectAfterHurt, head.transform.position, Quaternion.identity);
        Animator anim = player.GetComponent<Animator>();
        anim.SetTrigger("die");
        HurtScript hurtscript = player.GetComponent<HurtScript>();
        hurtscript.isHurt = true;
        StartCoroutine(hurtscript.HurtRoutine());
        yield return new WaitForSeconds(2f);
        FadeIn();
        playerInput.LoseLife(1);
        yield return new WaitForSeconds(1f);
        inCollision = false;
        gameManager.CursorOn();
        checkpoint.OpenGameOverPanel();
        gameManager.StopTime();
        yield return new WaitForSeconds(2f);
        if (infinityEffect == false)
            Destroy(this.gameObject);
    }
    public void FadeIn()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(1, 1.5f, false);
    }
    public void FadeOut()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(0, 1.5f, false);
    }
    private void DestroyGamObject()
    {
        Destroy(this.gameObject);
    }
}
