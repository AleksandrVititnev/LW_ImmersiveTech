using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class HoverScaleFeedback : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private Transform visualRoot;

    [Header("Scale Settings")]
    [SerializeField, Range(1f, 1.5f)]
    private float hoverMultiplier = 1.15f;

    [SerializeField] private float scaleSpeed = 8f;

    private XRGrabInteractable grabInteractable;
    private Vector3 originalScale;
    private bool isHovered;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (visualRoot != null)
            originalScale = visualRoot.localScale;
    }

    private void OnEnable()
    {
        grabInteractable.hoverEntered.AddListener(OnHoverEnter);
        grabInteractable.hoverExited.AddListener(OnHoverExit);
    }

    private void OnDisable()
    {
        grabInteractable.hoverEntered.RemoveListener(OnHoverEnter);
        grabInteractable.hoverExited.RemoveListener(OnHoverExit);

        isHovered = false;

        if (visualRoot != null)
            visualRoot.localScale = originalScale;
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        isHovered = true;
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        isHovered = grabInteractable.isHovered;
    }

    private void Update()
    {
        if (visualRoot == null)
            return;

        Vector3 targetScale = isHovered
            ? originalScale * hoverMultiplier
            : originalScale;

        visualRoot.localScale = Vector3.Lerp(
            visualRoot.localScale,
            targetScale,
            Time.deltaTime * scaleSpeed
        );
    }
}
