using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
    public float damage = 100f;

    private void OnTriggerEnter(Collider other)
    {
        Health health = other.GetComponentInParent<Health>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}