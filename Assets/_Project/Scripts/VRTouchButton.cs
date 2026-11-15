using UnityEngine;

public class VRTouchButton : MonoBehaviour
{
    [SerializeField]
    private VRPumpButton pumpButton;

    [SerializeField]
    private float cooldown = 0.3f;

    private float lastPressTime = -999f;

    private void Awake()
    {
        if (pumpButton == null)
            pumpButton = GetComponentInParent<VRPumpButton>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Реагируем только на VR-точку касания
        if (other.GetComponent<VRTouchTip>() == null)
            return;

        if (Time.time - lastPressTime < cooldown)
            return;

        if (pumpButton == null)
            return;

        lastPressTime = Time.time;

        pumpButton.Press();

        Debug.Log("Кнопка нажата касанием!");
    }
}
