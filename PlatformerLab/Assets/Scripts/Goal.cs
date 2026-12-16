using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Goal : MonoBehaviour
{
    [SerializeField] private AudioClip goalSound;
    [Tooltip("Tick in the last level: shows 'Level complete!' instead of just playing a sound.")]
    [SerializeField] private bool endsLevel = false;

    private AudioSource audioSource;
    private bool triggered;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;

        if (endsLevel)
        {
            // GameManager plays the win jingle itself, so the pole sound is skipped here.
            GameManager.Instance.LevelComplete();
        }
        else
        {
            audioSource.PlayOneShot(goalSound);
        }
    }
}