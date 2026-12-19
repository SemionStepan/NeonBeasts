
using UnityEngine;
using UnityEngine.EventSystems;

public class PreviewModelRotator : MonoBehaviour, IDragHandler
{
    [SerializeField] private Transform target;
    [SerializeField] private float rotationSpeed = 0.4f;

    public void OnDrag(PointerEventData eventData)
    {
        if (target == null)
            return;

        target.Rotate(
            Vector3.up,
            -eventData.delta.x * rotationSpeed,
            Space.World
        );

        target.Rotate(
            Vector3.right,
            eventData.delta.y * rotationSpeed,
            Space.World
        );
    }
}
