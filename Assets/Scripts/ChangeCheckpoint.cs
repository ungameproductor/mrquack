using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ChangeCheckpoint : MonoBehaviour
{
    public GameObject checkpoint1,checkpoint2,checkpoint3;
    public Text infoText;
    public GameObject infoPanel;
    private GameObject player;
    public AudioClip collect;
    private bool check;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        check = false;
    }

    void LateUpdate()
    {
        this.transform.Rotate(0, 0, 5, Space.Self);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            if(check == false)
            {
                check = true;
                this.gameObject.GetComponent<Animator>().SetTrigger("collect");
                player.GetComponent<AudioSource>().PlayOneShot(collect, 0.7f);
                StartCoroutine(WaitAndDelete());
            }
        }
    }
    IEnumerator WaitAndDelete()
    {
        infoPanel.SetActive(true);
        infoText.text = "Checkpoint".ToString();
        checkpoint1.SetActive(true);
        checkpoint2.SetActive(false);
        checkpoint3.SetActive(false);
        yield return new WaitForSeconds(2.2f);
        infoPanel.SetActive(false);
        Destroy(this.gameObject);
    }
}
