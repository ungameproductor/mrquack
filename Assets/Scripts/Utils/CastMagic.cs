using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastMagic : MonoBehaviour
{
    [Header("GameObject")]
    private GameObject targetCast;
    private GameObject castEffect;
    private GameObject magicEffect;
    private GameObject castEffect2;
    private GameObject magicEffect2;

    [Header("Magic Effect")]
    public GameObject fireCast;
    public GameObject fireMagic;
    public GameObject iceCast;
    public GameObject iceMagic;
    public GameObject windCast;
    public GameObject windMagic;
    public GameObject thunderCast;
    public GameObject thunderMagic;
    public GameObject darkCast;
    public GameObject darkMagic;

    [Header("Magic2 Effect")]
    public GameObject fireCast2;
    public GameObject fireMagic2;
    public GameObject iceCast2;
    public GameObject iceMagic2;
    public GameObject thunderCast2;
    public GameObject thunderMagic2;
    public GameObject windCast2;
    public GameObject windMagic2;
    public GameObject darkCast2;
    public GameObject darkMagic2;
    public GameObject flash;

    [Header("Variable")]
    public float timeCast;

    void Start()
    {
        ControlPower();
    }
    public void ControlPower()
    {
        switch (PlayerPrefs.GetInt("Power"))
        {
            case 0:
                castEffect = fireCast;
                magicEffect = fireMagic;
                castEffect2 = fireCast2;
                magicEffect2 = fireMagic2;
                break;
            case 1:
                castEffect = iceCast;
                magicEffect = iceMagic;
                castEffect2 = iceCast2;
                magicEffect2 = iceMagic2;
                break;
            case 2:
                castEffect = windCast;
                magicEffect = windMagic;
                castEffect2 = windCast2;
                magicEffect2 = windMagic2;
                break;
            case 3:
                castEffect = thunderCast;
                magicEffect = thunderMagic;
                castEffect2 = thunderCast2;
                magicEffect2 = thunderMagic2;
                break;
            case 4:
                castEffect = darkCast;
                magicEffect = darkMagic;
                castEffect2 = darkCast2;
                magicEffect2 = darkMagic2;
                break;
        }
    }
    public void Cast()
    {
        targetCast = GameObject.Find("Target Cast");
        Instantiate(castEffect, targetCast.transform.TransformPoint(Vector3.zero), Quaternion.identity);
    }
    public void Fire()
    {
        targetCast = GameObject.Find("Target Cast");
        Instantiate(magicEffect, targetCast.transform.TransformPoint(Vector3.zero), Quaternion.identity);
    }

    public void Cast2()
    {
        Instantiate(castEffect2, transform.TransformPoint(Vector3.zero), Quaternion.identity);
    }
    public void Fire2()
    {
        Instantiate(magicEffect2, transform.TransformPoint(Vector3.zero), Quaternion.identity);
    }
    public void FlashAttack()
    {
        Instantiate(flash, transform.TransformPoint(Vector3.zero), transform.rotation);
    }
}
