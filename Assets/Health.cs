using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        Debug.Log(gameObject.name + " took " + damage + " damage.");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " died.");

        StarterAssets.FirstPersonController controller =
            GetComponent<StarterAssets.FirstPersonController>();

        if (controller != null)
        {
            controller.enabled = false;
        }

        StarterAssets.StarterAssetsInputs inputs =
            GetComponent<StarterAssets.StarterAssetsInputs>();

        if (inputs != null)
        {
            inputs.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}