using UnityEngine;

[CreateAssetMenu(fileName = "NewDroneStats", menuName = "ChronoCourier/Drone Stats")]
public class DroneStats : ScriptableObject
{
    [Header("Movement")]
    public float maxSpeed = 14f;
    public float acceleration = 28f;
    public float braking = 20f;
    public float turnRate = 120f;
    public float tiltAngle = 15f;
    [Range(0f, 1f)] public float airControl = 0.35f;

    [Header("Hover")]
    public float hoverHeight = 1.6f;
    public float minHeight = 0.8f;
    public float maxHeight = 2.8f;
    public float heightChangeSpeed = 3.5f;
    public float liftRange = 3.5f;
    public float hoverStability = 18f;
    public float hoverDamping = 6f;

    [Header("Battery")]
    public float startingBattery = 100f;
    public float drainRate = 1f;
    public float capsuleRefill = 20f;
    public float lowBatteryLevel = 20f;

    [Header("Boost")]
    public float boostSpeedMultiplier = 1.65f;
    public float boostDuration = 1.2f;
    public float boostBatteryCost = 12f;

    [Header("Chrono Shift")]
    public float chronoBatteryDrain = 8f;
    public float chronoMinToActivate = 10f;

    [Header("Cargo Link")]
    public float ropeLength = 1.2f;
    public float swingDamping = 4f;
    public float pickupRadius = 2.2f;

    [Header("Physics")]
    public float baseMass = 1.5f;
    [Range(0f, 1f)] public float bounciness = 0.25f;
}