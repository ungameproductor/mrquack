using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelDisplay : MonoBehaviour
{
    public Level level;
    GameManager gameManager;
    private GameObject player;

    [Header("LoadingUI")]
    public GameObject loadingPanel;
    public GameObject background;
    public Slider slider;
    public Text progressText;
    public Text helpText;
    public float timeToChangeText;
    private float timer;

    [Header("UI")]
    public new TextMeshProUGUI name;
    public TextMeshProUGUI description;
    public TextMeshProUGUI completeText;
    public Image image;
    public Sprite backgroundImage;
    private int ID;
    public Button GoButton;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        name.text = level.name;
        description.text = level.description;
        image.sprite = level.image;
        ID = level.ID;
    }
    private void Update()
    {
        if (PlayerPrefs.HasKey("Complete" + ID.ToString()))
        {
            completeText.text = "completed";
        }
        else
        {
            completeText.text = " ";
        }
    }
    public void GoLevel()
    {
        StartCoroutine(WaitAndGo());
    }
    IEnumerator WaitAndGo()
    {
        GameObject levelPanel = GameObject.FindGameObjectWithTag("LevelPanel");
        levelPanel.GetComponent<Animator>().SetTrigger("close");
        gameManager.FadeIn();
        yield return new WaitForSeconds(2.2f);
        loadingPanel.SetActive(true);
        Image image = background.GetComponent<Image>();
        image.sprite = backgroundImage;
        yield return new WaitForSeconds(1f);
        LoadLevel(ID);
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
                helpText.text = "With the C and G keys you can launch different magic attacks depending on the glove you have";
                break;
            case 2:
                helpText.text = "Solve all the quests to be able to recover all the eggs";
                break;
            case 3:
                helpText.text = "Avoid falling into the sea or anything like that, even though you are a duck you can't swim";
                break;
            case 4:
                helpText.text = "Buy different skins from the shop and discover the benefits they give you by exploring the various levels.";
                break;
        }
    }
}
