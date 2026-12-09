using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class NoteInteractable : MonoBehaviour
{
    [Header("Note UI")]
    public GameObject notePanel;
    public Image noteImage;
    public Sprite noteSprite;

    [Header("Audio")] 
    public AudioSource noteAudio; 

    [Header("Interaction Prompt")]
    public GameObject readPrompt;

    [Header("Debugging")]
    public bool showDebugMessages = true;

    private bool playerInRange;
    private bool noteOpen;

    private void Start()
    {
        
        if (noteAudio == null)
        {
            noteAudio = GetComponent<AudioSource>();
        }

        if (notePanel != null)
        {
            notePanel.SetActive(false);
        }

        if (readPrompt != null)
        {
            readPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (showDebugMessages)
            {
                Debug.Log("E pressed. Player in range: " + playerInRange);
            }

            if (noteOpen)
            {
                CloseNote();
            }
            else if (playerInRange)
            {
                OpenNote();
            }
        }

        if (noteOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseNote();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInRange = true;

        if (!noteOpen && readPrompt != null)
        {
            readPrompt.SetActive(true);
        }

        if (showDebugMessages)
        {
            Debug.Log("Entered note trigger: " + other.name);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInRange = false;

        if (readPrompt != null)
        {
            readPrompt.SetActive(false);
        }

        if (showDebugMessages)
        {
            Debug.Log("Exited note trigger.");
        }
    }

    private void OpenNote()
    {
        if (notePanel == null || noteImage == null || noteSprite == null)
        {
            Debug.LogError("NoteInteractable is missing a UI reference or note sprite.");
            return;
        }

        noteImage.sprite = noteSprite;
        notePanel.SetActive(true);
        noteOpen = true;

        if (noteAudio != null && noteAudio.clip != null)
        {
            noteAudio.PlayOneShot(noteAudio.clip);
        }

        if (readPrompt != null)
        {
            readPrompt.SetActive(false);
        }

        if (showDebugMessages)
        {
            Debug.Log("Opened note: " + noteSprite.name);
        }
    }

    public void CloseNote()
    {
        if (notePanel != null)
        {
            notePanel.SetActive(false);
        }

        noteOpen = false;

        if (playerInRange && readPrompt != null)
        {
            readPrompt.SetActive(true);
        }

        if (showDebugMessages)
        {
            Debug.Log("Closed note.");
        }
    }
}