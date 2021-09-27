using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Energy : MonoBehaviour
{
    PlayerInput playerInput;
    GameManager game;
    private GameObject player;
    private GameObject target;
    private AudioSource audioSource;
    public AudioClip sound;
    public GameObject effect;
    public int value;

    Scene scene;
    private void Awake()
    {
        scene = SceneManager.GetActiveScene();
    }
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        game = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        audioSource = GetComponent<AudioSource>();
        target = GameObject.FindGameObjectWithTag("Head");
    }

    // Update is called once per frame
    void Update()
    {
        float distance = (target.transform.position - this.transform.position).magnitude;
        if(scene.buildIndex == 11)
        {
            if (distance <= 40)
            {
                Vector3 direction = (target.transform.position - this.transform.position);
                this.transform.Translate(direction * 0.1f, Space.World);
            }
        }
        else
        {
            if (distance <= 8)
            {
                Vector3 direction = (target.transform.position - this.transform.position);
                this.transform.Translate(direction * 0.1f, Space.World);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(DestroyEnergy());
        }
    }
    IEnumerator DestroyEnergy()
    {
        Instantiate(effect, target.transform.position, Quaternion.identity);
        gameObject.GetComponent<Animator>().SetTrigger("collect");
        audioSource.PlayOneShot(sound, 0.25f);
        game.energy += value;
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }

}
