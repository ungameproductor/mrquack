using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tornado : MonoBehaviour
{
    private GameObject player;
    public float speed;
    private Vector3 direction;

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
}
