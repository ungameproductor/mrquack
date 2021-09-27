using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ExitLevel : MonoBehaviour
{
    private GameObject player;
    PlayerInput playerInput;

    [Header("UI")]
    public Image fade;
    public GameObject choosePanel;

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
        playerInput = player.GetComponent<PlayerInput>();
        choosePanel.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Exit());
        }
    }
    IEnumerator Exit()
    {
        int i = player.GetComponent<PlayerInput>().egg;
        if(i == 10)
        {
            FadeIn();
            int totalEggs = PlayerPrefs.GetInt("Eggs");
            PlayerPrefs.SetInt("Eggs", totalEggs + i);
            playerInput.StopMovement();
            yield return new WaitForSeconds(2);
            LoadPanelOn();
            ReturnToFarm();
        }
        else
        {
            choosePanel.SetActive(true);
            playerInput.StopMovement();
            CursorOn();
        }
    }
    public void FadeIn()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(1, 3, false);
    }
    public void FadeOut()
    {
        fade.gameObject.SetActive(true);
        fade.CrossFadeAlpha(0, 2, false);
    }
    public void CursorOn()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
    }
    public void CursorOff()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void YesChoosePanel()
    {
        FadeIn(); 
        CursorOff();
        choosePanel.SetActive(false);
        Invoke(nameof(ReturnToFarm), 3.5f);
    }
    private void LoadPanelOn()
    {
        loadingPanel.SetActive(true);
        Image image = background.GetComponent<Image>();
        image.sprite = backgroundImage;
    }
    public void ReturnToFarm()
    {
        playerInput.PlayMovement();
        LoadPanelOn();
        LoadLevel(2);
    }
    public void NoChoosePanel()
    {
        choosePanel.SetActive(false);
        player.GetComponent<Rigidbody>().AddForce(Vector3.back * 2);
        playerInput.PlayMovement();
        CursorOff();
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
