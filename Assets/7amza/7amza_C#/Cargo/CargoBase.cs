using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class CargoBase : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] protected CargoStats stats;
    [SerializeField] private Transform attachPoint;

    private Rigidbody rb;
    private float currentIntegrity = 100f;
    private float lastHitTime = -10f;
    private bool isAttached;
    private bool isDestroyed;
    private bool isDelivered;

    public event Action<float> OnIntegrityChanged;
    public event Action<string> OnCargoDestroyed;
    public event Action OnCargoDelivered;

    public CargoStats Stats => stats;
    public Rigidbody Rb => rb;
    public Transform AttachPoint => attachPoint != null ? attachPoint : transform;
    public float CurrentIntegrity => currentIntegrity;
    public bool IsAttached => isAttached;
    public bool IsDestroyed => isDestroyed;
    public bool IsDelivered => isDelivered;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (stats != null)
        {
            rb.mass = stats.mass;
            rb.linearDamping = stats.swingDamping * 0.2f;
            rb.angularDamping = stats.swingDamping * 1.5f;
        }
    }

    public void SetAttachedState(bool attached)
    {
        isAttached = attached;
    }

    public void MarkDelivered()
    {
        if (isDestroyed || isDelivered) return;
        isDelivered = true;
        OnCargoDelivered?.Invoke();
    }

    // Called by hazards like lasers or presses for instant destruction
    public void DestroyCargo(string reason = "Cargo destroyed")
    {
        if (isDestroyed || isDelivered) return;

        isDestroyed = true;
        currentIntegrity = 0f;
        OnIntegrityChanged?.Invoke(currentIntegrity);
        OnCargoDestroyed?.Invoke(reason);

        // Disable cargo visuals/physics until checkpoint reset or restart
        gameObject.SetActive(false);
    }

    // Called when the drone hits a wall without the cargo making direct contact
    public void ApplyDroneImpact(float droneImpactSpeed)
    {
        if (stats == null || isDestroyed || isDelivered) return;
        if (Time.time - lastHitTime < stats.repeatHitWindow) return;

        float transferredSpeed = droneImpactSpeed * stats.transferFactor;
        EvaluateImpactSpeed(transferredSpeed, false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (stats == null || isDestroyed || isDelivered) return;
        if (Time.time - lastHitTime < stats.repeatHitWindow) return;

        // Calculate normal impact speed in m/s (ignoring glancing scrapes)
        float maxNormalSpeed = 0f;
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);
            float normalSpeed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, contact.normal));
            if (normalSpeed > maxNormalSpeed)
            {
                maxNormalSpeed = normalSpeed;
            }
        }

        bool isLanding = collision.contactCount > 0 && collision.GetContact(0).normal.y > 0.65f;
        EvaluateImpactSpeed(maxNormalSpeed, isLanding);
    }

    private void EvaluateImpactSpeed(float impactSpeed, bool isLanding)
    {
        if (impactSpeed < stats.damageThreshold) return;

        lastHitTime = Time.time;

        if (impactSpeed >= stats.destroyThreshold)
        {
            DestroyCargo("Critical impact");
            return;
        }

        float multiplier = isLanding ? stats.damageFactor * stats.landingDamageFactor : stats.damageFactor;
        float damage = (impactSpeed - stats.damageThreshold) * multiplier;

        currentIntegrity = Mathf.Clamp(currentIntegrity - damage, 0f, 100f);
        OnIntegrityChanged?.Invoke(currentIntegrity);

        if (currentIntegrity <= 0f)
        {
            DestroyCargo("Integrity depleted");
        }
    }
}