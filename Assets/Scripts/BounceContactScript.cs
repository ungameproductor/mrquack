using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BounceContactScript : MonoBehaviour
{
    private Rigidbody rb;
    public float pushStrength = 10f;
    public AudioClip sound;
    public float yPosPlayer;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        yPosPlayer = this.gameObject.transform.position.y;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if(body == null || body.isKinematic)
        {
            return;
        }
        yPosPlayer = this.gameObject.transform.position.y;
        float yPosObject = body.gameObject.transform.position.y;
        float differenza = yPosPlayer - yPosObject;
        if(differenza < 0.5f && body.gameObject.CompareTag("Distruttibile"))
        {
            Vector3 direction = new Vector3(hit.moveDirection.x, 1f, hit.moveDirection.z);

            body.linearVelocity = direction * pushStrength;
            body.gameObject.TryGetComponent<AudioSource>(out AudioSource audioSource);
            if(audioSource != null)
                audioSource.PlayOneShot(sound, 1f);
        }
    }
}
