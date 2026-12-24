
using UnityEngine;
using UnityEngine.EventSystems;

public class PreviewModelRotator : MonoBehaviour, IDragHandler
{
    [Header("Model")]
    [SerializeField] private Transform target;
    [SerializeField] private float rotationSpeed = 0.4f;

    private Renderer[] modelRenderers;

    private void Awake()
    {
        if (target != null)
            modelRenderers = target.GetComponentsInChildren<Renderer>(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (target == null || modelRenderers == null ||
            modelRenderers.Length == 0)
            return;

        Bounds bounds = modelRenderers[0].bounds;

        for (int i = 1; i < modelRenderers.Length; i++)
        {
            bounds.Encapsulate(modelRenderers[i].bounds);
        }

        Vector3 center = bounds.center;

        target.RotateAround(
            center,
            Vector3.up,
            -eventData.delta.x * rotationSpeed
        );

        target.RotateAround(
            center,
            Vector3.right,
            eventData.delta.y * rotationSpeed
        );
    }
}
