using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChickenScript : MonoBehaviour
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
        if(questManager.state == "day")
        {
            distance = (player.transform.position - this.transform.position).magnitude;
            if (state == "idle")
            {
                if (distance <= 2)
                {
                    anim.SetBool("Turn Head", true);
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
        yield return new WaitForSeconds(1f);
        anim.SetBool("Turn Head", false);
        yield return new WaitForSeconds(0.5f);
        GetComponent<AudioSource>().PlayOneShot(audioC, 0.4f);
        Rotate();
        yield return new WaitForSeconds(1f);
        anim.SetBool("Turn Head", false);
        anim.SetBool("Run", true);
        state = "run";
        yield return new WaitForSeconds(0.5f);
        state = "idle";
        anim.SetBool("Run", false);
    }
    private void Rotate()
    {
        // Determine which direction to rotate towards
        Vector3 targetDirection = player.transform.position - transform.position;

        // The step size is equal to speed times frame time.
        float singleStep = speed * Time.deltaTime;

        // Rotate the forward vector towards the target direction by one step
        Vector3 newDirection = Vector3.RotateTowards(transform.forward, targetDirection, singleStep, 0.0f);

        // Draw a ray pointing at our target in
        Debug.DrawRay(transform.position, newDirection, Color.red);

        // Calculate a rotation a step closer to the target and applies rotation to this object
        transform.rotation = Quaternion.LookRotation(newDirection);
    }
}
