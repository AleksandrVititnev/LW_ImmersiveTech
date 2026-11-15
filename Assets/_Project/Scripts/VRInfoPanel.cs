
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class VRInfoPanel : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    public TMP_Text infoText;

    [TextArea(3, 8)]
    public string message =
        "Насосная станция готова к работе.";

    [Header("Controller")]
    public InputActionProperty showAction;

    private void OnEnable()
    {
        showAction.action?.Enable();
    }

    private void Start()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    private void Update()
    {
        if (showAction.action != null &&
            showAction.action.WasPressedThisFrame())
        {
            TogglePanel();
        }
    }

    public void TogglePanel()
    {
        if (infoPanel == null) return;

        bool show = !infoPanel.activeSelf;

        if (show && infoText != null)
            infoText.text = message;

        infoPanel.SetActive(show);
    }

    private void OnDisable()
    {
        // Не отключаем общую XRI Input Action:
        // её могут использовать другие компоненты.
    }
}
