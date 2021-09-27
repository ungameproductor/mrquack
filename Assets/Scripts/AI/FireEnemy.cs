using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireEnemy : MonoBehaviour
{
    [Header("GameObject & Effects")]
    public GameObject effectAfterDestroy;
    private GameObject deathZone;
    public float speed;
    public Vector3 target;

    PlayerInput playerInput;
    private GameObject player;
   
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Head");
        deathZone = GameObject.FindGameObjectWithTag("Deathzone");
        playerInput = player.GetComponent<PlayerInput>();
        target = (player.transform.position - gameObject.transform.position).normalized;
    }
    private void FixedUpdate()
    {
        this.transform.Translate(target * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Player" && other.gameObject.tag !="Enemy")
        {
            Instantiate(effectAfterDestroy, this.gameObject.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        if (other.gameObject.tag == "Player")
        {
           Instantiate(effectAfterDestroy, this.gameObject.transform.position, Quaternion.identity);
           Destroy(gameObject);
        }
    }
}
