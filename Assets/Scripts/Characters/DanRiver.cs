using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;
using UnityEngine.SceneManagement;
public class DanRiver : MonoBehaviour
{
    private GameObject player;
    public Flowchart flowchart;
    private GameObject mainCam;

    GameManager gameManager;
    WaterBoat waterBoat;

    public GameObject interactPanel;
    public Text interactText;

    [Header("LoadingUI")]
    public GameObject loadingPanel;
    public GameObject background;
    public Slider slider;
    public Text progressText;
    public Text helpText;
    public float timeToChangeText;
    private float timer;
    public Sprite backgroundImage;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        waterBoat = player.GetComponent<WaterBoat>();
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        Animator anim = GetComponent<Animator>();
        anim.SetBool("sit", true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(flowchart.GetBooleanVariable("interact") == false && other.gameObject.CompareTag("Player"))
        {
            flowchart.SetBooleanVariable("interact", true);
            interactText.text = "Press right click to talk";
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            interactText.text = "Press Space for turbo!";
            flowchart.SetBooleanVariable("interact", false);
        }
    }

    public void Talking()
    {
        interactPanel.SetActive(false);
        mainCam.GetComponent<Animator>().SetBool("exit", true);
        waterBoat.StopMovement();
        gameManager.CursorOn();
    }
    public void EndTalking()
    {
        interactPanel.SetActive(true);
        mainCam.GetComponent<Animator>().SetBool("exit", false);
        waterBoat.PlayMovement();
        gameManager.CursorOff();
    }
    public void Home()
    {
        StartCoroutine(GoToFarm());
    }
    IEnumerator GoToFarm()
    {
        mainCam.GetComponent<Animator>().SetBool("exit", false);
        gameManager.CursorOff();
        gameManager.FadeIn();
        yield return new WaitForSeconds(2f);
        interactPanel.SetActive(true);
        flowchart.SetBooleanVariable("interact", false);
        yield return new WaitForSeconds(1f);
        waterBoat.PlayMovement();
        LoadPanelOn();
        yield return new WaitForSeconds(1f);
        LoadLevel(2);
    }


    private void LoadPanelOn()
    {
        loadingPanel.SetActive(true);
        Image image = background.GetComponent<Image>();
        image.sprite = backgroundImage;
    }
    public void LoadLevel(int sceneIndex)
    {
        StartCoroutine(LoadAsynchronously(sceneIndex));
    }

    IEnumerator LoadAsynchronously(int sceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        timer = timeToChangeText;
        ChangeText();
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            Debug.Log(progress);
            slider.value = progress;
            progressText.text = progress * 100f + "%";
            yield return null;
        }

        if (timer <= 0)
        {
            ChangeText();
            timer = timeToChangeText;
        }
        else
        {
            timer -= Time.deltaTime;
        }
    }
    private void ChangeText()
    {
        int i = Random.Range(0, 5);
        switch (i)
        {
            case 0:
                helpText.text = "Use the spells to break the crates and get energy that can be spent in the shop";
                break;
            case 1:
                helpText.text = "If you haven't done so yet why don't you talk to the villagers and try to solve their requests?";
                break;
            case 2:
                helpText.text = "Visit your home to save the data";
                break;
            case 3:
                helpText.text = "To unlock the shop you will first have to fulfill the merchant's request";
                break;
            case 4:
                helpText.text = "Buy different skins from the shop and discover the benefits they give you by exploring the various levels.";
                break;
        }
    }
}
