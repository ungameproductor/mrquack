using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Destructible : MonoBehaviour
{
    public AudioClip sound;
    private AudioSource audioSource;
    public GameObject effect;
    public GameObject objectAfterDestroy;
    public GameObject objectAfterThunder;
    [SerializeField] private bool isBox; 

    Scene scene;
    private void Awake()
    {
        scene = SceneManager.GetActiveScene();
    }

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();    
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Fire"))
        {
            audioSource.PlayOneShot(sound, 0.5f);
            MeshDisable();
            Vector3 positionSpawnEffect = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 2, gameObject.transform.position.z);
            Instantiate(effect, positionSpawnEffect, Quaternion.identity);
            Instantiate(objectAfterDestroy, this.transform.position, this.transform.rotation);
            Destroy(gameObject, 0.2f);
        }
        if(collision.gameObject.CompareTag("Player") && scene.buildIndex == 11)
        {
            audioSource.PlayOneShot(sound, 0.5f);
            MeshDisable();
            Vector3 positionSpawnEffect = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 2, gameObject.transform.position.z);
            Instantiate(effect, positionSpawnEffect, Quaternion.identity);
            Instantiate(objectAfterDestroy, this.transform.position, this.transform.rotation);
            Destroy(gameObject, 0.2f);
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.CompareTag("Fire") || other.gameObject.CompareTag("Thunder"))
        {
            audioSource.PlayOneShot(sound, 0.5f);
            MeshDisable();
            if(isBox)
                Instantiate(objectAfterDestroy, this.transform.position, this.transform.rotation);
            Instantiate(objectAfterThunder, this.transform.position, this.transform.rotation);
            Destroy(gameObject,0.2f);
        }
    }
    private void MeshDisable()
    {
            if (this.GetComponent<MeshCollider>())
            {
                this.GetComponent<MeshRenderer>().enabled = false;
                this.GetComponent<MeshCollider>().enabled = false;
            }
            else if (this.GetComponentInChildren<MeshCollider>())
            {
                this.GetComponentInChildren<MeshRenderer>().enabled = false;
                this.GetComponentInChildren<MeshCollider>().enabled = false;
            }
    }
}
