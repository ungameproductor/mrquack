using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoxEnergy : MonoBehaviour
{

    public AudioClip sound;
    private AudioSource audioSource;
    public GameObject energyX1,energyX5,energyX10;
    public GameObject objectAfterDestroy;
    public GameObject objectAfterThunder;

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
        if (collision.gameObject.CompareTag("Fire") || collision.gameObject.CompareTag("Ice") || collision.gameObject.CompareTag("Thunder"))
        {
            int i = Random.Range(1, 4);
            audioSource.PlayOneShot(sound, 1F);
            MeshDisable();
            if (i == 1)
            {
                Instantiate(energyX1, this.gameObject.transform.position, Quaternion.identity);
            }
            else if (i == 2)
            {
                Instantiate(energyX5, this.gameObject.transform.position, Quaternion.identity);
            }
            else if (i == 3)
            {
                Instantiate(energyX10, this.gameObject.transform.position, Quaternion.identity);
            }
            Instantiate(objectAfterDestroy, this.transform.position, Quaternion.identity);
            Destroy(gameObject, 0.2f);
        }

        if (collision.gameObject.CompareTag("Player") && scene.buildIndex == 11)
        {
            int i = Random.Range(1, 4);
            audioSource.PlayOneShot(sound, 1f);
            MeshDisable();
            if (i == 1)
            {
                Instantiate(energyX1, this.gameObject.transform.position, Quaternion.identity);
            }
            else if (i == 2)
            {
                Instantiate(energyX5, this.gameObject.transform.position, Quaternion.identity);
            }
            else if (i == 3)
            {
                Instantiate(energyX10, this.gameObject.transform.position, Quaternion.identity);
            }
            Instantiate(objectAfterDestroy, this.transform.position, Quaternion.identity);
            Destroy(gameObject, 0.2f);
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.CompareTag("Thunder") || other.gameObject.CompareTag("Fire"))
        {
            int i = Random.Range(1, 4);
            audioSource.PlayOneShot(sound, 1F);
            MeshDisable();
            if (i == 1)
            {
                Instantiate(energyX1, this.gameObject.transform.position, Quaternion.identity);
            }
            else if (i == 2)
            {
                Instantiate(energyX5, this.gameObject.transform.position, Quaternion.identity);
            }
            else if (i == 3)
            {
                Instantiate(energyX10, this.gameObject.transform.position, Quaternion.identity);
            }
            Instantiate(objectAfterThunder, this.transform.position, Quaternion.identity);
            Destroy(gameObject, 0.2f);
        }
    }
    private void MeshDisable()
    {
        MeshRenderer[] meshes = this.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshes)
        {
            mesh.enabled = false;
        }
        this.GetComponent<BoxCollider>().enabled = false;
    }
}
