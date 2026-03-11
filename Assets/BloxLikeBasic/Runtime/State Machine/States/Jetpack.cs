using UnityEngine;
using UnityEngine.Events;

public class Jetpack : BaseMovementBloxState
{
    [Header("Jetpack Settings")]
    public float maxVerticalSpeed = 10f;       
    public float verticalAcceleration = 20f;   
    public float planarSpeed = 20f;             
    public float descendSpeed = 8f;            
    public float smoothing = 0.1f;             
    public float maxFlyHeight = 8f;
    public float currentFlyHeight;
    [Header("Jetpack Events")]
    public UnityEvent onJetpackStarted;
    public UnityEvent onJetpackUpdate;
    public UnityEvent onJetpackEnded;

    [Header("Fuel")]
    public JetpackFuel fuel; 

    public bool canJetpack = false;

    private bool isFlying = false;
    private float currentVerticalSpeed = 0f;

    protected Vector3 _moveInputVector;
    protected Vector3 _lookInputVector;
    public float BrakingSharpness = 25f;
    public float StableMovementSharpness = 15f;
    public float LowSpeedAccelerationSharpness = 0.5f;
    public float LowSpeedThreshold = 1.0f;

    public float MaxLeanAngle = 30f;
    public float LeanSharpness = 8f;
    public float OrientationSharpness = 10f;

    float m_z = 0;
    public override void OnStateEnter()
    {
        base.OnStateEnter();
        _lookInputVector = Vector3.zero;
        m_z = 0;
        isFlying = false;
        currentVerticalSpeed = 0f;
    }

    public override void OnStateExit()
    {
        isFlying = false;
        currentVerticalSpeed = 0f;
        currentFlyHeight = 0f;
        InputHolder.Jetpack = false;
        onJetpackEnded?.Invoke();
    }

    public bool CanEnterJetpack()
    {
        return canJetpack && InputHolder.Jetpack && fuel != null && fuel.currentFuel > 0f;
    }

    public bool CheckExitJetpack()
    {
        return !InputHolder.Jetpack || !canJetpack || (fuel != null && fuel.currentFuel <= 0f);
    }
    public void OnStateFixUpdate(float dt)
    {
        if (InputHolder.Jetpack && canJetpack && fuel != null && fuel.currentFuel > 0f)
        {
            if (!isFlying)
            {
                isFlying = true;
                currentVerticalSpeed = 0f;
                Motor.ForceUnground();
                onJetpackStarted?.Invoke();
            }

            currentVerticalSpeed = Mathf.MoveTowards(currentVerticalSpeed, maxVerticalSpeed, verticalAcceleration * dt);

            if (currentFlyHeight + currentVerticalSpeed * dt > maxFlyHeight)
            {
                currentVerticalSpeed = (maxFlyHeight - currentFlyHeight) / dt;
            }

            currentFlyHeight += currentVerticalSpeed * dt;
        }
        else if (isFlying)
        {
            currentVerticalSpeed = Mathf.MoveTowards(currentVerticalSpeed, -descendSpeed, verticalAcceleration * dt);

            if (Motor.GroundingStatus.IsStableOnGround)
            {
                currentFlyHeight = 0f;
                currentVerticalSpeed = 0f;
                isFlying = false;
            }
        }
        else
        {
            currentVerticalSpeed = 0f;
        }
    }
    public void FixedUpdate()
    {
        OnStateFixUpdate(Time.deltaTime);
    }
    public override void OnStateUpdate(float dt)
    {
        onJetpackUpdate?.Invoke();

        Quaternion cameraPlanarRotation = Quaternion.LookRotation(InputHolder.ExternalPlanarDirection, Motor.CharacterUp);
        _moveInputVector = cameraPlanarRotation * InputHolder.moveInputVector;
        _lookInputVector = _moveInputVector.normalized;
        
    }
    public override void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
    {
        float currentVelocityMagnitude = currentVelocity.magnitude;

        Vector3 effectiveGroundNormal = Vector3.up;

        currentVelocity = Motor.GetDirectionTangentToSurface(currentVelocity, effectiveGroundNormal) * currentVelocityMagnitude;

        Vector3 inputRight = Vector3.Cross(_moveInputVector, Motor.CharacterUp);
        Vector3 inp = Vector3.Cross(effectiveGroundNormal, inputRight);
        Vector3 reorientedInput = inp.normalized * _moveInputVector.magnitude;
        //if (Vector3.Angle(Motor.GroundingStatus.GroundNormal, Vector3.up) >= 2f)
        //{
        //    Vector3 down = Vector3.ProjectOnPlane(Vector3.down, effectiveGroundNormal);
        //    if (down.y > 0) down = -down;
        //    reorientedInput += down.normalized * .1f;
        //}
        Vector3 targetMovementVelocity = reorientedInput * planarSpeed;


        float finalSharpness = StableMovementSharpness;

        if (targetMovementVelocity.sqrMagnitude < 0.01f)
        {
            finalSharpness = BrakingSharpness;
        }
        currentVelocity = Vector3.Lerp(
            currentVelocity,
            targetMovementVelocity,
            1f - Mathf.Exp(-finalSharpness * deltaTime)
        );

        Vector3 verticalVelocity = Vector3.zero;
        if (isFlying)
        {
            verticalVelocity = currentVerticalSpeed * Motor.CharacterUp;
        }
        currentVelocity = currentVelocity + verticalVelocity;

    }
    public Transform m_skinComponents;
    public Transform m_graphicsComponent;
    public override void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
    {
        Vector3 lookDirection = Vector3.ProjectOnPlane(_lookInputVector, Vector3.up).normalized;
        Vector3 moveDirection = Vector3.ProjectOnPlane(_moveInputVector, Vector3.up).normalized;
        Vector3 rotationDirection;

        if (isFlying && moveDirection.sqrMagnitude > 0.01f)
        {
            rotationDirection = moveDirection;
        }
        else
        {
            rotationDirection = lookDirection;

            if (rotationDirection.sqrMagnitude < 0.01f)
            {
                rotationDirection = currentRotation * Vector3.forward;
            }
        }

        Quaternion desiredRotation = Quaternion.LookRotation(rotationDirection, Vector3.up);

        currentRotation = Quaternion.Slerp(
            currentRotation,
            desiredRotation,
            1f - Mathf.Exp(-OrientationSharpness * deltaTime)
        );
        float inputHorizontal = _moveInputVector.x;

        float targetRoll = -Mathf.Clamp(inputHorizontal, -1f, 1f) * MaxLeanAngle;

        m_z = Mathf.Lerp(m_z, targetRoll, 1f - Mathf.Exp(-LeanSharpness * deltaTime));

        m_skinComponents.localEulerAngles = new Vector3(0, 0, m_z);
    }
    public override void BeforeCharacterUpdate(float deltaTime) { }
    public override void AfterCharacterUpdate(float deltaTime)
    {
        Vector3 planarVel = Vector3.ProjectOnPlane(Motor.BaseVelocity, Motor.CharacterUp);
        float speed = planarVel.magnitude;

        m_blackboard.Animator.SetFloat("MoveSpeed", speed);
    }
}
