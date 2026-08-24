using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImpactEffect : MonoBehaviour
{
    public GameObject effect;

    private ParticleSystem part;
    public List<ParticleCollisionEvent> collisionEvents;

    void Start()
    {
        part = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();
    }

    void OnParticleCollision(GameObject other)
    {
        int numCollisionEvents = part.GetCollisionEvents(other, collisionEvents);

        Rigidbody rb = other.GetComponent<Rigidbody>();
        int i = 0;

        while (i < numCollisionEvents)
        {
            Vector3 pos = collisionEvents[i].intersection;
            if (rb)
            {
                Vector3 force = collisionEvents[i].velocity * 2;
                if (other.gameObject.CompareTag("Player"))
                {
                    Instantiate(effect, pos, Quaternion.identity);
                    rb.AddForce(force);
                    Destroy(gameObject);
                }
            }
            if (other.gameObject.CompareTag("Floor"))
            {
                Instantiate(effect, pos, Quaternion.identity);
                Destroy(gameObject);
            }
            i++;
        }

    }
}
