using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveToTarget : MonoBehaviour
{
    public float speed;
    public Transform explosionPrefab;
    private Vector3 direction;
    public AudioClip effectSound;
    public GameObject target;
    private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if(target != null)
            direction = (target.transform.position - this.gameObject.transform.position).normalized;       
        else
            direction = this.gameObject.transform.forward;
    }

    // Update is called once per frame
    void Update()
    {
        Shot();
    }
    public void Shot()
    {
        this.gameObject.transform.Translate(direction * speed * Time.deltaTime);
    }
    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player") && this.GetComponent<MoveToTarget>() == enabled)
        {
            audioSource.PlayOneShot(effectSound, 1f);
            ContactPoint contact = collision.contacts[0];
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, contact.normal);
            Vector3 position = contact.point;
            Debug.Log("collider with" + contact + collision.ToString());
            Instantiate(explosionPrefab, position, rotation);
            Destroy(gameObject);
        }
    }
}
