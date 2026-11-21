using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class UIAudioManager : MonoBehaviour
{
    [Header("UI Sounds")]
    [SerializeField] private AudioClip clickSound;

    [Header("Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float clickVolume = 0.7f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void PlayClick()
    {
        if (clickSound == null)
        {
            Debug.LogWarning("UI Click Sound не назначен!");
            return;
        }

        audioSource.PlayOneShot(clickSound, clickVolume);
    }

    public void SetClickVolume(float volume)
    {
        clickVolume = Mathf.Clamp01(volume);
    }
}
