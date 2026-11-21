using UnityEngine;

public class AudioSettingsManager : MonoBehaviour
{
    public static AudioSettingsManager Instance { get; private set; }

    private const string VolumeKey = "MasterVolume";
    private const string MuteKey = "MasterMuted";

    public float Volume { get; private set; }
    public bool IsMuted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Volume = PlayerPrefs.GetFloat(VolumeKey, 0.7f);
        IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;

        ApplyVolume();
    }

    public void SetVolume(float value)
    {
        Volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, Volume);
        PlayerPrefs.Save();

        ApplyVolume();
    }

    public void SetMuted(bool muted)
    {
        IsMuted = muted;
        PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
        PlayerPrefs.Save();

        ApplyVolume();
    }

    private void ApplyVolume()
    {
        AudioListener.volume = IsMuted ? 0f : Volume;
    }
}
