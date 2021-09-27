using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterBoxEnergy : MonoBehaviour
{
    public AudioClip sound;
    private AudioSource audioSource;
    public GameObject energyX1, energyX5, energyX10;
    public GameObject objectAfterDestroy;
    public float y_PosEnergy;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            int i = Random.Range(1, 4);
            audioSource.PlayOneShot(sound, 1f);
            MeshDisable();
            Vector3 pos = new Vector3(transform.position.x, y_PosEnergy, transform.position.z);
            if (i == 1)
            {
                Instantiate(energyX1, pos, Quaternion.identity);
            }
            else if (i == 2)
            {
                Instantiate(energyX5, pos, Quaternion.identity);
            }
            else if (i == 3)
            {
                Instantiate(energyX10, pos, Quaternion.identity);
            }
            Instantiate(objectAfterDestroy, this.transform.position, Quaternion.identity);
            StartCoroutine(DestroyObject());
        }
    }
    private void MeshDisable()
    {
        MeshRenderer[] meshes = this.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshes)
        {
            mesh.enabled = false;
        }
        this.GetComponent<BoxCollider>().enabled = false;
    }
    IEnumerator DestroyObject()
    {
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}
