
using UnityEngine;

public class Zombie : MonoBehaviour
{
    public float speed = 2f;
    public int health = 3;

    private Transform player;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        player = GameObject.FindWithTag("Player").transform;
    }

    void FixedUpdate()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - rb.position;

        direction.y = 0;
        direction = direction.normalized;

        rb.velocity = direction * speed;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
