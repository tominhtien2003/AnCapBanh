using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class OverrideAnimInfo
{
    public string ClipName;
    public AnimationClip OverrideClip;
}
public abstract class BloxGear : MonoBehaviour
{
    public BloxSlotType EquipSlot;

    public string m_equipBodypart;
    public Transform m_equipGraphic;

    public bool HasOverrideAnim;
    public int m_overrideMaskIndex = 1;
    public List<OverrideAnimInfo> m_overrideAnims;
    protected Animator m_animator;
    public Action<bool> OnEquipState;
    public virtual void OnInitiated()
    {

    }
    public void InitEquipGraphics(EquipGraphics equipGraphics)
    {
        m_equipGraphic.transform.parent = equipGraphics.BodyParts[m_equipBodypart];
        m_equipGraphic.gameObject.SetActive(false);
    }
    public virtual void SetEquipGraphic(EquipGraphics equipGraphics)
    {
        if (!m_equipGraphic.gameObject.activeSelf) m_equipGraphic.gameObject.SetActive(true);
        //m_equipGraphic.transform.parent = equipGraphics.BodyParts[m_equipBodypart];

        if (!HasOverrideAnim) return;
        equipGraphics.SetEquipAnim(m_overrideAnims, m_overrideMaskIndex);
        m_animator = equipGraphics.m_animator;

    }

    public virtual void ResetEquipGraphic(EquipGraphics equipGraphics)
    {
        if (!HasOverrideAnim) return;
        equipGraphics.ResetAnim(m_overrideMaskIndex);
    }
    public virtual void OnEquip()
    {
        OnEquipState?.Invoke(true);
    }

    public virtual void OnUnequip()
    {
        OnEquipState?.Invoke(false);
        m_equipGraphic.gameObject.SetActive(false);
    }

    public virtual void OnUpdate(float dt)
    {

    }

    public virtual void OnGearAction()
    {

    }
}
