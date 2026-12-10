using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DeliveryZone : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float requiredHoldTime = 1f;
    [SerializeField] private bool releaseOnDelivery = true;

    private CargoBase trackedCargo;
    private float currentHoldTimer;

    public event Action<float> OnDeliveryProgress;
    public event Action<CargoBase> OnCargoDelivered;

    public float Progress => requiredHoldTime > 0f ? Mathf.Clamp01(currentHoldTimer / requiredHoldTime) : 1f;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void Update()
    {
        if (trackedCargo == null) return;

        // Cancel progress if the cargo gets destroyed while inside the zone
        if (trackedCargo.IsDestroyed || trackedCargo.IsDelivered || !trackedCargo.gameObject.activeInHierarchy)
        {
            ResetZone();
            return;
        }

        currentHoldTimer += Time.deltaTime;
        OnDeliveryProgress?.Invoke(Progress);

        if (currentHoldTimer >= requiredHoldTime)
        {
            CompleteDelivery(trackedCargo);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (trackedCargo != null) return;

        CargoBase cargo = other.GetComponentInParent<CargoBase>();
        if (cargo != null && !cargo.IsDestroyed && !cargo.IsDelivered)
        {
            trackedCargo = cargo;
            currentHoldTimer = 0f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (trackedCargo == null) return;

        CargoBase cargo = other.GetComponentInParent<CargoBase>();
        if (cargo == trackedCargo)
        {
            ResetZone();
        }
    }

    private void CompleteDelivery(CargoBase cargo)
    {
        if (releaseOnDelivery)
        {
            DroneCargoLink link = FindFirstObjectByType<DroneCargoLink>();
            if (link != null && link.CurrentCargo == cargo)
            {
                link.ReleaseCargo();
            }
        }

        cargo.MarkDelivered();
        Debug.Log($"[DeliveryZone] Delivered: {cargo.name}");

        OnCargoDelivered?.Invoke(cargo);
        ResetZone();
    }

    private void ResetZone()
    {
        trackedCargo = null;
        currentHoldTimer = 0f;
        OnDeliveryProgress?.Invoke(0f);
    }
}