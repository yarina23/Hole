using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCrouch : MonoBehaviour
{
    [Header("Crouch Settings")]
    public float crouchingSpeed = 15f;
    public float crouchRadius = 0.25f; // The smaller radius when crouching
    private float normalRadius;

    private SphereCollider sphereCollider;
    private Vector3 normalCenter;
    private Vector3 crouchCenter;
    private float normalScaleY;
    private bool wasCrouching = false;
    AudioManager audioManager;
    private playerMovement playerMovement;

   
    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
    }
    void Start()
    {
        playerMovement = GetComponent<playerMovement>();
        sphereCollider = GetComponent<SphereCollider>();
        if (sphereCollider != null)
        {
            normalRadius = sphereCollider.radius;
            normalCenter = sphereCollider.center;
            normalScaleY = transform.localScale.y;

            // Shift the collider center downward so the bottom stays locked to the ground
            float radiusDifference = normalRadius - crouchRadius;
            crouchCenter = new Vector3(normalCenter.x, normalCenter.y - radiusDifference, normalCenter.z);
            
        }
    }

    void Update()
    {
        if (Keyboard.current == null || sphereCollider == null) return;

        bool isCrouching = Keyboard.current.shiftKey.IsPressed(); //

        if (isCrouching && !wasCrouching)
        {
            if (audioManager != null && audioManager.crouchSound != null)
            {
                audioManager.PlaySFX(audioManager.crouchSound);
            }
        }
        if (playerMovement != null)
        {
            playerMovement.isCrouching = isCrouching;
        }
        wasCrouching = isCrouching;

        // Target values based on whether Shift is held
        float targetRadius = isCrouching ? crouchRadius : normalRadius;
        Vector3 targetCenter = isCrouching ? crouchCenter : normalCenter;
        float targetScaleY = isCrouching ? 0.5f : normalScaleY;

        // Smoothly transition the collider size and visual scale
        sphereCollider.radius = Mathf.Lerp(sphereCollider.radius, targetRadius, Time.deltaTime * crouchingSpeed);
        sphereCollider.center = Vector3.Lerp(sphereCollider.center, targetCenter, Time.deltaTime * crouchingSpeed);

        Vector3 currentScale = transform.localScale;
        currentScale.y = Mathf.Lerp(currentScale.y, targetScaleY, Time.deltaTime * crouchingSpeed);
        transform.localScale = currentScale; 
        
    }
}