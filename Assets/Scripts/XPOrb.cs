
using UnityEngine;

public class XPOrb : MonoBehaviour
{
    public int xpValue = 1;

    private bool collected = false;

    void OnTriggerEnter(Collider coll)
    {
        if (coll.CompareTag("Player") && !collected)
        {
            collected = true;

            UpgradeManager manager =
                FindObjectOfType<UpgradeManager>();

            manager.AddXP(xpValue);

            Destroy(gameObject);
        }
    }
}
