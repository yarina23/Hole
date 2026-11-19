using UnityEngine;

public class WallMovement : MonoBehaviour
{
    [SerializeField] private GameObject target;
    AudioManager audioManager;
    private bool hasPassed = false;
    public ScoreManager scoreManager;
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

        
        if (!hasPassed && transform.position.z <= target.transform.position.z + 1.5f)
        {
            hasPassed = true;

            if (audioManager != null && audioManager.NextWallSound != null)
            {
                audioManager.PlaySFX(audioManager.NextWallSound);
            }
            ScoreManager sm = FindFirstObjectByType<ScoreManager>();
            if (sm != null)
            {
                sm.ChangeScore(1);
            }
        }
    }
}