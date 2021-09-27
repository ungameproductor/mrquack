using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GolemQuest : MonoBehaviour
{
    public GameObject enemyPanel;
    public GameObject golem;
    public GameObject evokeEffect;
    public bool contact;
    private GameObject player;
    private PlayerInput playerInput;
    private GameObject mainCam;
    private Animator animCam;

    private AudioSource soundtrack;
    public AudioClip soundtrackSound,bossSoundtrack;

    private void Awake()
    {
        contact = false;
        golem.SetActive(false);
        evokeEffect.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        animCam = mainCam.GetComponent<Animator>();
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack").GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (contact == true && golem == null)
        {
            enemyPanel.SetActive(false);
            soundtrack.clip = soundtrackSound;
            soundtrack.Play();
            Invoke(nameof(DestroyScript),1f);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && contact == false)
        {
            StartCoroutine(Scene());
        }
    }
    IEnumerator Scene()
    {
        playerInput.StopMovement();
        yield return new WaitForSeconds(1f);
        animCam.SetBool("boss", true);
        soundtrack.clip = bossSoundtrack;
        soundtrack.Play();
        yield return new WaitForSeconds(2f);
        enemyPanel.SetActive(true);
        evokeEffect.SetActive(true);
        golem.SetActive(true);
        contact = true;
        yield return new WaitForSeconds(2f);
        Golem golemScript = golem.GetComponentInChildren<Golem>();
        golemScript.state = "stand";
        yield return new WaitForSeconds(3f);
        golemScript.Growl();
        yield return new WaitForSeconds(2f);
        animCam.SetBool("boss", false);
        yield return new WaitForSeconds(2f);
        playerInput.PlayMovement();
    }
    private void DestroyScript()
    {
        Destroy(this.gameObject);
    }
}
