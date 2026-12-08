using UnityEngine;

public class MovementAudio : MonoBehaviour
{
    private AudioSource audioSource;
    private Vector3 lastPosition;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        lastPosition = transform.position;
    }

    void Update()
    {
        // Check if the object moved beyond a tiny threshold
        bool isMoving = Vector3.Distance(transform.position, lastPosition) > 0.001f;

        if (isMoving)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }

        lastPosition = transform.position;
    }
}