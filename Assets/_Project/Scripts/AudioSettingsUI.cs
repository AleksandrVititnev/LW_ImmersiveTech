using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle muteToggle;
    [SerializeField] private TMP_Text volumeText;

    private void Start()
    {
        if (AudioSettingsManager.Instance == null)
        {
            Debug.LogError("AudioSettingsManager не найден!");
            return;
        }

        var manager = AudioSettingsManager.Instance;

        // Восстанавливаем сохранённые значения
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.wholeNumbers = false;

        volumeSlider.SetValueWithoutNotify(manager.Volume);
        muteToggle.SetIsOnWithoutNotify(manager.IsMuted);

        UpdateVolumeText(manager.Volume);

        // Подписываемся на изменения UI
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        muteToggle.onValueChanged.AddListener(OnMuteChanged);
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);

        if (muteToggle != null)
            muteToggle.onValueChanged.RemoveListener(OnMuteChanged);
    }

    public void OnVolumeChanged(float value)
    {
        AudioSettingsManager.Instance?.SetVolume(value);
        UpdateVolumeText(value);
    }

    public void OnMuteChanged(bool isMuted)
    {
        AudioSettingsManager.Instance?.SetMuted(isMuted);
    }

    private void UpdateVolumeText(float value)
    {
        if (volumeText != null)
            volumeText.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}
