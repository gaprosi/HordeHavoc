
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    public float lifetime = 2f;
    public int damage = 1;

    private bool hasHit = false;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        rb.velocity = transform.forward * speed;

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider coll)
    {
        if (hasHit)
            return;

        Zombie zombie = coll.GetComponent<Zombie>();

        if (zombie != null)
        {
            hasHit = true;
            zombie.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}
