using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderBallScript : MonoBehaviour
{
    private GameObject player;
    public float speed;
    private Vector3 direction;
    public GameObject castEffect;

    public float timeToExplode;
    private bool stopMovement;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        direction = player.transform.forward;
        stopMovement = false;
        StartCoroutine(Shot());
    }

    // Update is called once per frame
    void Update()
    {
        if (stopMovement == false)
        {
            this.gameObject.transform.Translate(direction * speed * Time.deltaTime);
        }
    }
    IEnumerator Shot()
    {
        yield return new WaitForSeconds(timeToExplode);
        stopMovement = true;
        yield return new WaitForSeconds(0.5f);
        Instantiate(castEffect, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        ContactPoint contact = collision.contacts[0];
        Quaternion rot = Quaternion.FromToRotation(Vector3.up, contact.normal);
        Vector3 pos = contact.point;
        Instantiate(castEffect, pos, rot);
        Destroy(gameObject);
    }
}
