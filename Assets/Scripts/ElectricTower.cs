using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricTower : MonoBehaviour
{
    [Header("Components")]
    [SerializeField]private GameObject[] emissionObjects;
    public GameObject audio;
    private AudioSource audioSource;
    [SerializeField] private GameObject[] effects;
    public GameObject[] lines;
    public GameObject[] energies;
    private BoxCollider boxCollider;

    [Header("Variables")]
    private bool active;
    private bool switchato;
    public string state;
    public float distance;
    public float timeToSwitch;
    private GameObject player;
    private PlayerInput playerInput;
    public bool contatto;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
        audioSource = audio.GetComponent<AudioSource>();
        active = false;
        boxCollider = GetComponent<BoxCollider>();
        switchato = false;
        TurnOff();
        state = "off";
    }

    // Update is called once per frame
    void Update()
    {
        distance = (player.transform.position - this.transform.position).magnitude;

        if (distance <= 40)
        {
            active = true;
        }
        else
        {
            active = false;
            TurnOff();
        }

        if(active == true)
        {
            if(state == "off" && switchato == false)
            {
                TurnOn();
                switchato = true;
                StartCoroutine(SwitchOnOff());
            }
            else if (state == "on" && switchato == false)
            {
                TurnOff();
                switchato = true;
                StartCoroutine(SwitchOnOff());
            }
        }
    }

    public void TurnOn()
    {
        boxCollider.enabled = true;
        audioSource.volume = 1f;
        foreach(GameObject line in lines)
        {
            LineRenderer lineRenderer = line.GetComponent<LineRenderer>();
            lineRenderer.enabled = true;
        }
        foreach (GameObject emissionObject in emissionObjects)
        {
            MeshRenderer mesh = emissionObject.GetComponent<MeshRenderer>();
            Material mat = mesh.material;
            mat.EnableKeyword("_EMISSION");
        }
        foreach (GameObject energy in energies)
        {
            ParticleSystem part = energy.GetComponent<ParticleSystem>();
            part.Play();
        }
    }
    public void TurnOff()
    {
        boxCollider.enabled = false;
        audioSource.volume = 0.03f;
        foreach (GameObject line in lines)
        {
            LineRenderer lineRenderer = line.GetComponent<LineRenderer>();
            lineRenderer.enabled = false;
        }
        foreach (GameObject emissionObject in emissionObjects)
        {
            MeshRenderer mesh = emissionObject.GetComponent<MeshRenderer>();
            Material mat = mesh.material;
            mat.DisableKeyword("_EMISSION");
        }
        foreach (GameObject energy in energies)
        {
            ParticleSystem part = energy.GetComponent<ParticleSystem>();
            part.Stop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && contatto == false)
        {
            boxCollider.enabled = false;
            StartCoroutine(Collisione());
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            contatto = false;
        }
    }

    IEnumerator Collisione()
    {
        contatto = true;
        yield return new WaitForSeconds(0.1f);
        TurnOff();
        yield return new WaitForSeconds(5f);
        contatto = false;
    }
    IEnumerator SwitchOnOff()
    {
        yield return new WaitForSeconds(timeToSwitch);
        switchato = false;
        yield return new WaitForSeconds(0.1f);
        if (state == "on")
            state = "off";
        else
            state = "on";
    }
}
