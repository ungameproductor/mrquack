using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    private GameObject player;
    private GameObject hand;
    private GameObject inventory;
    private Rigidbody rb;
    public float outlineValue;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        hand = GameObject.FindGameObjectWithTag("Hand");
        inventory = GameObject.FindGameObjectWithTag("Inventory");
        rb = this.gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 distance = (player.transform.position - this.gameObject.transform.position);
        if (distance.magnitude <= 6 && this.gameObject.tag == "Inter")
        {
            Material mate = this.GetComponent<MeshRenderer>().material;
            mate.SetFloat("_OutlineWidth", outlineValue);
            if (Input.GetKeyDown(KeyCode.F))
            {
                if (player.GetComponent<Animator>().GetBool("pick") == true)
                {
                    PickUpObject();
                    player.GetComponent<Animator>().SetTrigger("pickup");
                }
            }
        }
        else
        {
            Material mate = this.GetComponent<MeshRenderer>().material;
            mate.SetFloat("_OutlineWidth", 0f);
        }
    }

    public void PickUpObject()
    {
        this.transform.parent = inventory.transform;
        this.tag = "Fire";
        this.transform.position = hand.transform.position;
        this.GetComponent<MeshRenderer>().enabled = false;
        this.GetComponent<CapsuleCollider>().enabled = false;
        rb.useGravity = false;
    }
}
