using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerMenu : MonoBehaviour
{
    private Animator anim;
    public AudioClip decision;
    public AudioClip decision2;
    public AudioClip buzzer;

    [Header("Button")]
    public Button newgameButton;
    public Button continueButton;
    public Button creditsButton;

    [Header("Panel")]
    public GameObject creditsPanel;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        creditsPanel.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        StartCoroutine(Ciclo());
        Buttons();
    }
    IEnumerator Ciclo()
    {
        anim.SetInteger("condition", 0);
        yield return new WaitForSeconds(10);
        anim.SetInteger("condition", 1);
        yield return new WaitForSeconds(10);
        anim.SetInteger("condition", 2);
        yield return new WaitForSeconds(10);
        anim.SetInteger("condition", 0);
    }

    public void PlayGame()
    {
        this.GetComponent<AudioSource>().PlayOneShot(decision, 0.5f);
        PlayerPrefs.DeleteAll();
        StartCoroutine(WaitAndPlay());
    }
    IEnumerator WaitAndPlay()
    {
        yield return new WaitForSeconds(1.2f);
        SceneManager.LoadScene(1);
    }
    public void Continue()
    {
        if (continueButton.GetComponent<Animator>().GetBool("dis") == true)
            this.GetComponent<AudioSource>().PlayOneShot(buzzer, 0.5f);
        else
        {
            this.GetComponent<AudioSource>().PlayOneShot(decision, 0.5f);
            StartCoroutine(WaitAndContinue());
        }
    }
    IEnumerator WaitAndContinue()
    {
        LoadPlayer();
        yield return new WaitForSeconds(1.2f);
        SceneManager.LoadScene(2);
    }
    public void Credits()
    {
        this.GetComponent<AudioSource>().PlayOneShot(decision, 0.5f);
        creditsPanel.GetComponent<Animator>().SetTrigger("Open");
    }
    public void CloseCredits()
    {
        this.GetComponent<AudioSource>().PlayOneShot(decision2, 1f);
        creditsPanel.GetComponent<Animator>().SetTrigger("Close");
    }

    private void Buttons()
    {
        if (PlayerPrefs.HasKey("Save"))
        {
            continueButton.GetComponent<Animator>().SetTrigger("Normal");
            continueButton.GetComponent<Animator>().SetBool("dis", false);
        }
        else
        {
            continueButton.GetComponent<Animator>().SetTrigger("Disabled");
            continueButton.GetComponent<Animator>().SetBool("dis",true);
        }
    }
    public void Quit()
    {
        Application.Quit();
    }

    public void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPayer();

        PlayerPrefs.SetInt("Eggs",data.life);
        PlayerPrefs.SetInt("Life",data.egg);
        PlayerPrefs.SetInt("Power", data.power);
        PlayerPrefs.SetInt("Skin", data.skin);
        PlayerPrefs.SetInt("Energy", data.energy);
        PlayerPrefs.SetInt("glasses", data.billyQuest);
        PlayerPrefs.SetInt("statue", data.melanieQuest);
        PlayerPrefs.SetInt("chest", data.erikQuest);
        PlayerPrefs.SetInt("goldflower", data.sophieQuest);

        Vector3 position;
        position.x = data.position[0];
        position.y = data.position[1];
        position.z = data.position[2];
    }
}
