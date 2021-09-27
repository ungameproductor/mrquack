using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public int egg;
    public int life;
    public int power;
    public int skin;
    public int energy;
    public float[] position;
    public int melanieQuest, erikQuest, billyQuest, sophieQuest;

    public PlayerData (PlayerInput playerInput)
    {
        egg = PlayerPrefs.GetInt("Eggs");
        life = PlayerPrefs.GetInt("Life");
        power = PlayerPrefs.GetInt("Power");
        skin = PlayerPrefs.GetInt("Skin");
        energy = PlayerPrefs.GetInt("Energy");
        billyQuest = PlayerPrefs.GetInt("glasses");
        melanieQuest = PlayerPrefs.GetInt("statue");
        erikQuest = PlayerPrefs.GetInt("chest");
        sophieQuest = PlayerPrefs.GetInt("goldflower");

        position = new float[3];
        position[0] = playerInput.transform.position.x;
        position[1] = playerInput.transform.position.y;
        position[2] = playerInput.transform.position.z;
    }

}
