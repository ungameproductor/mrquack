using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaterBoat : MonoBehaviour
{

    //visible properties
    public Transform motor;
    public float steerPower = 500f;
    public float power = 5f;
    public float maxSpeed = 10f;
    public float Drag = 0.1f;
    public float timeToRestoreMP = 3f;

    // used Components
    protected Rigidbody rigidbody;
    protected Quaternion startRotation;
    public ParticleSystem ps;
    protected AudioSource audioSource;
    public GameObject[] componentToDisable;

    [Header("Animation")]
    public GameObject player;
    public GameObject boat;
    private Animator animPlayer;
    private Animator anim;
    public AudioClip happyQuackSound;
    public AudioClip sadQuackSound;
    public AudioClip motorSound;
    public AudioClip turboSound;

    [Header("GameObjects")]
    public GameObject explosion;
    public RectTransform barmaskRectTransform;
    public GameObject manaBar;
    public GameObject turboEffect;
    public GameObject motorEffect;
    private GameObject mainCam;
    private GameObject collisionObject;

    [Header("Variables")]
    public bool movement;
    public bool teleport;
    public bool turbo;
    public bool die;
    public int egg;
    public int life;
    public float stamina;
    public float currentStamina;
    private float barMaskHeight;

    [Header("UI")]
    private GameObject eggPanel;
    public GameObject infoPanel;
    public GameObject interactPanel;
    public Text infotext;
    public Text lifeText;

    GameManager gameManager;
    SimpleCameraShakeInCinemachine simpleCameraShake;
    Checkpoint checkpoint;

    public void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        startRotation = motor.localRotation;
        anim = GetComponent<Animator>();
        animPlayer = player.GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
        eggPanel = GameObject.FindGameObjectWithTag("EggPanel");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        simpleCameraShake = gameManager.GetComponentInChildren<SimpleCameraShakeInCinemachine>();
        checkpoint = GameObject.FindGameObjectWithTag("Deathzone").GetComponent<Checkpoint>();
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
    }
    // Start is called before the first frame update
    void Start()
    {
        movement = true;
        die = false;
        turbo = false;
        teleport = false;
        egg = 0;

        StopTurboEffect();
        interactPanel.SetActive(true);
        // STAMINA SETTING
        stamina = currentStamina;
        barMaskHeight = barmaskRectTransform.sizeDelta.y;

        ControlLife();
    }
    private void LateUpdate()
    {
        if(die == false)
        {
            //----STAMINA----
            RawImage image = manaBar.GetComponent<RawImage>();
            Rect uvRect = image.uvRect;
            uvRect.y += 0.05f * Time.deltaTime;
            image.uvRect = uvRect;

            Vector2 barMaskSizeDelta = barmaskRectTransform.sizeDelta;
            barMaskSizeDelta.y = GetStaminaNormalize() * barMaskHeight;
            barmaskRectTransform.sizeDelta = barMaskSizeDelta;

            if (currentStamina < stamina && currentStamina >= 1)
            {
                RestoreMP();
            }
            else if (currentStamina <= 0)
            {
                StartCoroutine(StopMP());
            }

            //EGGSPANEL
            if (Input.GetKeyDown(KeyCode.I) && eggPanel.GetComponent<Animator>().GetBool("active") == false)
            {
                eggPanel.GetComponent<Animator>().SetBool("active", true);
                StartCoroutine(EggPanelDisable());
            }
        }
    }

    void FixedUpdate()
    {
        if(movement == true && die == false)
        {
            // default direction
            var forceDirection = transform.forward;
            var steer = 0;

            //steer direction [-1,0,1]
            if (Input.GetKey(KeyCode.A))
                steer = 1;
            if (Input.GetKey(KeyCode.D))
                steer = -1;

            //Rotation Force
            rigidbody.AddForceAtPosition(steer * transform.right * steerPower / 100f, motor.position);

            //compute vectors
            var forward = Vector3.Scale(new Vector3(1, 0, 1), transform.forward);
            //var targetVel = Vector3.zero;

            //forward/backward power
            if(turbo == false)
            {
                if (Input.GetKey(KeyCode.W))
                    ApplyForceToReachVelocity(rigidbody, forward * maxSpeed, power);
                if (Input.GetKey(KeyCode.S))
                    ApplyForceToReachVelocity(rigidbody, forward * -maxSpeed, power);
            }

            //----------CREARE TURBO-----------
            if (Input.GetKey(KeyCode.Space) && currentStamina >= 1)
            {
                if(turbo==false)
                    audioSource.PlayOneShot(turboSound, 0.6f);
                PlayTurboEffect();
                ApplyForceToReachVelocity(rigidbody, forward * maxSpeed * 2, power * 2, ForceMode.Acceleration);
                UseStamina(1);
                turbo = true;
            }
            if (Input.GetKeyUp(KeyCode.Space))
            {
                StopTurboEffect();
                turbo = false;
            }

            if (ps != null)
            {
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
                {
                    BoatForward();
                    ps.Play();
                }
                else
                {
                    BoatIdle();
                    ps.Stop();
                }
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && die == false)
        {
            Instantiate(explosion, collision.gameObject.transform.position, Quaternion.identity);
            collisionObject = collision.gameObject;
            DisableMeshCollisionObject();
            StartCoroutine(Die());
        }
    }

    private void DisableMeshCollisionObject()
    {
        MeshRenderer[] meshes = collisionObject.GetComponentsInChildren<MeshRenderer>();
        foreach(MeshRenderer mesh in meshes)
        {
            mesh.enabled = false;
        }
    }
    private void EnableMeshCollisionObject()
    {
        MeshRenderer[] meshes = collisionObject.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshes)
        {
            mesh.enabled = true;
        }
    }
    public void StopMovement()
    {
        movement = false;
    }
    public void PlayMovement()
    {
        movement = true;
    }

    //---LIFE METHODE
    public void AddLife()
    {
        life++;
        Animator lifeAnim = lifeText.GetComponent<Animator>();
        lifeAnim.SetTrigger("life");
        ControlLife();
    }
    public void LoseLife(int i)
    {
        life -= i;
        ControlLife();
    }
    //----

    public void AddEnergy(int value)
    {
        gameManager.energy += value;
        infoPanel.SetActive(true);
        infotext.text = "Obtained " + value.ToString() + " energies!";
        StartCoroutine(InfoPanelOff());
    }
    IEnumerator EggPanelDisable()
    {
        yield return new WaitForSeconds(3);
        eggPanel.GetComponent<Animator>().SetBool("active", false);
    }
    IEnumerator InfoPanelOff()
    {
        yield return new WaitForSeconds(2.2f);
        infoPanel.SetActive(false);
    }
    IEnumerator StopMP()
    {
        interactPanel.SetActive(true);
        Text text = interactPanel.GetComponentInChildren<Text>();
        text.text = "WAIT FOR CHARGE";
        text.color = Color.red;
        yield return new WaitForSeconds(timeToRestoreMP);
        text.text = "Press Space for turbo!";
        text.color = Color.black;
        currentStamina = 2f;
    }

    IEnumerator Die()
    {
        die = true;
        simpleCameraShake.ActiveShake();
        DisableComponent();
        DeathPlayer();
        player.transform.position = new Vector3(player.transform.position.x, 0, player.transform.position.z);
        Animator animCam = mainCam.GetComponent<Animator>();
        animCam.SetBool("zoom", true);
        yield return new WaitForSeconds(1f);
        audioSource.PlayOneShot(sadQuackSound, 1f);
        simpleCameraShake.DisactiveShake();
        yield return new WaitForSeconds(2f);
        checkpoint.FadeIn();
        yield return new WaitForSeconds(2f);
        checkpoint.tele = true;
        LoseLife(1);
        EnableComponent();
        EnableMeshCollisionObject();
        AlivePlayer();
        animCam.SetBool("zoom", false);
        player.transform.position = new Vector3(player.transform.position.x, 0.376f, player.transform.position.z);
        yield return new WaitForSeconds(2f);
        checkpoint.tele = false;
        checkpoint.FadeOut();
        die = false;
    }
    //--------STAMINA-----
    public void UseStamina(int vault)
    {
        currentStamina = currentStamina - vault;
    }
    public float GetStaminaNormalize()
    {
        return currentStamina / stamina;
    }
    public void RestoreMP()
    {
        currentStamina = currentStamina + 0.5f;
    }
    public void ControlLife()
    {
        if (PlayerPrefs.HasKey("Life") && PlayerPrefs.GetInt("Life") != 0)
        {
            if (life > PlayerPrefs.GetInt("Life"))
            {
                PlayerPrefs.SetInt("Life", life);
            }
            else
            {
                life = PlayerPrefs.GetInt("Life");
            }
        }
        else
        {
            life = 3;
            PlayerPrefs.SetInt("Life", life);
        }
        lifeText.text = "x " + life.ToString();
    }
    public void PlayTurboEffect()
    {
        interactPanel.SetActive(false);
        ParticleSystem[] partss = mainCam.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem part in partss)
        {
            part.Play();
        }
        ParticleSystem turbo = turboEffect.GetComponent<ParticleSystem>();
        turbo.Play();
        ParticleSystem motor = motorEffect.GetComponent<ParticleSystem>();
        motor.Stop();

        simpleCameraShake.ActiveShake();
    }
    public void StopTurboEffect()
    {
        interactPanel.SetActive(true);
        ParticleSystem[] partss = mainCam.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem part in partss)
        {
            part.Stop();
        }
        ParticleSystem turbo = turboEffect.GetComponent<ParticleSystem>();
        turbo.Stop();
        ParticleSystem motor = motorEffect.GetComponent<ParticleSystem>();
        motor.Play();

        simpleCameraShake.DisactiveShake();
    }

    public void DisableComponent()
    {
        MeshRenderer mesh = boat.GetComponent<MeshRenderer>();
        mesh.enabled = false;
        foreach(GameObject game in componentToDisable)
        {
            game.SetActive(false);
        }
    }
    public void EnableComponent()
    {
        MeshRenderer mesh = boat.GetComponent<MeshRenderer>();
        mesh.enabled = true;
        foreach (GameObject game in componentToDisable)
        {
            game.SetActive(true);
        }
    }

    private static void ApplyForceToReachVelocity(Rigidbody rigidbody, Vector3 velocity, float force = 1, ForceMode mode = ForceMode.Force)
    {
        if (force == 0 || velocity.magnitude == 0)
            return;

        velocity = velocity + velocity.normalized * 0.2f * rigidbody.linearDamping;

        // force = 1 => need 1s to reach velocity (if mass is 1) => force can be max 1 / Time.fixedDeltaTime
        force = Mathf.Clamp(force, -rigidbody.mass / Time.fixedDeltaTime, rigidbody.mass / Time.fixedDeltaTime);

        // dot product is a projection from rhs to lhs with a length of result / lhs.magnitude
        if(rigidbody.linearVelocity.magnitude == 0)
        {
            rigidbody.AddForce(velocity * force, mode);
        }
        else
        {
            var velocityProjectedToTarget = (velocity.normalized * Vector3.Dot(velocity, rigidbody.linearVelocity) / velocity.magnitude);
            rigidbody.AddForce((velocity - velocityProjectedToTarget) * force, mode);
        }
    }

    //Animation Player
    private void HappyPlayer()
    {
        animPlayer.SetTrigger("happy");
    }
    private void DeathPlayer()
    {
        animPlayer.SetBool("die", true);
    }
    private void AlivePlayer()
    {
        animPlayer.SetBool("die", false);
    }
    public void HappyQuack()
    {
        AudioSource audio = player.GetComponent<AudioSource>();
        audio.PlayOneShot(happyQuackSound, 1);
    }
    // Animation Boat
    private void BoatForward()
    {
        anim.SetBool("go", true);
        audioSource.volume = 0.8f;
    }
    public void AudioMotorOn()
    {
        audioSource.PlayOneShot(motorSound, 1f);
    }
    private void BoatIdle()
    {
        anim.SetBool("go", false);
        audioSource.volume = 0.3f;
    }
}
