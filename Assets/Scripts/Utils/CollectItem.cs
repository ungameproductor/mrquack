using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CollectItem : MonoBehaviour
{
    public string namePlayerpref;
    public string textForInfo;
    public bool collect;
    public int valuePlayerpref;
    public string nameAnimation;
    private AudioSource audioSource;
    private Animator anim;
    public GameObject infoPanel;
    private Text infotext;
    public ParticleSystem ps;
    // Start is called before the first frame update
    void Awake()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        infotext = infoPanel.GetComponentInChildren<Text>();
        infoPanel.SetActive(false);
        collect = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && collect == false)
        {
            StartCoroutine(Coroutine());
            collect = true;
        }
    }
    IEnumerator Coroutine()
    {
        PlayerPrefs.SetInt(namePlayerpref, valuePlayerpref);
        anim.SetTrigger(nameAnimation);
        audioSource.Play();
        yield return new WaitForSeconds(0.2f);
        infoPanel.SetActive(true);
        infotext.text = textForInfo.ToString();
        yield return new WaitForSeconds(1f);
        ps.Stop();
        yield return new WaitForSeconds(2f);
        infoPanel.SetActive(false);
        yield return new WaitForSeconds(1f);
        Destroy(this.gameObject);
    }
}
