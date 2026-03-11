using BloxLikeBasic;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedCoil_Equipment : BloxGear
{
    public float m_speedDelta = 5;
    public float m_accelerationDelta = 5;
    private NormalMovement m_normalMovement;
    public AudioClip m_equipSound;
    bool m_isPlayer;
    public override void OnInitiated()
    {
        base.OnInitiated();
        m_normalMovement = transform.parent.parent.GetComponentInChildren<NormalMovement>();
        if (m_normalMovement == null) Debug.LogError("SpeedCoil_Equipment: NormalMovement component not found in parent hierarchy.");
        m_isPlayer = transform.parent.parent.CompareTag("Player");
       

    }
    public override void OnEquip()
    {
        base.OnEquip();
        m_normalMovement.MaxStableMoveSpeed += m_speedDelta;
        m_normalMovement.MaxAirMoveSpeed += m_speedDelta;

        m_normalMovement.StableMovementSharpness += m_accelerationDelta;
        m_normalMovement.AirAccelerationSpeed += m_accelerationDelta;
        if (m_isPlayer) AudioManager.Instance?.PlayShot(m_equipSound);
    }

    public override void OnUnequip()
    {
        base.OnUnequip();
        m_normalMovement.MaxStableMoveSpeed -= m_speedDelta;
        m_normalMovement.MaxAirMoveSpeed -= m_speedDelta;

        m_normalMovement.StableMovementSharpness -= m_accelerationDelta;
        m_normalMovement.AirAccelerationSpeed -= m_accelerationDelta;
    }

}
