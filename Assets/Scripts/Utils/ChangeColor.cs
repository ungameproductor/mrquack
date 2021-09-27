using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    public Material[] materials;
    public int x;
    MeshRenderer meshRenderer;
    public bool change;
    void Start()
    {
        x = 0;
        change = false;
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = materials[x];
    }
    void Update()
    {
        if(change == false)
        {
            x = Random.Range(0, materials.Length);
            meshRenderer.sharedMaterial = materials[x];
            StartCoroutine(Wait());
        }
    }
    IEnumerator Wait()
    {
        change = true;
        yield return new WaitForSeconds(3);
        change = false;
    }
}
