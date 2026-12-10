using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public static bool HasKey { get; private set; }

    private AudioSource audioSource;
    private bool isCollected;

    private void Awake()
    {
        HasKey = false;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !IsPlayer(other))
        {
            return;
        }

        isCollected = true;
        HasKey = true;

        Debug.Log("Key collected. HasKey = " + HasKey);

        // Hide the key visually.
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer keyRenderer in renderers)
        {
            keyRenderer.enabled = false;
        }

        // Stop the player from collecting it again.
        Collider[] colliders = GetComponentsInChildren<Collider>();

        foreach (Collider keyCollider in colliders)
        {
            keyCollider.enabled = false;
        }

        // Play the sound without destroying the object.
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") ||
               other.transform.root.CompareTag("Player");
    }
}