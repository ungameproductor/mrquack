using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GhostHouse : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Text questText;

    [Header("GameObject")]
    public GameObject effect;
    public GameObject enemy;
    public GameObject mainCam;
    public GameObject bossCam;
    public GameObject[] doors;
    public GameObject[] enemySpawnPoint;
    public GameObject boss;

    [Header("Variables")]
    public string[] cams;
    public int ID;
    public bool ghostBoss;
    public bool[] doorBool;
    public bool changeSound;

    public AudioClip bossSound;
    public AudioClip bossSoundtrack;
    private AudioClip defaultSoundtrack;
    private AudioSource audioSource;
    private GameObject player;
    private PlayerInput playerInput;
    private AudioSource soundtrack;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        soundtrack = GameObject.FindGameObjectWithTag("Soundtrack").GetComponent<AudioSource>();
        audioSource = this.GetComponent<AudioSource>();
        playerInput = player.GetComponent<PlayerInput>();
        boss.SetActive(false);
        ghostBoss = false;
        PlayerPrefs.SetInt("ghostHouse", 0);
        PlayerPrefs.SetInt("ghostKilled", 0);
        doorBool = new bool[7];
        changeSound = false;
        defaultSoundtrack = soundtrack.clip;
    }
    private void LateUpdate()
    {
        if (PlayerPrefs.GetInt("ghostHouse") == 0)
        {
            questText.text = "Quest : ???";
        }
        if (PlayerPrefs.GetInt("ghostHouse") == 1)
        {
            questText.text = "Kill all the ghosts " + PlayerPrefs.GetInt("ghostKilled").ToString() + "/7" ;
        }
        if (PlayerPrefs.GetInt("ghostHouse") == 2)
        {
            questText.text = "Kill the leader of the ghosts";
            if (ghostBoss == false)
            {
                StartCoroutine(GhostBoss());
                ghostBoss = true;
            }
            if(changeSound == false)
            {
                soundtrack.clip = bossSoundtrack;
                changeSound = true;
                soundtrack.Play();
            }
        }
        if (PlayerPrefs.GetInt("ghostHouse") == 3)
        {
            questText.text = "Quest Completed";
            questText.color = Color.green;
            questText.GetComponent<Shadow>().effectColor = Color.black;

            if(changeSound == true)
            {
                soundtrack.clip = defaultSoundtrack;
                changeSound = false;
                soundtrack.Play();
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        for (int i=0; i< doors.Length; i++)
        {
            if(doors[i] == null && doorBool[i] == false)
            {
                ID = i;
                StartCoroutine(Scene());
                doorBool[ID] = true;
            }
        } 
    }

    IEnumerator Scene()
    {
        playerInput.StopMovement();
        playerInput.enabled = false;
        mainCam.GetComponent<Animator>().SetBool("cam"+ID, true);
        DisableGhostScript();
        yield return new WaitForSeconds(1);
        Instantiate(effect, enemySpawnPoint[ID].transform.position, enemySpawnPoint[ID].transform.rotation);
        yield return new WaitForSeconds(1);
        Instantiate(enemy, enemySpawnPoint[ID].transform.position, enemySpawnPoint[ID].transform.rotation);
        yield return new WaitForSeconds(3);
        mainCam.GetComponent<Animator>().SetBool("cam" + ID, false);
        yield return new WaitForSeconds(1);
        playerInput.PlayMovement();
        playerInput.enabled = true;
        EnableGhostScript();
    }
    IEnumerator GhostBoss()
    {
        playerInput.StopMovement();
        playerInput.enabled = false;
        yield return new WaitForSeconds(1);
        mainCam.GetComponent<Animator>().SetBool("boss", true);
        yield return new WaitForSeconds(2);
        bossCam.GetComponent<Animator>().SetTrigger("bossCam");
        boss.SetActive(true);
        DisableBossScript();
        Instantiate(effect, boss.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(5);
        mainCam.GetComponent<Animator>().SetBool("boss", false);
        playerInput.PlayMovement();
        playerInput.enabled = true;
        EnableBossScript();
    }

    public void DisableGhostScript()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if(enemy.TryGetComponent<GhostScript>(out var ghostScript))
            {
                ghostScript.enabled = false;
            }
        }
    }
    public void EnableGhostScript()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy.TryGetComponent<GhostScript>(out var ghostScript))
            {
                ghostScript.enabled = true;
            }
        }
    }
    public void DisableBossScript()
    {
        if (boss.TryGetComponent<BossGhost>(out var bossGhost))
        {
            bossGhost.enabled = false;
        }
    }
    public void EnableBossScript()
    {
        if (boss.TryGetComponent<BossGhost>(out var bossGhost))
        {
            bossGhost.enabled = true;
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && PlayerPrefs.GetInt("ghostHouse")==2)
        {
            mainCam.GetComponent<Animator>().SetBool("boss", true);
        }
        else if(PlayerPrefs.GetInt("ghostHouse") != 2)
        {
            mainCam.GetComponent<Animator>().SetBool("boss", false);
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Player")
            mainCam.GetComponent<Animator>().SetBool("boss", false);
    }
}
