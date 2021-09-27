using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Egg : MonoBehaviour
{
    private GameObject player;
    private PlayerInput playerInput;
    private WaterBoat waterBoat;
    private GameObject eggPanel;

    public AudioClip sound;
    private Scene scene;

    private void Awake()
    {
        scene = SceneManager.GetActiveScene();
    }
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        eggPanel = GameObject.FindGameObjectWithTag("EggPanel");
        if (scene.buildIndex == 11)
            waterBoat = player.GetComponent<WaterBoat>();
        else
            playerInput = player.GetComponent<PlayerInput>();
        eggPanel.GetComponent<Animator>().SetBool("active", false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(DestroyEgg());
        }
    }
    IEnumerator DestroyEgg()
    {
        gameObject.GetComponent<BoxCollider>().enabled = false;
        eggPanel.GetComponent<Animator>().SetBool("active", true);
        gameObject.GetComponent<Animator>().SetTrigger("collect");
        player.GetComponent<AudioSource>().PlayOneShot(sound, 0.5f);
        yield return new WaitForSeconds(0.5f);
        if (scene.buildIndex == 11)
            waterBoat.egg++;
        else
            playerInput.egg++;
        ParticleSystem part = gameObject.GetComponentInChildren<ParticleSystem>();
        part.Stop();
        yield return new WaitForSeconds(1.5f);
        EggPanelDisable();
        Destroy(gameObject);
    }
    private void EggPanelDisable()
    {
        eggPanel.GetComponent<Animator>().SetBool("active", false);
    }
}
