using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class HurtScript : MonoBehaviour
{
    public float force;
    public bool isHurt;
    public float hurtDuration;
    public GameObject hurtParticle;

    private GameObject hazard;
    private GameObject targetHurt;
    private GameObject deathZone;

    Animator anim;
    PlayerInput playerInput;
    Checkpoint checkpoint;
    Scene scene;
    private void Awake()
    {
        scene = SceneManager.GetActiveScene();
    }
    // Start is called before the first frame update
    void Start()
    {
        targetHurt = GameObject.FindGameObjectWithTag("Head");
        anim = GetComponentInChildren<Animator>();
        if (scene.buildIndex != 11)
        {
            playerInput = GetComponent<PlayerInput>();
        }

        isHurt = false;
        if(scene.buildIndex != 1)
        {
            deathZone = GameObject.FindGameObjectWithTag("Deathzone");
            checkpoint = deathZone.GetComponent<Checkpoint>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (hazard != null)
        {
            isHurt = true;
            Vector3 hurtDirection = (transform.position - hazard.transform.TransformPoint(Vector3.zero)).normalized;

            GetComponent<ForceReceiver>().AddForce(hurtDirection, force);
            StartCoroutine(HurtRoutine());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
            // If the object we hit is the enemy
        if (other.gameObject.CompareTag("Enemy") && isHurt == false)
        {
            hazard = other.gameObject;
            playerInput.HurtSound();
            Instantiate(hurtParticle, targetHurt.transform.TransformPoint(Vector3.zero), Quaternion.identity);
            Debug.Log("Trigger with " + hazard.name);
            int i = Random.Range(0, 2);
            switch (i)
            {
                case 2:
                    playerInput.DamageSound();
                    anim.SetTrigger("damageBack");
                    break;
                case 1:
                    playerInput.DamageSound();
                    anim.SetTrigger("damageFront");
                    break;
                case 0:
                    playerInput.DamageSound();
                    anim.SetTrigger("damageDown");
                    break;
            }
        }
        if(other.gameObject.CompareTag("FireEnemy") && isHurt == false)
        {
            Damage();
            isHurt = true;
            StartCoroutine(HurtRoutine());
        }
        if(other.gameObject.CompareTag("ElectricEnemy") && isHurt == false)
        {
            ElectricDamage();
            isHurt = true;
            StartCoroutine(HurtRoutine());
        }
        if(other.gameObject.CompareTag("Death") && isHurt == false)
        {
            DamageKill();
            isHurt = true;
            StartCoroutine(HurtRoutine());
        }
    }
    public void Damage()
    {
        playerInput.HurtSound();
        checkpoint.DamagePlayer();
    }
    public void ElectricDamage()
    {
        playerInput.HurtSound();
        checkpoint.DamagePlayer3();
    }
    public void DamageKill()
    {
        playerInput.HurtSound();
        checkpoint.DamagePlayer2();
    }

    public IEnumerator HurtRoutine()
    {
        yield return new WaitForSeconds(hurtDuration);
        isHurt = false;
        hazard = null;
    }

}
