using UnityEngine;

public class WallMovement : MonoBehaviour
{
    [SerializeField] private GameObject target;
    AudioManager audioManager;
    private bool hasPassed = false;

    void Start()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
        if (target == null)
        {
            target = GameObject.Find("Target");
        }
    }

    void Update()
    {
        if (target == null) return;

        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, 1.5f * Time.deltaTime);

        // TRIGGER SOONER: Add a small buffer (e.g., + 1.0f or + 2.0f) so it plays as it reaches the player
        if (!hasPassed && transform.position.z <= target.transform.position.z + 1.5f)
        {
            hasPassed = true;

            if (audioManager != null && audioManager.NextWallSound != null)
            {
                audioManager.PlaySFX(audioManager.NextWallSound);
            }
        }
    }
}