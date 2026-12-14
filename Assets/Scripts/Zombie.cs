
using UnityEngine;

public class Zombie : MonoBehaviour
{
    public float speed = 2f;
    public int health = 3;
    public int contactDamage = 10;

    public GameObject xpPrefab;
    public int xpValue = 1;

    public Transform zombieVisual;
    public float rotationSpeed = 10f;

    private Transform player;
    private Rigidbody rb;
    private bool dead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        player = GameObject.FindWithTag("Player").transform;
    }

    void FixedUpdate()
    {
        if (player == null || dead)
            return;

        Vector3 direction = player.position - rb.position;

        direction.y = 0;
        direction = direction.normalized;

        rb.velocity = direction * speed;

        if (zombieVisual != null &&
            direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            zombieVisual.rotation = Quaternion.Slerp(
                zombieVisual.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime);
        }
    }

    public void TakeDamage(int damage)
    {
        if (dead)
            return;

        health -= damage;

        if (health <= 0)
        {
            dead = true;

            GameObject orb = Instantiate(
                xpPrefab,
                transform.position,
                Quaternion.identity);

            orb.GetComponent<XPOrb>().xpValue = xpValue;

            Destroy(gameObject);
        }
    }

    void OnCollisionStay(Collision coll)
    {
        if (dead)
            return;

        PlayerHealth target =
            coll.gameObject.GetComponent<PlayerHealth>();

        if (target != null)
        {
            target.TakeDamage(contactDamage);
        }
    }
}
