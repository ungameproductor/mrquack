using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    private GameObject player;
    public float speed;
    public Transform explosionPrefab;
    private Vector3 direction;
    public AudioClip effectSound;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        direction = player.transform.forward;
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
        if(!collision.gameObject.CompareTag("Player") && this.GetComponent<MoveForward>() == enabled)
        {
            player.GetComponent<AudioSource>().PlayOneShot(effectSound, 0.5f);
            ContactPoint contact = collision.contacts[0];
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, contact.normal);
            Vector3 position = contact.point;
            Debug.Log("collider with" + contact + collision.ToString());
            Instantiate(explosionPrefab, position, rotation);
            Destroy(gameObject);
        }
    }
}
