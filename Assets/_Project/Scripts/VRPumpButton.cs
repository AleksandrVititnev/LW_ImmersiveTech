using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class VRPumpButton : MonoBehaviour
{
    [Header("Анимация кнопки")]
    [SerializeField] private Transform buttonVisual;

    [SerializeField]
    private Vector3 pressDirection =
        Vector3.back;

    [SerializeField, Min(0f)]
    private float pressDepth = 0.025f;

    [SerializeField, Min(0.01f)]
    private float pressDuration = 0.1f;

    [SerializeField, Min(0.01f)]
    private float releaseDuration = 0.15f;

    [Header("Событие нажатия")]
    public UnityEvent onPressed;

    private XRSimpleInteractable interactable;
    private Vector3 initialPosition;
    private Coroutine animationRoutine;
    private bool isAnimating;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();

        if (buttonVisual == null)
            buttonVisual = transform;

        initialPosition = buttonVisual.localPosition;
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        if (buttonVisual != null)
            buttonVisual.localPosition = initialPosition;

        isAnimating = false;
    }

    private void OnSelect(SelectEnterEventArgs args)
    {
        Press();
    }

    public void Press()
    {
        if (isAnimating)
            return;

        animationRoutine = StartCoroutine(AnimatePress());
    }

    private IEnumerator AnimatePress()
    {
        isAnimating = true;

        Vector3 start = initialPosition;

        Vector3 direction = pressDirection.normalized;

        Vector3 pressedPosition =
            initialPosition + direction * pressDepth;

        // Утапливаем кнопку
        yield return MoveButton(
            start,
            pressedPosition,
            pressDuration
        );

        // Вызываем событие после нажатия
        onPressed?.Invoke();

        // Возвращаем кнопку
        yield return MoveButton(
            pressedPosition,
            initialPosition,
            releaseDuration
        );

        isAnimating = false;
        animationRoutine = null;
    }

    private IEnumerator MoveButton(
        Vector3 from,
        Vector3 to,
        float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            t = t * t * (3f - 2f * t);

            buttonVisual.localPosition =
                Vector3.LerpUnclamped(from, to, t);

            yield return null;
        }

        buttonVisual.localPosition = to;
    }
}
