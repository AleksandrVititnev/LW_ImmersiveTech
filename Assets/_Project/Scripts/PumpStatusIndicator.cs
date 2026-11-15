using UnityEngine;

public class PumpStatusIndicator : MonoBehaviour
{
    public Renderer indicatorRenderer;

    public Color runningColor = Color.green;
    public Color stoppedColor = Color.red;

    private Material indicatorMaterial;

    void Start()
    {
        if (indicatorRenderer == null) return;

        indicatorMaterial = indicatorRenderer.material;
        SetRunning(false);
    }

    public void SetRunning(bool running)
    {
        if (indicatorMaterial == null) return;

        Color color = running
            ? runningColor
            : stoppedColor;

        indicatorMaterial.color = color;

        Debug.Log(running
            ? "Насос запущен"
            : "Насос остановлен");
    }

    public void StartPump()
    {
        SetRunning(true);
    }

    public void StopPump()
    {
        SetRunning(false);
    }
}
