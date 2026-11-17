using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource SFXScouce;
    public AudioClip backgroundMusic;
    public AudioClip jumpSound;
    public AudioClip crouchSound;
    public AudioClip NextWallSound;
    public AudioClip LevelFailedSound;
    public AudioClip OuchSound;

    private void Start()
    {
        audioSource.clip = backgroundMusic;
        audioSource.Play(); 
    }
    public void PlaySFX (AudioClip clip)
    {
        SFXScouce.PlayOneShot(clip);
    }
}