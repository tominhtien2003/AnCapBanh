using BloxLikeBasic;
using Cinemachine.Utility;
using KinematicCharacterController.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CarpetMovement : BaseMovementBloxState
{
    [SerializeField]
    protected float TargetSpeed = 30f;
    public float RotationSharpness = 5f;

    public bool CanEnterCarpet = false;
    public Transform m_graphicComponent;

    public override void AfterCharacterUpdate(float deltaTime)
    {
        
    }

    public override void BeforeCharacterUpdate(float deltaTime)
    {
        
    }

    public override void OnStateExit()
    {
        Motor.SetGroundSolvingActivation(true);
        m_graphicComponent.localRotation = Quaternion.identity;
    }
    public override void OnStateEnter()
    {
        base.OnStateEnter();
        Motor.ForceUnground();
        Motor.SetGroundSolvingActivation(false);
    }
    public override void OnStateUpdate(float dt)
    {
        UpdateInput();
    }
    private Vector3 _lookInputVector;
    void UpdateInput()
    {
        Quaternion cameraPlanarRotation = Quaternion.LookRotation(InputHolder.ExternalForwardDirection, InputHolder.ExternalUpDirection);
        Vector3 m = InputHolder.moveInputVector;
        _lookInputVector = cameraPlanarRotation * m;
    }


    public override void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
    {
        Vector3 forward = m_blackboard.InputHolder.ExternalForwardDirection;
        Vector3 up = m_blackboard.InputHolder.ExternalUpDirection;//.ProjectOntoPlane(Vector3.Cross(Motor.CharacterForward, Vector3.up));
        currentRotation = Quaternion.Lerp(currentRotation, Quaternion.LookRotation(forward.ProjectOntoPlane(Vector3.up), Vector3.up), RotationSharpness * deltaTime);
        m_graphicComponent.rotation = Quaternion.Lerp(m_graphicComponent.rotation, Quaternion.LookRotation(forward, up), RotationSharpness * deltaTime);
       
    }

    public override void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
    {
        currentVelocity = TargetSpeed * _lookInputVector;
        //if (Motor.Velocity.sqrMagnitude >= .02f) currentVelocity += TargetVerticalSpeed * m_blackboard.InputHolder.ExternalForwardDirection.y * Vector3.up;
        


    }
}

