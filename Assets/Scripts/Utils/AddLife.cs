using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AddLife : MonoBehaviour
{
    public float x, y, z; // angoli rotazione
    public AudioClip sound;
    private Animator anim;
    private AudioSource source;
    private GameObject player;
    private Scene scene;
    private void Awake()
    {
        scene = SceneManager.GetActiveScene();
    }
    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        source = this.GetComponent<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(x, y, z, Space.Self);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            StartCoroutine(Dead());
        }
    }
    IEnumerator Dead()
    {
        if(scene.buildIndex != 11)
        {
            PlayerInput playerInput = player.GetComponent<PlayerInput>();
            playerInput.AddLife();
        }
        else
        {
            WaterBoat waterBoat = player.GetComponent<WaterBoat>();
            waterBoat.AddLife();
        }
        source.PlayOneShot(sound, 0.7f);
        anim.SetTrigger("collect");
        GetComponent<SphereCollider>().enabled = false;
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
