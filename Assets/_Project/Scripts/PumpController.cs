
using UnityEngine;

public class PumpController : MonoBehaviour
{
    public string pumpName = "Насос №1";
    public Renderer statusIndicator;

    public Color runningColor = Color.green;
    public Color stoppedColor = Color.red;
    public Color resetColor = Color.yellow;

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
        Debug.Log(pumpName + ": запущен");
    }

    public void StopPump()
    {
        state = PumpState.Stopped;
        UpdateIndicator();
        Debug.Log(pumpName + ": остановлен");
    }

    public void ResetPump()
    {
        state = PumpState.Reset;
        UpdateIndicator();
        Debug.Log(pumpName + ": состояние сброшено");
    }

    private void UpdateIndicator()
    {
        if (indicatorMaterial == null) return;

        Color color = state switch
        {
            PumpState.Running => runningColor,
            PumpState.Stopped => stoppedColor,
            _ => resetColor
        };

        indicatorMaterial.color = color;
    }
}
