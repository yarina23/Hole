using UnityEngine;

public class WallMovement : MonoBehaviour
{
    [SerializeField] private GameObject target;

    [Header("Score Speed Progression")]
    public float baseSpeed = 1.5f;
    public float speedIncreasePerPoint = 0.10f; // How much faster walls get per wall passed
    public float maxWallSpeed = 8f;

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

        ScoreManager sm = FindFirstObjectByType<ScoreManager>();
        int score = sm != null ? sm.currentScore : 0;

        float currentWallSpeed = Mathf.Min(
            baseSpeed + (score * speedIncreasePerPoint),
            maxWallSpeed
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.transform.position,
            currentWallSpeed * Time.deltaTime
        );

        if (!hasPassed && transform.position.z <= target.transform.position.z + 1.5f)
        {
            hasPassed = true;

            if (audioManager != null && audioManager.NextWallSound != null)
            {
                audioManager.PlaySFX(audioManager.NextWallSound);
            }

            if (sm != null)
            {
                sm.ChangeScore(1);
            }
        }
    }
}