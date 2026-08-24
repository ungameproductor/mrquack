using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class QuestManager : MonoBehaviour
{
    [Header("QuestsPanel")]
    public GameObject sophiePanel;
    public GameObject billyPanel;
    public GameObject melaniePanel;
    public GameObject erikPanel;

    [Header("Boolean")]
    public bool sophieDone;
    public bool billyDone;
    public bool melanieDone;
    public bool erikDone;
    public bool sophieQuest;
    public bool billyQuest;
    public bool melanieQuest;
    public bool erikQuest;

    [Header("Checks")]
    public GameObject sophieCheck;
    public GameObject billyCheck;
    public GameObject melanieCheck;
    public GameObject erikCheck;

    [Header("FlowChart")]
    public Flowchart sophieFlow, sophieFlowNight;
    public Flowchart billyFlow, billyFlowNight;
    public Flowchart melanieFlow, melanieFlowNight;
    public Flowchart erikFlow, erikFlowNight;

    [Header("Object")]
    public GameObject glasses;
    public GameObject erikChest;
    public GameObject goldenFlower;
    public GameObject bag;

    [Header("Day&Night")]
    public string state;
    public GameObject dialogueDay, dialogueNight, finalDialogue;
    public GameObject NPCday, NPCnight;
    private GameObject[] lights;
    private GameObject[] psAnimals;
    public Material skyboxSpriteDay, skyboxSpriteNight;
    public GameObject directionLight;
    public Color colorDayLight, colorNightLight;
    public Color ambientColorDay, ambientColorNight;
    public GameObject closedInsegna;

    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        if (PlayerPrefs.GetInt("Eggs") < 100 | PlayerPrefs.GetInt("finalcutscene") == 1)
        {
            RandomTime();
        }
        else if (PlayerPrefs.GetInt("finalcutscene") != 1)
        {
            Finale();
        }
        ControlQuestPref();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(PlayerPrefs.GetInt("Eggs") < 100)
        {
            if (sophieQuest)
                SophieQuestAccepted();
            else if (PlayerPrefs.GetInt("goldflower") == 3)
            {
                sophieFlow.SetBooleanVariable("allDone3", true);
                sophieDone = true;
                SophieQuestAccepted();
                if (goldenFlower)
                    goldenFlower.SetActive(false);
            }

            if (billyQuest)
                BillyQuestAccepted();
            else if (PlayerPrefs.GetInt("glasses") == 3)
            {
                billyFlow.SetBooleanVariable("allDone1", true);
                billyDone = true;
                BillyQuestAccepted();
                glasses.SetActive(true);
            }

            if (melanieQuest)
                MelanieQuestAccepted();
            else if (PlayerPrefs.GetInt("statue") == 5)
            {
                melanieFlow.SetBooleanVariable("allDone2", true);
                melanieDone = true;
                MelanieQuestAccepted();
            }

            if (erikQuest)
                ErikQuestAccepted();
            else if (PlayerPrefs.GetInt("chest") == 3)
            {
                erikFlow.SetBooleanVariable("allDone4", true);
                erikDone = true;
                ErikQuestAccepted();
                erikChest.SetActive(true);
            }
        }
    }
    public void ControlQuestPref()
    {
        if (PlayerPrefs.HasKey("chest"))
        {
            if (PlayerPrefs.GetInt("chest") != 3 && PlayerPrefs.GetInt("chest") != 0)
                erikQuest=true;
        }
        if (PlayerPrefs.HasKey("statue"))
        {
            if (PlayerPrefs.GetInt("statue") != 5 && PlayerPrefs.GetInt("statue") != 0)
                melanieQuest=true;
        }
        if (PlayerPrefs.HasKey("glasses"))
        {
            if (PlayerPrefs.GetInt("glasses") != 3 && PlayerPrefs.GetInt("glasses") != 0)
                billyQuest = true;
        }
        if (PlayerPrefs.HasKey("goldflower"))
        {
            if (PlayerPrefs.GetInt("goldflower") != 3 && PlayerPrefs.GetInt("goldflower") != 0)
                sophieQuest = true;
        }

        if (PlayerPrefs.GetInt("inventory") > 1)
        {
            bag.SetActive(false);
        }
        else
        {
            bag.SetActive(true);
        }
    }

    //------------SOPHIE------------
    void SophieQuestAccepted()
    {
        Text sophieText = sophiePanel.GetComponentInChildren<Text>();

        if(PlayerPrefs.GetInt("goldflower") == 2 && sophieDone == false)
        {
            sophieFlow.SetBooleanVariable("flowerDone", true);
            sophieText.text = "Quest: Bring the Golden Flower to Sophie";
        }
        else if (PlayerPrefs.GetInt("goldflower")== 1 && sophieDone == false)
        {
            sophieText.text = "Quest: Find the Golden FLower";
        }
        else if (sophieDone | PlayerPrefs.GetInt("goldflower") == 3)
        {
            sophieText.text = "Quest Completed";
            sophieText.color = Color.green;
            sophieText.GetComponent<Shadow>().effectColor = Color.black;
            sophieCheck.SetActive(true);
            sophieQuest = false;
            PlayerPrefs.SetInt("goldflower",3);
        }
        else if (PlayerPrefs.GetInt("goldflower") == 0)
        {
            PlayerPrefs.SetInt("goldflower", 1);
        }
    }
    void SophieQuest()
    {
        sophieQuest = true;
    }
    void SophieDone()
    {
        sophieDone = true;
    }
    //-----------BILLY-----------
    void BillyQuestAccepted()
    {
        Text billyText = billyPanel.GetComponentInChildren<Text>();

        if (PlayerPrefs.GetInt("glasses") == 2 && billyDone == false)
        {
            billyFlow.SetBooleanVariable("glassesDone", true);
            billyText.text = "Quest: Bring the Glasses to Billy";
        }
        else if (PlayerPrefs.GetInt("glasses") == 1 && billyDone == false)
        {
            billyText.text = "Quest: Find the Billy's Glasses";
        }
        else if (billyDone|PlayerPrefs.GetInt("glasses") == 3)
        {
            billyText.text = "Quest Completed";
            billyText.color = Color.green;
            billyText.GetComponent<Shadow>().effectColor = Color.black;
            billyCheck.SetActive(true);
            billyQuest = false;
            PlayerPrefs.SetInt("glasses", 3);
        }
        else if (PlayerPrefs.GetInt("glasses") == 0)
        {
            PlayerPrefs.SetInt("glasses", 1);
        }
    }
    void BillyQuest()
    {
        billyQuest = true;
    }
    void BillyDone()
    {
        billyDone = true;
    }
    void GlassesDress()
    {
        glasses.SetActive(true);
    }

    //-------------MELANIE----------
    public void MelanieQuestAccepted()
    {
        Text melanieText = melaniePanel.GetComponentInChildren<Text>();

        if (melanieDone == false)
        {
            if (PlayerPrefs.GetInt("statue") == 4)
            {
                melanieFlow.SetBooleanVariable("statueDone", true);
                melanieText.text = "Quest: Bring the statues to Melanie";
            }
            else if (PlayerPrefs.GetInt("statue") == 3)
                melanieText.text = "Quest: Statues to find = 1";
            else if (PlayerPrefs.GetInt("statue") == 2)
                melanieText.text = "Quest: Statues to find = 3";
            else if (PlayerPrefs.GetInt("statue") == 1)
                melanieText.text = "Quest: Statues to find = 3";
            else if (PlayerPrefs.GetInt("statue") == 0)
                PlayerPrefs.SetInt("statue", 1);
        }
        else if (melanieDone | PlayerPrefs.GetInt("statue")==5)
        {
            melanieText.text = "Quest Completed";
            melanieText.color = Color.green;
            melanieText.GetComponent<Shadow>().effectColor = Color.black;
            melanieCheck.SetActive(true);
            melanieQuest = false;
            PlayerPrefs.SetInt("statue", 5);
        }
        else if (PlayerPrefs.GetInt("statue") == 0)
        {
            PlayerPrefs.SetInt("statue", 1);
        }
    }
    void MelanieQuest()
    {
        melanieQuest = true;
    }
    void MelanieDone()
    {
        melanieDone = true;
    }

    //-------------ERIK----------
    public void ErikQuestAccepted()
    {
        Text erikText = erikPanel.GetComponentInChildren<Text>();

        if (PlayerPrefs.GetInt("chest") == 2 && erikDone == false)
        {
            erikFlow.SetBooleanVariable("chestDone", true);
            erikText.text = "Quest: Bring the Chest to Erik";
        }
        else if (PlayerPrefs.GetInt("chest") == 1 && erikDone == false)
        {
            erikText.text = "Quest: Find the Erik's Chest";
        }
        else if (erikDone | PlayerPrefs.GetInt("chest")==3)
        {
            erikText.text = "Quest Completed";
            erikText.color = Color.green;
            erikText.GetComponent<Shadow>().effectColor = Color.black;
            erikCheck.SetActive(true);
            erikQuest = false;
            PlayerPrefs.SetInt("chest", 3);
        }
        else if (PlayerPrefs.GetInt("chest") == 0)
        {
            PlayerPrefs.SetInt("chest", 1);
        }

    }
    void ErikQuest()
    {
        erikQuest = true;
    }
    void ErikDone()
    {
        erikDone = true;
    }
    void AppearChest()
    {
        erikChest.SetActive(true);
    }

    //--------------CICLO GIORNO NOTTE-------
    public void RandomTime()
    {
        int i = Random.Range(0, 2);
        switch (i)
        {
            case 0:
                state = "day";
                break;
            case 1:
                state = "night";
                break;
        }

        if (state == "day")
        {
            Invoke("Day", 2f);
        }
        else if (state == "night")
        {
            Invoke("Night", 2f);
        }
    }

    public void Day()
    {
        NPCday.SetActive(true);
        NPCnight.SetActive(false);

        dialogueDay.SetActive(true);
        dialogueNight.SetActive(false);
        finalDialogue.SetActive(false);

        psAnimals = GameObject.FindGameObjectsWithTag("Animal");
        foreach(GameObject animal in psAnimals)
        {
            ParticleSystem part = animal.GetComponentInChildren<ParticleSystem>();
            part.Stop();
        }

        lights = GameObject.FindGameObjectsWithTag("Light");
        foreach (GameObject light in lights)
        {
            Light lux = light.GetComponentInChildren<Light>();
            lux.enabled = false;
        }

        RenderSettings.skybox = skyboxSpriteDay;
        RenderSettings.ambientSkyColor = ambientColorDay;

        Light luce = directionLight.GetComponent<Light>();
        luce.color = colorDayLight;

        closedInsegna.SetActive(false);
    }
    public void Night()
    {
        NPCday.SetActive(false);
        NPCnight.SetActive(true);

        dialogueDay.SetActive(false);
        dialogueNight.SetActive(true);
        finalDialogue.SetActive(false);

        psAnimals = GameObject.FindGameObjectsWithTag("Animal");
        foreach (GameObject animal in psAnimals)
        {
            ParticleSystem part = animal.GetComponentInChildren<ParticleSystem>();
            part.Play();
        }

        lights = GameObject.FindGameObjectsWithTag("Light");
        foreach (GameObject light in lights)
        {
            Light lux = light.GetComponentInChildren<Light>();
            lux.enabled = true;
        }

        RenderSettings.skybox = skyboxSpriteNight;
        RenderSettings.ambientSkyColor = ambientColorNight;

        Light luce = directionLight.GetComponent<Light>();
        luce.color = colorNightLight;

        closedInsegna.SetActive(true);
    }

    public void Finale()
    {
        NPCday.SetActive(false);
        NPCnight.SetActive(false);
        dialogueDay.SetActive(false);
        dialogueNight.SetActive(false);
        finalDialogue.SetActive(true);
    }
}
