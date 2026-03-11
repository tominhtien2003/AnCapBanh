using BloxLikeBasic;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityCoil_Equipment : BloxGear
{
    private NormalMovement m_normalMovement;
    private Vector3 m_ogGravity;
    public float m_gravityMultiplier = .4f;
    public AudioClip m_boing;
    bool m_isPlayer;
    public override void OnInitiated()
    {
        base.OnInitiated();
        m_normalMovement = transform.parent.parent.GetComponentInChildren<NormalMovement>();
        if (m_normalMovement == null) Debug.LogError("GravityCoil_Equipment: NormalMovement component not found in parent hierarchy.");
        m_isPlayer = transform.parent.parent.CompareTag("Player");
        m_ogGravity = m_normalMovement.Gravity;

    }
    public override void OnEquip()
    {
        base.OnEquip();
        m_normalMovement.Gravity = m_ogGravity * m_gravityMultiplier;
        if (m_isPlayer) m_normalMovement.OnJumpPerformed += PlaySound;
    }

    public override void OnUnequip()
    {
        base.OnUnequip();
        m_normalMovement.Gravity = m_ogGravity;
        if (m_isPlayer) m_normalMovement.OnJumpPerformed -= PlaySound;
    }

    void PlaySound()
    {
        AudioManager.Instance?.PlayShot(m_boing);
    }
}
