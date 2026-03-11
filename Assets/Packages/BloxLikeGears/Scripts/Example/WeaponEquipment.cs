using UnityEngine;

public class WeaponEquipment : BloxGear
{
    private bool m_isOnCooldown;
    public float m_cooldown;
    private float m_currentCooldown;

    public string ActionName = "Action";
    public override void OnUpdate(float dt)
    {
        if (!m_isOnCooldown) return;
        m_currentCooldown -= dt;
        if (m_currentCooldown <= 0) m_isOnCooldown = false;
    }

    public override void OnGearAction()
    {
        if (m_isOnCooldown) return;
        m_animator.CrossFadeInFixedTime(ActionName, .1f);
        m_isOnCooldown = true;
        m_currentCooldown = m_cooldown;
    }
}
