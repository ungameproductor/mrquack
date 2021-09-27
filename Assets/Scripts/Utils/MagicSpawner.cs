using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicSpawner : MonoBehaviour
{
    public GameObject obejctToSpawner;
    public Transform position;
    public float TimeToSpawn;
    private bool isActive;

    // Update is called once per frame
    void LateUpdate()
    {
        if (isActive == false)
        {
            StartCoroutine(Spawn());
        }
    }
    IEnumerator Spawn()
    {
        isActive = true;
        Instantiate(obejctToSpawner, position.position, position.rotation);
        yield return new WaitForSeconds(TimeToSpawn);
        isActive = false;
    }
}
