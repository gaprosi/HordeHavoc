
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float xBound = 9.5f;
    public float zBound = 5.5f;

    public GameObject projectilePrefab;
    public Transform gunPivot;
    public Transform firePoint;

    public float fireRate = 4f;
    public int damage = 1;

    private float nextFire = 0f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Aim();

        if (Time.time >= nextFire)
        {
            Shoot();
            nextFire = Time.time + 1f / fireRate;
        }
    }

    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(x, 0, z);
        movement = movement.normalized;

        Vector3 pos = rb.position;
        pos += movement * speed * Time.fixedDeltaTime;

        pos.x = Mathf.Clamp(pos.x, -xBound, xBound);
        pos.z = Mathf.Clamp(pos.z, -zBound, zBound);

        rb.MovePosition(pos);
    }

    void Aim()
    {
        Ray ray = Camera.main.ScreenPointToRay(
            Input.mousePosition);

        Plane plane = new Plane(
            Vector3.up, gunPivot.position);

        float distance;

        if (plane.Raycast(ray, out distance))
        {
            Vector3 mousePos = ray.GetPoint(distance);

            Vector3 direction = mousePos - gunPivot.position;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.001f)
            {
                gunPivot.rotation =
                    Quaternion.LookRotation(direction);
            }
        }
    }

    void Shoot()
{
    Ray ray = Camera.main.ScreenPointToRay(
        Input.mousePosition);

    Plane plane = new Plane(
        Vector3.up, firePoint.position);

    float distance;

    if (plane.Raycast(ray, out distance))
    {
        Vector3 mousePos = ray.GetPoint(distance);

        Vector3 direction = mousePos - firePoint.position;
        direction.y = 0;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion rotation =
            Quaternion.LookRotation(direction);

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            rotation);

        projectile.GetComponent<Projectile>().damage = damage;
    }
}
}
