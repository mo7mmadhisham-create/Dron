using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DroneStats stats;
    [SerializeField] private Transform visuals;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private DroneCargoLink cargoLink;
    private float targetHoverHeight;
    private bool isGrounded;
    private bool isBoosting;
    private float boostTimer;
    private float currentBattery;

    private Vector2 moveInput;
    private float heightInput;

    public bool IsGrounded => isGrounded;
    public bool IsBoosting => isBoosting;
    public float CurrentBattery => currentBattery;
    public float CurrentSpeed => new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cargoLink = GetComponent<DroneCargoLink>();

        rb.mass = stats.baseMass;
        targetHoverHeight = stats.hoverHeight;
        currentBattery = stats.startingBattery;
    }

    private void Update()
    {
        ReadInput();
        HandleHeightTarget();
        HandleBoostTimer();
        UpdateVisualTilt();
    }

    private void FixedUpdate()
    {
        ApplyHover();
        ApplyMovement();
        ApplyTurning();
    }

    private void ReadInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float forward = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        float turn = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        moveInput = new Vector2(turn, forward);

        heightInput = (kb.spaceKey.isPressed ? 1f : 0f) - (kb.leftCtrlKey.isPressed ? 1f : 0f);

        if (kb.leftShiftKey.wasPressedThisFrame && !isBoosting)
        {
            TryActivateBoost();
        }
    }

    private void HandleHeightTarget()
    {
        if (!isGrounded || Mathf.Approximately(heightInput, 0f)) return;

        targetHoverHeight += heightInput * stats.heightChangeSpeed * Time.deltaTime;
        targetHoverHeight = Mathf.Clamp(targetHoverHeight, stats.minHeight, stats.maxHeight);
    }

    private void TryActivateBoost()
    {
        if (currentBattery < stats.boostBatteryCost) return;

        currentBattery -= stats.boostBatteryCost;
        isBoosting = true;
        boostTimer = stats.boostDuration;
    }

    private void HandleBoostTimer()
    {
        if (!isBoosting) return;

        boostTimer -= Time.deltaTime;
        if (boostTimer <= 0f)
        {
            isBoosting = false;
        }
    }

    private void ApplyHover()
    {
        CargoStats cargoStats = GetActiveCargoStats();

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, stats.liftRange, groundLayer))
        {
            isGrounded = true;

            // Positive offset lowers the drone slightly under heavy load
            float heightOffset = cargoStats != null ? cargoStats.hoverHeightOffset : 0f;
            float effectiveHeight = Mathf.Max(0.4f, targetHoverHeight - heightOffset);

            float heightError = effectiveHeight - hit.distance;
            float upwardVelocity = rb.linearVelocity.y;
            float liftForce = (heightError * stats.hoverStability) - (upwardVelocity * stats.hoverDamping);

            rb.AddForce(Vector3.up * (liftForce - Physics.gravity.y), ForceMode.Acceleration);
        }
        else
        {
            isGrounded = false;

            // Optional extra downward pull when falling with heavy cargo
            if (cargoStats != null && cargoStats.fallGravityMultiplier > 1f)
            {
                float extraGravity = Physics.gravity.y * (cargoStats.fallGravityMultiplier - 1f);
                rb.AddForce(Vector3.up * extraGravity, ForceMode.Acceleration);
            }
        }
    }

    private void ApplyMovement()
    {
        CargoStats cargoStats = GetActiveCargoStats();
        float speedMult = cargoStats != null ? cargoStats.speedMultiplier : 1f;
        float accelMult = cargoStats != null ? cargoStats.accelerationMultiplier : 1f;

        float activeMaxSpeed = stats.maxSpeed * speedMult * (isBoosting ? stats.boostSpeedMultiplier : 1f);
        float controlFactor = isGrounded ? 1f : stats.airControl;

        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 desiredVel = transform.forward * (moveInput.y * activeMaxSpeed);

        float rate = Mathf.Abs(moveInput.y) > 0.01f ? (stats.acceleration * accelMult) : stats.braking;
        Vector3 newHorizontalVel = Vector3.MoveTowards(horizontalVel, desiredVel, rate * controlFactor * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(newHorizontalVel.x, rb.linearVelocity.y, newHorizontalVel.z);
    }

    private void ApplyTurning()
    {
        CargoStats cargoStats = GetActiveCargoStats();
        float turnMult = cargoStats != null ? cargoStats.turnMultiplier : 1f;

        float controlFactor = isGrounded ? 1f : stats.airControl;
        float turnAmount = moveInput.x * (stats.turnRate * turnMult) * controlFactor * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }

    private void UpdateVisualTilt()
    {
        if (visuals == null) return;

        float targetRoll = -moveInput.x * stats.tiltAngle;
        float targetPitch = moveInput.y * (stats.tiltAngle * 0.6f);
        Quaternion targetRot = Quaternion.Euler(targetPitch, 0f, targetRoll);

        visuals.localRotation = Quaternion.Slerp(visuals.localRotation, targetRot, 10f * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (cargoLink == null || !cargoLink.HasCargo) return;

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

        cargoLink.CurrentCargo.ApplyDroneImpact(maxNormalSpeed);
    }

    private CargoStats GetActiveCargoStats()
    {
        if (cargoLink != null && cargoLink.HasCargo)
        {
            return cargoLink.CurrentCargo.Stats;
        }
        return null;
    }
}