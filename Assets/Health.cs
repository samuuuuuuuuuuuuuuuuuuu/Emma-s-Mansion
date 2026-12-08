using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public GameObject losePanel;

    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;

        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damage;

        Debug.Log(gameObject.name + " took " + damage + " damage.");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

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

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}