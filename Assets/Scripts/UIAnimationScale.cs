using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIAnimationScale : MonoBehaviour
{
    private GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        this.GetComponent<MeshRenderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = (player.transform.position - this.transform.position).magnitude;
        if(distance >= 25)
        {
            this.GetComponent<Animator>().SetBool("anim", false);
        }
        else if( distance < 25)
        {
            this.GetComponent<MeshRenderer>().enabled = true;
            this.GetComponent<Animator>().SetBool("anim",true);
        }
    }
}
