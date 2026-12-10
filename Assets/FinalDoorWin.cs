using UnityEngine;

public class FinalDoorWin : MonoBehaviour
{
    public GameObject winPanel;

    private bool hasWon;

    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (hasWon || !IsPlayer(other))
        {
            return;
        }

        Debug.Log("Player reached final door. HasKey = " + KeyPickup.HasKey);

        if (!KeyPickup.HasKey)
        {
            return;
        }

        hasWon = true;

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("WinPanel is not assigned.");
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        Debug.Log("WIN SCREEN ACTIVATED.");
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") ||
               other.transform.root.CompareTag("Player");
    }
}