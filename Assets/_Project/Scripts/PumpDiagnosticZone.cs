using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Collider))]
public class PumpDiagnosticZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private TrainingScenarioManager scenarioManager;

    [SerializeField]
    private XRGrabInteractable requiredTool;

    private bool toolInsideZone;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        XRGrabInteractable tool =
            other.GetComponentInParent<XRGrabInteractable>();

        if (tool == null || tool != requiredTool)
            return;

        // Инструмент уже внутри зоны:
        // повторное событие не обрабатываем.
        if (toolInsideZone)
            return;

        toolInsideZone = true;

        if (!tool.isSelected)
            return;

        Debug.Log("Диагностический контакт зафиксирован");

        if (scenarioManager != null)
            scenarioManager.ReportDiagnosticContact(tool);
    }

    private void OnTriggerExit(Collider other)
    {
        XRGrabInteractable tool =
            other.GetComponentInParent<XRGrabInteractable>();

        if (tool == null || tool != requiredTool)
            return;

        toolInsideZone = false;
    }
}
