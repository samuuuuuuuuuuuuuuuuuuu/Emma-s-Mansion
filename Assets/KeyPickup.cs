using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    private AudioSource audioSource;
    private bool isCollected = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            isCollected = true;

            // Make the key vanish and stop further collisions
            GetComponent<Renderer>().enabled = false;
            GetComponent<Collider>().enabled = false;

            // Play the audio without cutting it off
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}