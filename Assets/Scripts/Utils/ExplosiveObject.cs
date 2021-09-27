using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosiveObject : MonoBehaviour
{
    [Header("GameObject")]
    public GameObject explosionPrefab;
    public GameObject prefabAfterExplode;
    public GameObject sparksEffectOnGameObject;

    [Header("Variables")]
    public float timeToExplode;
    public AudioClip burnSound;
    private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        sparksEffectOnGameObject.SetActive(false);    
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Fire"))
        {
            StartCoroutine(ExplosionTime());
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.CompareTag("Thunder"))
        {
            StartCoroutine(ExplosionTime());
        }
    }

    public void FireOn()
    {
        StartCoroutine(ExplosionTime());
    }
    IEnumerator ExplosionTime()
    {
        sparksEffectOnGameObject.SetActive(true);
        audioSource.PlayOneShot(burnSound,1f);
        yield return new WaitForSeconds(timeToExplode);
        MeshRenderer[] meshs = gameObject.GetComponentsInChildren<MeshRenderer>();
        foreach(MeshRenderer mesh in meshs)
        {
            mesh.enabled = false;
        }
        sparksEffectOnGameObject.SetActive(false);
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(0.2f);
        Instantiate(prefabAfterExplode, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1f);
        Destroy(this.gameObject);
    }
}
