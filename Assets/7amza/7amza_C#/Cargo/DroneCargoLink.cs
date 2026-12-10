using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DroneCargoLink : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DroneStats stats;
    [SerializeField] private Transform tetherOrigin;
    [SerializeField] private LayerMask cargoLayer;

    [Header("Rope Visual")]
    [SerializeField] private bool drawRope = true;
    [SerializeField] private float ropeWidth = 0.05f;

    private Rigidbody rb;
    private CargoBase currentCargo;
    private ConfigurableJoint activeJoint;
    private LineRenderer lineRenderer;

    public event Action<CargoBase> OnCargoPickedUp;
    public event Action OnCargoReleased;

    public CargoBase CurrentCargo => currentCargo;
    public bool HasCargo => currentCargo != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (drawRope)
        {
            SetupLineRenderer();
        }
    }

    private void FixedUpdate()
    {
        if (currentCargo == null)
        {
            ScanForCargo();
        }
    }

    private void LateUpdate()
    {
        UpdateRopeVisual();
    }

    private void ScanForCargo()
    {
        if (stats == null) return;

        Collider[] hits = Physics.OverlapSphere(GetOriginWorldPos(), stats.pickupRadius, cargoLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            CargoBase candidate = hits[i].GetComponentInParent<CargoBase>();
            if (candidate != null && !candidate.IsAttached && !candidate.IsDestroyed && !candidate.IsDelivered)
            {
                AttachCargo(candidate);
                break;
            }
        }
    }

    public void AttachCargo(CargoBase cargo)
    {
        if (cargo == null || currentCargo != null) return;

        currentCargo = cargo;
        currentCargo.SetAttachedState(true);
        currentCargo.OnCargoDestroyed += HandleCargoDestroyed;

        // Build configurable joint on the cargo to suspend it beneath the drone
        activeJoint = cargo.gameObject.AddComponent<ConfigurableJoint>();
        activeJoint.connectedBody = rb;
        activeJoint.autoConfigureConnectedAnchor = false;

        activeJoint.anchor = cargo.transform.InverseTransformPoint(cargo.AttachPoint.position);
        activeJoint.connectedAnchor = transform.InverseTransformPoint(GetOriginWorldPos());

        activeJoint.xMotion = ConfigurableJointMotion.Limited;
        activeJoint.yMotion = ConfigurableJointMotion.Limited;
        activeJoint.zMotion = ConfigurableJointMotion.Limited;

        SoftJointLimit limit = new SoftJointLimit { limit = stats.ropeLength };
        activeJoint.linearLimit = limit;

        SoftJointLimitSpring spring = new SoftJointLimitSpring
        {
            spring = 220f,
            damper = stats.swingDamping
        };
        activeJoint.linearLimitSpring = spring;

        activeJoint.angularXMotion = ConfigurableJointMotion.Free;
        activeJoint.angularYMotion = ConfigurableJointMotion.Free;
        activeJoint.angularZMotion = ConfigurableJointMotion.Free;

        // Gently stabilize cargo orientation so bumps don't cause endless spinning
        activeJoint.rotationDriveMode = RotationDriveMode.Slerp;
        JointDrive angularDrive = new JointDrive
        {
            positionSpring = 12f,
            positionDamper = stats.swingDamping,
            maximumForce = Mathf.Infinity
        };
        activeJoint.slerpDrive = angularDrive;
        activeJoint.enableCollision = false;

        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
        }

        OnCargoPickedUp?.Invoke(currentCargo);
    }

    public void ReleaseCargo()
    {
        if (activeJoint != null)
        {
            Destroy(activeJoint);
            activeJoint = null;
        }

        if (currentCargo != null)
        {
            currentCargo.OnCargoDestroyed -= HandleCargoDestroyed;
            currentCargo.SetAttachedState(false);
            currentCargo = null;
        }

        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }

        OnCargoReleased?.Invoke();
    }

    private void HandleCargoDestroyed(string reason)
    {
        ReleaseCargo();
    }

    private Vector3 GetOriginWorldPos()
    {
        if (tetherOrigin != null) return tetherOrigin.position;
        return transform.position + (Vector3.down * 0.25f);
    }

    private void SetupLineRenderer()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = ropeWidth;
        lineRenderer.endWidth = ropeWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.yellow;
        lineRenderer.endColor = Color.yellow;
        lineRenderer.enabled = false;
    }

    private void UpdateRopeVisual()
    {
        if (lineRenderer == null || !lineRenderer.enabled || currentCargo == null) return;

        lineRenderer.SetPosition(0, GetOriginWorldPos());
        lineRenderer.SetPosition(1, currentCargo.AttachPoint.position);
    }

    private void OnDrawGizmosSelected()
    {
        if (stats == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(GetOriginWorldPos(), stats.pickupRadius);
    }
}