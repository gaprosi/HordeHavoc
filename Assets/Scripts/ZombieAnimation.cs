using UnityEngine;

public class ZombieAnimation : MonoBehaviour
{
    public float bobSpeed = 8f;
    public float bobHeight = 0.06f;
    public float swayAmount = 5f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        float bob = Mathf.Sin(Time.time * bobSpeed)
                    * bobHeight;

        transform.localPosition = startPosition
                                  + Vector3.up * bob;
    }

    void LateUpdate()
    {
        float sway = Mathf.Sin(Time.time * bobSpeed)
                     * swayAmount;

        Vector3 rotation = transform.localEulerAngles;
        rotation.z = sway;

        transform.localEulerAngles = rotation;
    }
}