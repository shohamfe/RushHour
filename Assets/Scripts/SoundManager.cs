using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickClip;

    private void Update()
    {
        // Plays sound on any mouse click
        if (audioSource != null && clickClip != null && Input.GetMouseButtonDown(0))
            audioSource.PlayOneShot(clickClip);
    }
}