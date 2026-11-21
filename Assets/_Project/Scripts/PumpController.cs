using TMPro;
using UnityEngine;

public class PumpController : MonoBehaviour
{
    public string pumpName = "Насос №1";
    public Renderer statusIndicator;

    public Color runningColor = Color.green;
    public Color stoppedColor = Color.red;
    public Color resetColor = Color.yellow;

    [SerializeField] private TMP_Text statusText;

    [Header("Pump Audio")]
    [SerializeField] private AudioSource pumpAudioSource;

    private Material indicatorMaterial;

    private enum PumpState
    {
        Stopped,
        Running,
        Reset
    }

    private PumpState state = PumpState.Stopped;

    private void Awake()
    {
        if (statusIndicator != null)
            indicatorMaterial = statusIndicator.material;

        UpdateIndicator();
    }

    public void StartPump()
    {
        state = PumpState.Running;
        UpdateIndicator();

        if (pumpAudioSource != null && !pumpAudioSource.isPlaying)
        {
            pumpAudioSource.Play();
        }

        Debug.Log(pumpName + ": запущен");
    }

    public void StopPump()
    {
        state = PumpState.Stopped;
        UpdateIndicator();

        if (pumpAudioSource != null)
        {
            pumpAudioSource.Stop();
        }

        Debug.Log(pumpName + ": остановлен");
    }

    public void ResetPump()
    {
        state = PumpState.Reset;
        UpdateIndicator();

        if (pumpAudioSource != null)
        {
            pumpAudioSource.Stop();
        }

        Debug.Log(pumpName + ": состояние сброшено");
    }

    private void UpdateIndicator()
    {
        if (indicatorMaterial != null)
        {
            Color color = state switch
            {
                PumpState.Running => runningColor,
                PumpState.Stopped => stoppedColor,
                _ => resetColor
            };

            indicatorMaterial.color = color;
        }

        if (statusText != null)
        {
            switch (state)
            {
                case PumpState.Running:
                    statusText.text = "● РАБОТАЕТ";
                    statusText.color = runningColor;
                    break;

                case PumpState.Stopped:
                    statusText.text = "● ОСТАНОВЛЕН";
                    statusText.color = stoppedColor;
                    break;

                case PumpState.Reset:
                    statusText.text = "● ОЖИДАНИЕ";
                    statusText.color = resetColor;
                    break;
            }
        }
    }
}
