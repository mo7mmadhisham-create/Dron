using UnityEngine;

[CreateAssetMenu(fileName = "NewCargoStats", menuName = "ChronoCourier/Cargo Stats")]
public class CargoStats : ScriptableObject
{
    [Header("Identity")]
    public string cargoName = "Standard Cargo";

    [Header("Physics")]
    public float mass = 0.8f;
    public float swingDamping = 3f;

    [Header("Drone Modifiers")]
    public float speedMultiplier = 1f;
    public float accelerationMultiplier = 1f;
    public float turnMultiplier = 1f;
    public float hoverHeightOffset = 0f;
    public float fallGravityMultiplier = 1f;
    public float windResistance = 0f;

    [Header("Integrity & Damage")]
    public float damageThreshold = 5f;
    public float damageFactor = 8f;
    public float landingDamageFactor = 1f;
    public float destroyThreshold = 14f;
    [Range(0f, 1f)] public float transferFactor = 0.4f;
    public float repeatHitWindow = 0.25f;
    public float lowIntegrityLevel = 25f;
}