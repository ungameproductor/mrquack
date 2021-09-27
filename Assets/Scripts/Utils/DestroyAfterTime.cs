using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    public float time;
    public bool addEffect;
    public GameObject effectAfterDestroy;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Timer());
    }

    IEnumerator Timer()
    {
        yield return new WaitForSeconds(time);
        if (addEffect == true)
        {
            Instantiate(effectAfterDestroy, this.gameObject.transform.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
}
