
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
[RequireComponent(typeof(VRPumpButton))]
public class VRButtonTrigger : MonoBehaviour
{
    [SerializeField] private InputActionProperty triggerAction;

    private XRSimpleInteractable interactable;
    private VRPumpButton button;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        button = GetComponent<VRPumpButton>();
    }

    private void Update()
    {
        if (triggerAction.action == null)
            return;

        if (triggerAction.action.WasPressedThisFrame()
            && interactable.isHovered)
        {
            button.Press();
        }
    }

    private void OnEnable()
    {
        triggerAction.action?.Enable();
    }
}
