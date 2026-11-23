using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class RigidbodyMassController : MonoBehaviour
{
    [Header("Mass Settings")]
    [SerializeField, Min(0.01f)]
    private float grabbedMass = 0.2f;

    [Header("Visual Feedback")]
    [SerializeField] private TMP_Text massText;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color grabbedColor = Color.cyan;

    private Rigidbody rb;
    private XRGrabInteractable interactable;
    private float originalMass;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        interactable = GetComponent<XRGrabInteractable>();

        originalMass = rb.mass;
        UpdateMassDisplay(false);
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnRelease);

        if (rb != null)
        {
            rb.mass = originalMass;
            UpdateMassDisplay(false);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        rb.mass = grabbedMass;
        UpdateMassDisplay(true);

        Debug.Log("Масса инструмента: " + rb.mass + " кг");
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (interactable.isSelected)
            return;

        rb.mass = originalMass;
        UpdateMassDisplay(false);

        Debug.Log("Масса восстановлена: " + rb.mass + " кг");
    }

    private void UpdateMassDisplay(bool grabbed)
    {
        if (massText == null)
            return;

        massText.text = "МАССА: " +
            rb.mass.ToString("F1") + " кг";

        massText.color = grabbed
            ? grabbedColor
            : normalColor;
    }
}
