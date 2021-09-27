using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveObjectToDirection : MonoBehaviour
{
    public float speed;
    public Vector3 direction;
    public GameObject explosionPrefab;
    public AudioClip effectSound;

    void LateUpdate()
    {
        Shot();
    }

    public void Shot()
    {
        this.gameObject.transform.Translate(direction * speed * Time.deltaTime);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GetComponent<AudioSource>().PlayOneShot(effectSound, 0.5f);
            Instantiate(explosionPrefab, gameObject.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
