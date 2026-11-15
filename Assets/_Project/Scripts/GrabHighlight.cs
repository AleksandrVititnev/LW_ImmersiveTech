
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class GrabHighlight : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color hoverColor = Color.cyan;

    private XRGrabInteractable interactable;
    private Material materialInstance;
    private Color originalColor;

    private void Awake()
    {
        interactable = GetComponent<XRGrabInteractable>();

        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        if (targetRenderer == null) return;

        materialInstance = targetRenderer.material;
        originalColor = materialInstance.color;
    }

    private void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.hoverExited.AddListener(OnHoverExited);
    }

    private void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEntered);
        interactable.hoverExited.RemoveListener(OnHoverExited);
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (materialInstance != null)
            materialInstance.color = hoverColor;
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        if (materialInstance != null &&
            !interactable.isHovered)
            materialInstance.color = originalColor;
    }
}
