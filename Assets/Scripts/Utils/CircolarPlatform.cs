using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircolarPlatform : MonoBehaviour
{
    [Header("GameObjects")]
    public ParticleSystem ps;
    public GameObject lux;

    [Header("Variables")]
    public bool interact;
    public float speed;
    public Transform target;
    public Transform restartPos;

    private AudioSource audioSource;
    private Rotate rotate;
    // Start is called before the first frame update
    void Start()
    {
        interact = false;
        rotate = GetComponent<Rotate>();
        audioSource = GetComponent<AudioSource>();
        ps.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if(interact == true)
        {
            gameObject.transform.position = Vector3.MoveTowards(transform.position, target.TransformPoint(Vector3.zero), speed * Time.deltaTime);
            rotate.speed = 5;
        }
        else if(interact == false && this.gameObject.transform.position != restartPos.TransformPoint(Vector3.zero))
        {
            if(this.gameObject.transform.position != target.TransformPoint(Vector3.zero))
            {
                gameObject.transform.position = Vector3.MoveTowards(transform.position, restartPos.TransformPoint(Vector3.zero), speed * Time.deltaTime);
                rotate.speed = -5;
            }
            else
            {
                gameObject.transform.position = Vector3.MoveTowards(transform.position, restartPos.TransformPoint(Vector3.zero), speed * Time.deltaTime);
                rotate.speed = 0;
            }

        }
        else if(this.gameObject.transform.position == restartPos.TransformPoint(Vector3.zero))
        {
            DisableLux();
            audioSource.Stop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && interact == false)
        {
            audioSource.Play();
            ps.Play();
            EnableLux();
            interact = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ps.Stop();
            interact = false;
        }
    }
    private void EnableLux()
    {
        MeshRenderer mesh = lux.GetComponent<MeshRenderer>();
        Material mate = mesh.material;
        mate.EnableKeyword("_EMISSION");
    }
    private void DisableLux()
    {
        MeshRenderer mesh = lux.GetComponent<MeshRenderer>();
        Material mate = mesh.material;
        mate.DisableKeyword("_EMISSION");
    }
}
