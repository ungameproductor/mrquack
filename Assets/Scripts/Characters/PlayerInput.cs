using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInput : MonoBehaviour
{
    private Rigidbody rb;
    private Animator anim;
    private AudioSource audioSource;
    private CharacterController controller;

    public Transform cam;
    public ParticleSystem dust;
    public ParticleSystem wind;
    public ParticleSystem wave;
    public ParticleSystem glovePower;

    [Header("UI")]
    public GameObject infoPanel;
    public Text infotext;
    public Text lifeText;
    public Text ammoText;
    public GameObject eggPanel;

    [Header("Images")]
    public RectTransform barmaskRectTransform;
    public GameObject manaBar;
    public Texture firemanaBar;
    public Texture icemanaBar;
    public Texture windmanaBar;
    public Texture thundermanaBar;
    public Texture darkmanaBar;

    [Header("Coordinate")]
    public float horizontal;
    public float vertical;
    public Vector3 direction;

    [Header("Variable")]
    public float speed;
    const float acceleration = 0.05f;
    public float turnSmoothTime;
    public float timeToIdle;
    public float timeToJump;
    float turnSmoothVelocity;

    [Header("Sounds")]
    public AudioClip[] footSound;
    public AudioClip tiredSound;
    public AudioClip jumpSound;
    public AudioClip jumpSound2;
    public AudioClip attackSound;
    public AudioClip magicSound;
    public AudioClip damageSound;
    private AudioClip generalMagicSound;
    public AudioClip flameSound;
    public AudioClip iceSound;
    public AudioClip windSound;
    public AudioClip thunderSound;
    public AudioClip mmmSound;
    public AudioClip winSound;
    public AudioClip hurtSound;
    public AudioClip flashSound;

    [Header("Boolean")]
    public bool movement;
    public bool lancio;
    public bool _jump;
    public bool _cast;
    public bool _throw;
    public bool _pickup;
    public bool _magic;

    [Header("Quest")]
    public bool flowerDone;
    public int statueDone = 0;

    [Header("Power")]
    public GameObject glove;
    public Material crystalParticle;
    public Material windParticle;
    public Material thunderParticle;

    [Header("Skin")]
    public GameObject head;
    public GameObject body;
    public Texture standardHead;
    public Texture standardBody;
    public Texture purpleHead;
    public Texture purpleBody;
    public Texture redHead;
    public Texture redBody;
    public Texture bluHead;
    public Texture bluBody;
    public Texture greenHead;
    public Texture greenBody;

    [Header("Stats")]
    public int life;
    public float stamina;
    public float currentStamina;
    public int ammo;
    public int inventory;
    public int egg;
    private float barMaskHeight;

    private bool isGrounded;
    public Transform groundCheck;
    public LayerMask groundMask;
    public float groundDistance = 0.1f;
    public float gravity = -9.8f;
    public float jumphHeight;
    Vector3 velocity;

    GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        controller = GetComponent<CharacterController>();
        eggPanel = GameObject.FindGameObjectWithTag("EggPanel");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        movement = true;
        _magic = false;
        lancio = false;
        egg = 0;

        // STAMINA SETTING
        stamina = currentStamina;
        barMaskHeight = barmaskRectTransform.sizeDelta.y;

        ControlLife();
    }
    private void LateUpdate()
    {
        ammoText.text = "Items:  " + ammo.ToString() + "/" + inventory.ToString();

        ControlInventory();
        ControlQuest();
        ControlPowerUp();
        ControlSkin();

        //----STAMINA----
        RawImage image = manaBar.GetComponent<RawImage>();
        Rect uvRect = image.uvRect;
        uvRect.y += 0.05f * Time.deltaTime;
        image.uvRect = uvRect;

        Vector2 barMaskSizeDelta = barmaskRectTransform.sizeDelta;
        barMaskSizeDelta.y = GetStaminaNormalize() * barMaskHeight;
        barmaskRectTransform.sizeDelta = barMaskSizeDelta;

        if (currentStamina < stamina)
        {
            RestoreMP();
        }
    }
    public void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (movement == true)
        {
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
                anim.SetBool("onGround", true);
            }
            if (isGrounded)
            {
                if (_jump == true)
                {
                    if (Input.GetButtonDown("Jump") && isGrounded)
                    {
                        velocity.y = Mathf.Sqrt(jumphHeight * -2f * gravity); 
                        anim.SetTrigger("jump");
                    }
                }
            }
            else
            {
                anim.SetBool("onGround", false);
            }

            velocity.y += gravity * 2f * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }

    public void FixedUpdate()
    {
        if (movement == true)
        {
            Movement();
            GetInput();
        }
    }

    void Movement()
    {
        if (isGrounded)
        {
            direction.y = -2f;
            anim.SetBool("onGround", true);
        }
        else
        {
            if (Input.GetKey(KeyCode.A) | Input.GetKey(KeyCode.W) | Input.GetKey(KeyCode.S) | Input.GetKey(KeyCode.D))
            {
                MoveInAir();
            }
        }

        if (Input.GetKey(KeyCode.A) | Input.GetKey(KeyCode.W) | Input.GetKey(KeyCode.S) | Input.GetKey(KeyCode.D) && isGrounded)
        {
                float x = Input.GetAxisRaw("Horizontal");
                float z = Input.GetAxisRaw("Vertical");
                direction = new Vector3(x, 0f, z).normalized;
                if (direction.magnitude >= 0.0001f)
                {
                    timeToIdle = 0;
                    speed += acceleration;

                    anim.SetBool("run", true);
                    anim.SetFloat("speed", speed);

                    float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
                    float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
                    transform.rotation = Quaternion.Euler(0f, angle, 0f);

                    Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                    controller.Move(moveDir.normalized * speed * Time.deltaTime);

                    speed = Mathf.Clamp(speed, 0, 2);
                }
                else
                {
                    speed += acceleration;

                    anim.SetFloat("speed", speed);

                    float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
                    float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
                    transform.rotation = Quaternion.Euler(0f, angle, 0f);

                    Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                    controller.Move(moveDir.normalized * speed * Time.deltaTime);

                    speed = Mathf.Clamp(speed, 0, 2);
                }
        }
        else
        {
                anim.SetBool("run", false);
                if (speed > 0.01)
                {
                    speed -= acceleration * 3;
                }
                anim.SetFloat("speed", speed);

                timeToIdle += Time.deltaTime;

                //preparare le animazioni quando si è troppo tempi fermi
                if (timeToIdle >= 10)
                {
                    LookAround();
                }
                if (timeToIdle >= 20)
                {
                    Idle();
                    timeToIdle = 0;
                }
                speed = Mathf.Clamp(speed, 0, 2);
        }
    }
    
    void GetInput()
    {
        //LANCIARE OGGETTI
        if(_throw == true)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && anim.GetBool("onGround") == true && ammo >= 1)
            {
                if (ammo >= 1 && lancio == false)
                {
                    if(currentStamina >= 10)
                    {
                        lancio = true;
                        anim.SetTrigger("attack");
                        UseStamina(10);
                        StartCoroutine(Lancio());
                    }
                    else
                    {
                        infoPanel.SetActive(true);
                        anim.SetTrigger("sad");
                        infotext.text = "You need more energy!";
                        StartCoroutine(InfoPanelOff());
                    }
                }
                else if (ammo < 1)
                {
                    infoPanel.SetActive(true);
                    anim.SetTrigger("sad");
                    infotext.text = "You need something to throw!";
                    StartCoroutine(InfoPanelOff());
                }
            }
            else if (Input.GetKeyDown(KeyCode.Mouse0) && anim.GetBool("onGround") == true && ammo < 1)
            {
                infoPanel.SetActive(true);
                anim.SetTrigger("sad");
                infotext.text = "You need something to throw!";
                StartCoroutine(InfoPanelOff());
            }
        }

        //MAGIA
        if(_cast == true)
        {
            this.GetComponent<CastMagic>().ControlPower();
            if (Input.GetKeyDown(KeyCode.C) && anim.GetBool("onGround") == true)
            {
                if(currentStamina >= 50)
                {
                    anim.SetTrigger("cast");
                }
                else
                {
                    infoPanel.SetActive(true);
                    anim.SetTrigger("sad");
                    infotext.text = "You need more energy!";
                    StartCoroutine(InfoPanelOff());
                }
            }
            //Magic 2
            if (Input.GetKey(KeyCode.G) && anim.GetBool("onGround") == true && currentStamina >= 1)
            {
                if(_magic == false)
                {
                    MagicOn();
                }
                UseStamina(1);
            }
            else if (Input.GetKey(KeyCode.G) && currentStamina <= 5)
            {
                infoPanel.SetActive(true);
                infotext.text = "You need more energy!";
                StartCoroutine(InfoPanelOff());
                anim.SetBool("magic", false);
                StopMagic();
                _magic = false;
            }

            if(Input.GetKeyUp(KeyCode.G) && _magic == true)
            {
                anim.SetBool("magic", false);
                if (PlayerPrefs.GetInt("Power") == 3)
                {
                    transform.Translate(Vector3.forward * 15f);
                    audioSource.PlayOneShot(flashSound, 1f);
                    CastMagic cast = GetComponent<CastMagic>();
                    cast.FlashAttack();
                    anim.SetBool("prepare", false);
                }
                rb.constraints = RigidbodyConstraints.None;
                StopMagic();
                _magic = false;
            }
        }

        //RACCOGLIERE
        if(_pickup == true)
        {
            if (Input.GetKeyDown(KeyCode.F) && anim.GetBool("onGround") == true)
            {
                GameObject[] inters = GameObject.FindGameObjectsWithTag("Inter");
                if (inters != null)
                {
                    foreach (GameObject inter in inters)
                    {
                        float distance = (inter.transform.position - this.gameObject.transform.position).magnitude;
                        if (distance <= 6)
                        {
                            if (ammo >= inventory)
                            {
                                infoPanel.SetActive(true);
                                anim.SetTrigger("sad");
                                infotext.text = "You are full!";
                                StartCoroutine(InfoPanelOff());
                            }
                        }
                    }
                }
                else
                {
                    infoPanel.SetActive(true);
                    anim.SetTrigger("sad");
                    infotext.text = "There is nothing to Pick Up!";
                    StartCoroutine(InfoPanelOff());
                }
            }
            else if (Input.GetKeyDown(KeyCode.F) && anim.GetBool("onGround") == true && anim.GetBool("pick") == false)
            {
                infoPanel.SetActive(true);
                anim.SetTrigger("sad");
                infotext.text = "You are full!";
                StartCoroutine(InfoPanelOff());
            }
        }

        //EGGSPANEL
        if(Input.GetKeyDown(KeyCode.I) && eggPanel.GetComponent<Animator>().GetBool("active") == false)
        {
            eggPanel.GetComponent<Animator>().SetBool("active", true);
            StartCoroutine(EggPanelDisable());
        }

        if(ammo < inventory)
        {
            anim.SetBool("pick", true);
        }
        else
        {
            anim.SetBool("pick", false);
        }
    }

    public void Idle()
    {
        anim.SetTrigger("idle");
    }

    void LookAround()
    {
        anim.SetTrigger("lookAround");
    }

    // ----------------SOUNDS-----------------
    public void FootSound()
    {
        int n = Random.Range(1, footSound.Length);
        audioSource.clip = footSound[n];
        audioSource.PlayOneShot(audioSource.clip, 0.4f);
    }
    public void JumpSound()
    {
        int i = Random.Range(1,3);
        switch (i)
        {
            case 1:
                audioSource.PlayOneShot(jumpSound, 1);
                break;
            case 2:
                audioSource.PlayOneShot(jumpSound2, 1);
                break;
        }
    }
    public void WinSound()
    {
        audioSource.PlayOneShot(winSound, 1);
    }
    public void TiredSound()
    {
        audioSource.PlayOneShot(tiredSound, 1);
    }

    public void AttackSound()
    {
        audioSource.PlayOneShot(attackSound, 1);
    }
    public void MagicSound()
    {
        audioSource.PlayOneShot(magicSound, 1);
    }
    public void FlameSound()
    {
        audioSource.PlayOneShot(generalMagicSound, 1);
    }
    public void DamageSound()
    {
        audioSource.PlayOneShot(damageSound, 1);
    }
    public void Mmm()
    {
        audioSource.PlayOneShot(mmmSound, 1f);
    }
    public void HurtSound()
    {
        audioSource.PlayOneShot(hurtSound, 1f);
    }
    //----------------------------------    LANCIARE OGGETTI

    public void Throw()
    {
        ammo--;
        GameObject inventory = GameObject.FindGameObjectWithTag("Inventory");
        GameObject nature = GameObject.FindGameObjectWithTag("Nature");
        GameObject prefab = inventory.transform.GetChild(0).gameObject;
        GameObject hand = GameObject.FindGameObjectWithTag("Hand");
        Rigidbody _rb = prefab.GetComponent<Rigidbody>();

        prefab.transform.position = hand.transform.position;
        prefab.GetComponent<MeshRenderer>().enabled = true;
        prefab.GetComponent<CapsuleCollider>().enabled = true;
        _rb.useGravity = true;

        prefab.transform.parent = nature.transform;
        prefab.GetComponent<MoveForward>().enabled = true;
        prefab.GetComponent<TrailRenderer>().enabled = true;
    }
    public void MagicOn()
    {
        if (PlayerPrefs.GetInt("Power") == 3)
        {
            anim.SetBool("prepare", true);
            CastMagic cast = GetComponent<CastMagic>();
            cast.Cast2();
            cast.Fire2();
        }
        else
            anim.SetBool("magic", true);
        rb.constraints = RigidbodyConstraints.FreezeAll;
        _magic = true;
    }
    public void StopMagic()
    {
        int a = PlayerPrefs.GetInt("Power");
        if (a != 3)
        {
            GameObject[] objects = GameObject.FindGameObjectsWithTag("Fire");
            foreach (GameObject _object in objects)
            {
                ParticleSystem[] pss = _object.GetComponents<ParticleSystem>();
                foreach (ParticleSystem ps in pss)
                {
                    ps.Stop();
                }
                Destroy(_object.transform.parent.gameObject, 2);
            }
        }
        else if (a == 3)
        {
            GameObject[] objects = GameObject.FindGameObjectsWithTag("Thunder");
            foreach (GameObject _object in objects)
            {
                ParticleSystem[] pss = _object.GetComponents<ParticleSystem>();
                foreach (ParticleSystem ps in pss)
                {
                    ps.Stop();
                }
                Destroy(_object.transform.parent.gameObject, 2);
            }
        }
    }

    public void StopMovement()
    {
        anim.SetFloat("speed", 0);
        movement = false;
    }
    public void PlayMovement()
    {
        movement = true;
    }
    public void AddAmmo()
    {
        ammo++;
    }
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
        PlayerPrefs.SetInt("Life", life);
        ControlLife();
    }
    public void CreateDust()
    {
        dust.Play();
    }
    public void CreateWave()
    {
        wave.Play();
    }
    public void EffectJump()
    {
        wind.Play();
    }
    public void AddEnergy(int value)
    {
        gameManager.energy += value;
        infoPanel.SetActive(true);
        WinSound();
        infotext.text = "Obtained "+ value.ToString() + " energies!";
        StartCoroutine(InfoPanelOff());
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
      //  staminaBar.fillAmount = currentStamina / stamina;
    }
    //-------------------
    IEnumerator InfoPanelOff()
    {
        yield return new WaitForSeconds(2.2f);
        infoPanel.SetActive(false);
    }
    IEnumerator Lancio()
    {
        yield return new WaitForSeconds(2.2f);
        lancio = false;
    }
    IEnumerator EggPanelDisable()
    {
        yield return new WaitForSeconds(3);
        eggPanel.GetComponent<Animator>().SetBool("active", false);
    }

    //--------- Dialogue Animation ------
    public void Talking()
    {
        anim.SetTrigger("talk");
    }
    //--------QUEST-----------
    private void ControlQuest()
    {
        if (PlayerPrefs.HasKey("goldflower"))
        {
            if (PlayerPrefs.GetInt("goldflower") == 2 && flowerDone == false)
            {
                infoPanel.SetActive(true);
                flowerDone = true;
                anim.SetTrigger("happy");
                infotext.text = "You have got a GOLDFLOWER!";
                StartCoroutine(InfoPanelOff());
            }
        }
        if (PlayerPrefs.HasKey("statue"))
        {
            if (PlayerPrefs.GetInt("statue") == 2 && statueDone == 0)
            {
                infoPanel.SetActive(true);
                statueDone = 1;
                anim.SetTrigger("happy");
                infotext.text = "You have got " + (PlayerPrefs.GetInt("statue")- 1).ToString() + " STATUE!";
                StartCoroutine(InfoPanelOff());
            }
            if (PlayerPrefs.GetInt("statue") == 3 && statueDone == 1)
            {
                infoPanel.SetActive(true);
                statueDone = 2;
                anim.SetTrigger("happy");
                infotext.text = "You have got " + (PlayerPrefs.GetInt("statue")-1).ToString() + " STATUE!";
                StartCoroutine(InfoPanelOff());
            }
            if (PlayerPrefs.GetInt("statue") == 4 && statueDone == 2)
            {
                infoPanel.SetActive(true);
                statueDone = 3;
                anim.SetTrigger("happy");
                infotext.text = "You have got " + (PlayerPrefs.GetInt("statue")-1).ToString() + " STATUE!";
                StartCoroutine(InfoPanelOff());
            }
        }
    }
    //------- POWER UP
    private void ControlPowerUp()
    {
        SkinnedMeshRenderer skinned = glove.GetComponent<SkinnedMeshRenderer>();
        ParticleSystem particle = glovePower.GetComponent<ParticleSystem>();
        var col = particle.colorOverLifetime;
        Gradient grad = new Gradient();

        switch (PlayerPrefs.GetInt("Power"))
        {
            case 0:
                RawImage image = manaBar.GetComponent<RawImage>();
                image.texture = firemanaBar;
                skinned.material.SetColor("_Color", Color.red);
                Renderer parMat = particle.GetComponent<Renderer>();
                parMat.material = windParticle;
                generalMagicSound = flameSound;
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.yellow, 0.0f), new GradientColorKey(Color.red, 0.5f), new GradientColorKey(Color.yellow, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 1:
                RawImage image2 = manaBar.GetComponent<RawImage>();
                image2.texture = icemanaBar;
                skinned.material.SetColor("_Color", Color.blue);
                generalMagicSound = iceSound;
                Renderer parMat1 = particle.GetComponent<Renderer>();
                parMat1.material = crystalParticle;
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.blue, 0.0f), new GradientColorKey(Color.cyan, 0.5f), new GradientColorKey(Color.blue, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 2:
                RawImage image3 = manaBar.GetComponent<RawImage>();
                image3.texture = windmanaBar;
                skinned.material.SetColor("_Color", Color.green);
                generalMagicSound = windSound;
                Renderer parMat2 = particle.GetComponent<Renderer>();
                parMat2.material = windParticle;
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.green, 0.0f), new GradientColorKey(Color.black, 0.5f), new GradientColorKey(Color.green, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 3:
                RawImage image4 = manaBar.GetComponent<RawImage>();
                image4.texture = thundermanaBar;
                skinned.material.SetColor("_Color", Color.yellow);
                generalMagicSound = thunderSound;
                Renderer parMat3 = particle.GetComponent<Renderer>();
                parMat3.material = thunderParticle;
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.yellow, 0.0f), new GradientColorKey(Color.black, 0.5f), new GradientColorKey(Color.yellow, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
            case 4:
                RawImage image5 = manaBar.GetComponent<RawImage>();
                image5.texture = darkmanaBar;
                skinned.material.SetColor("_Color", Color.magenta);
                generalMagicSound = flameSound;
                Renderer parMat4 = particle.GetComponent<Renderer>();
                parMat4.material = windParticle;
                grad.SetKeys(new GradientColorKey[] { new GradientColorKey(Color.magenta, 0.0f), new GradientColorKey(Color.blue, 0.5f), new GradientColorKey(Color.magenta, 1.0f) }, new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) });
                break;
        }
        col.color = grad;
    }

    //------------SKIN-----------
    private void ControlSkin()
    {
        Material headMat = head.GetComponent<SkinnedMeshRenderer>().material;
        Material bodyMat = body.GetComponent<SkinnedMeshRenderer>().material;
        switch (PlayerPrefs.GetInt("Skin"))
        {
            case 0:
                headMat.mainTexture = standardHead;
                bodyMat.mainTexture = standardBody;
                break;
            case 1:
                headMat.mainTexture = purpleHead;
                bodyMat.mainTexture = purpleBody;
                break;
            case 2:
                headMat.mainTexture = redHead;
                bodyMat.mainTexture = redBody;
                break;
            case 3:
                headMat.mainTexture = bluHead;
                bodyMat.mainTexture = bluBody;
                break;
            case 4:
                headMat.mainTexture = greenHead;
                bodyMat.mainTexture = greenBody;
                break;
        }
    }
    //----------------Inventory---------
    public void ControlInventory()
    {
        if (PlayerPrefs.GetInt("inventory") == 3)
        {
            inventory = 30;
        }
        else if (PlayerPrefs.GetInt("inventory") == 2)
        {
            inventory = 20;
        }
        else
        {
            inventory = 10;
        }
    }
    //--------------LIFE----------
    public void ControlLife()
    {
        if (PlayerPrefs.HasKey("Life") && PlayerPrefs.GetInt("Life") != 0)
        {
            if(life > PlayerPrefs.GetInt("Life"))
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

    public void MoveInAir()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
        direction = new Vector3(horizontal, direction.y, vertical).normalized;
        if (direction.magnitude >= 0.0001f)
        {
            timeToIdle = 0;
            speed += acceleration;

            anim.SetFloat("speed", speed);

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * 8 * Time.deltaTime);

            speed = Mathf.Clamp(speed, 0, 2); 
        }
        else
        {
            Vector3 direction = Vector3.down;
            controller.Move(direction * gravity * Time.deltaTime);
        }
    }
}
