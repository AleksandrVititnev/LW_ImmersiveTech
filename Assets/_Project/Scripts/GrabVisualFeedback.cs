using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class GrabVisualFeedback : MonoBehaviour
{
    [Header("Colors")]
    [SerializeField] private Color hoverColor = Color.yellow;
    [SerializeField] private Color grabbedColor = Color.cyan;

    [Header("Settings")]
    [SerializeField] private bool includeInactiveChildren = false;

    private XRGrabInteractable grabInteractable;

    private Renderer[] renderers;
    private Material[][] materials;
    private Color[][] originalColors;

    private bool isHovered;
    private bool isGrabbed;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        // Находим все Renderer на объекте и у его детей.
        renderers = GetComponentsInChildren<Renderer>(
            includeInactiveChildren);

        materials = new Material[renderers.Length][];
        originalColors = new Color[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            // Создаём экземпляры материалов для этого Renderer.
            materials[i] = renderers[i].materials;
            originalColors[i] = new Color[materials[i].Length];

            for (int j = 0; j < materials[i].Length; j++)
            {
                Material mat = materials[i][j];

                if (mat != null && mat.HasProperty("_BaseColor"))
                    originalColors[i][j] = mat.GetColor("_BaseColor");
                else if (mat != null && mat.HasProperty("_Color"))
                    originalColors[i][j] = mat.GetColor("_Color");
            }
        }
    }

    private void OnEnable()
    {
        grabInteractable.hoverEntered.AddListener(OnHoverEnter);
        grabInteractable.hoverExited.AddListener(OnHoverExit);

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.hoverEntered.RemoveListener(OnHoverEnter);
        grabInteractable.hoverExited.RemoveListener(OnHoverExit);

        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);

        isHovered = false;
        isGrabbed = false;

        ApplyColors();
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        isHovered = true;
        ApplyColors();
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        isHovered = grabInteractable.isHovered;
        ApplyColors();
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        ApplyColors();
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = grabInteractable.isSelected;
        isHovered = grabInteractable.isHovered;

        ApplyColors();
    }

    private void ApplyColors()
    {
        if (materials == null)
            return;

        for (int i = 0; i < materials.Length; i++)
        {
            for (int j = 0; j < materials[i].Length; j++)
            {
                Material mat = materials[i][j];

                if (mat == null)
                    continue;

                Color color = originalColors[i][j];

                if (isGrabbed)
                    color = grabbedColor;
                else if (isHovered)
                    color = hoverColor;

                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", color);
                else if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", color);
            }
        }
    }

    private void OnDestroy()
    {
        if (materials == null)
            return;

        // Освобождаем созданные экземпляры материалов.
        foreach (Material[] rendererMaterials in materials)
        {
            foreach (Material mat in rendererMaterials)
            {
                if (mat != null)
                    Destroy(mat);
            }
        }
    }
}
