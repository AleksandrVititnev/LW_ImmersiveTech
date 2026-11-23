using UnityEngine;

public class VRBillboard : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    private void LateUpdate()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
            return;

        // Направление от камеры к табличке.
        Vector3 direction =
            transform.position - targetCamera.transform.position;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        transform.rotation = Quaternion.LookRotation(
            direction,
            Vector3.up
        );
    }
}
