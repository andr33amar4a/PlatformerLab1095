using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Goal : MonoBehaviour
{
    [SerializeField] private AudioClip goalSound;

    private AudioSource audioSource;
    private bool played;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound, so it isn't quiet because of camera distance
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (played || !other.CompareTag("Player")) return;

        played = true;
        audioSource.PlayOneShot(goalSound);
    }
}