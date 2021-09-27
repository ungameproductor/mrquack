using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForceReceiver : MonoBehaviour
{
    public float deceleration = 5;
    public float mass = 1;

    private Vector3 intensity;
    public float intensityValue;
    private CharacterController character;
    // Start is called before the first frame update
    void Start()
    {
        intensity = Vector3.zero;
        character = GetComponent <CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (intensity.magnitude > 0.2f)
        {
            character.Move(intensity * Time.deltaTime);
        }
        intensity = Vector3.Lerp(intensity, Vector3.zero , deceleration * Time.deltaTime);
        intensityValue = intensity.magnitude;
    }
    public void AddForce (Vector3 direction, float force)
    {
        intensity += direction.normalized * force / mass;
    }
}
