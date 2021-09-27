using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ChickScript : MonoBehaviour
{
    private GameObject player;
    private Animator anim;
    private float distance;
    private string state;
    public float speed;
    public AudioClip audioC;

    private QuestManager questManager;
    // Start is called before the first frame update
    void Start()
    {
        questManager = GameObject.FindGameObjectWithTag("QuestManager").GetComponent<QuestManager>();
        player = GameObject.FindGameObjectWithTag("Player");
        anim = this.GetComponent<Animator>();
        state = "idle";
    }

    // Update is called once per frame
    void Update()
    {
        if (questManager.state == "day")
        {
            distance = (player.transform.position - this.transform.position).magnitude;
            if (state == "idle")
            {
                if (distance <= 2)
                {
                    anim.SetTrigger("Jump");
                    StartCoroutine(GoAway());
                }
            }
            if (state == "run")
            {
                Vector3 dir = this.transform.position - player.transform.position;
                this.transform.Translate(dir * speed * Time.deltaTime);
            }
        }
    }
    IEnumerator GoAway()
    {
        GetComponent<AudioSource>().PlayOneShot(audioC, 0.4f);
        Vector3 eul = player.transform.rotation.eulerAngles;
        this.transform.Rotate(eul, Space.Self);
        yield return new WaitForSeconds(0.5f);
        anim.SetBool("Run", true);
        state = "run";
        yield return new WaitForSeconds(0.5f);
        state = "idle";
        anim.SetBool("Run", false);
    }
}
