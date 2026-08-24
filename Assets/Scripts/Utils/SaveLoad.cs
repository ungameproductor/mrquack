using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoad : MonoBehaviour
{
    public GameObject savePanel;
    public GameObject infoPanel;
    public Text infotext;
    private GameObject player;
    PlayerInput playerInput;
    public AudioClip conferm;
    public AudioClip buzzer;
    // Start is called before the first frame update
    void Start()
    {
        savePanel.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");
        playerInput = player.GetComponent<PlayerInput>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            savePanel.SetActive(true);
            CursorOn();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            savePanel.GetComponent<Animator>().SetTrigger("close");
            StartCoroutine(DisactivePanel());
            CursorOff();
        }
    }
    public void ClosePanel()
    {
        savePanel.GetComponent<Animator>().SetTrigger("close");
        StartCoroutine(DisactivePanel());
        player.GetComponent<AudioSource>().PlayOneShot(buzzer, 0.5f);
        CursorOff();
    }
    public void SavePlayer()
    {
        player.GetComponent<AudioSource>().PlayOneShot(conferm, 0.5f);
        SaveSystem.SavePlayer(playerInput);
        PlayerPrefs.SetInt("Save", 1);
        StartCoroutine(DisactivePanel());
        StartCoroutine(InfoPanel());
    }
    public void LoadPlayer()
    {
        PlayerData data =  SaveSystem.LoadPayer();

        PlayerPrefs.SetInt("Eggs", data.egg);
        PlayerPrefs.SetInt("Life", data.life);
        PlayerPrefs.SetInt("Power",data.power);
        PlayerPrefs.SetInt("Skin",data.skin);
        PlayerPrefs.SetInt("Energy",data.energy);
        PlayerPrefs.SetInt("glasses",data.billyQuest);
        PlayerPrefs.SetInt("statue",data.melanieQuest);
        PlayerPrefs.SetInt("chest",data.erikQuest);
        PlayerPrefs.SetInt("goldflower",data.sophieQuest);

        Vector3 position;
        position.x = data.position[0];
        position.y = data.position[1];
        position.z = data.position[2];
    }
    public void CursorOn()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
        playerInput._throw = false;
    }
    public void CursorOff()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        playerInput._throw = true;
    }
    IEnumerator DisactivePanel()
    {
        yield return new WaitForSeconds(0.5f);
        savePanel.SetActive(false);
    }
    IEnumerator InfoPanel()
    {
        infoPanel.SetActive(true);
        infotext.text = "Saved!";
        yield return new WaitForSeconds(3);
        infoPanel.SetActive(false);
    }
}
