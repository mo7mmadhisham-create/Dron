using UnityEngine;

public class DeliveryIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DroneCargoLink cargoLink;
    [SerializeField] private Transform arrowPivot;
    [SerializeField] private Transform deliveryTarget;

    [Header("Settings")]
    [SerializeField] private float rotateSpeed = 10f;
    [SerializeField] private bool hideWhenClose = true;
    [SerializeField] private float hideDistance = 3f;

    private bool isTracking;

    private void Awake()
    {
        if (cargoLink == null)
        {
            cargoLink = GetComponent<DroneCargoLink>();
        }

        if (arrowPivot != null)
        {
            arrowPivot.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (cargoLink != null)
        {
            cargoLink.OnCargoPickedUp += HandleCargoPickedUp;
            cargoLink.OnCargoReleased += HandleCargoReleased;
        }
    }

    private void OnDisable()
    {
        if (cargoLink != null)
        {
            cargoLink.OnCargoPickedUp -= HandleCargoPickedUp;
            cargoLink.OnCargoReleased -= HandleCargoReleased;
        }
    }

    private void Update()
    {
        if (!isTracking || arrowPivot == null || deliveryTarget == null) return;

        // Keep arrow rotation on the horizontal plane so it points clearly toward the drop zone
        Vector3 flatDirection = deliveryTarget.position - arrowPivot.position;
        flatDirection.y = 0f;

        bool shouldShow = !hideWhenClose || flatDirection.magnitude > hideDistance;
        if (arrowPivot.gameObject.activeSelf != shouldShow)
        {
            arrowPivot.gameObject.SetActive(shouldShow);
        }

        if (shouldShow && flatDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatDirection);
            arrowPivot.rotation = Quaternion.Slerp(arrowPivot.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }
    }

    private void HandleCargoPickedUp(CargoBase cargo)
    {
        if (deliveryTarget == null)
        {
            DeliveryZone zone = FindFirstObjectByType<DeliveryZone>();
            if (zone != null)
            {
                deliveryTarget = zone.transform;
            }
        }

        isTracking = deliveryTarget != null;
        if (arrowPivot != null)
        {
            arrowPivot.gameObject.SetActive(isTracking);
        }
    }

    private void HandleCargoReleased()
    {
        isTracking = false;
        if (arrowPivot != null)
        {
            arrowPivot.gameObject.SetActive(false);
        }
    }
}