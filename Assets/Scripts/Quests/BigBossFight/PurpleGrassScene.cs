using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PurpleGrassScene : MonoBehaviour
{
    public GameObject mainCamera;
    public GameObject purpleCam;
    private Animator anim;
    public string booleanVarMainCamera; // variabile booleana riferita al cambio della telecamera nell'Animator della main Camera.
    public bool interact;

    private Animator purpleAnimCam;
    private GameObject soundtrack;
    private AudioSource audio;
    public AudioClip battleBossSoundtrack;
    PlayerInput playerInput;
    private void Start()
    {
        anim = mainCamera.GetComponent<Animator>();
        purpleAnimCam = purpleCam.GetComponent<Animator>();
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack");
        audio = soundtrack.GetComponent<AudioSource>();
        interact = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && interact == false)
        {
            StartCoroutine(CameraGo());
            interact = true;
        }
    }
    IEnumerator CameraGo()
    {
        audio.clip = battleBossSoundtrack;
        audio.volume = 0.8f;
        audio.Play();
        playerInput.StopMovement();
        anim.SetBool(booleanVarMainCamera, true);
        purpleAnimCam.SetBool("go", true);
        yield return new WaitForSeconds(33f);
        purpleAnimCam.SetBool("go", false);
        yield return new WaitForSeconds(2f);
        anim.SetBool(booleanVarMainCamera, false);
        yield return new WaitForSeconds(1f);
        playerInput.PlayMovement();
    }
}
