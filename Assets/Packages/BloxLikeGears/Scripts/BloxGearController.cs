using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
public class BloxGearController : MonoBehaviour
{
    public Dictionary<BloxSlotType, BloxBaseSlot> m_bloxSlotDict = new Dictionary<BloxSlotType, BloxBaseSlot>();

    public EquipGraphics EquipGraphics;
    private List<BloxBaseSlot> m_activeSlots = new List<BloxBaseSlot>();

    BloxBaseSlot[] m_slots;
    private BloxGear m_currentGear;
    private bool m_hasGear;
    private void Awake()
    {
        m_slots = GetComponents<BloxBaseSlot>();
        foreach (BloxBaseSlot slot in m_slots) m_bloxSlotDict.Add(slot.SlotType, slot);
        EquipGraphics.Init();
    }
    public void UnequipAllGears()
    {
        foreach (BloxBaseSlot slot in m_slots) UnequipGear(slot.SlotType);
    }
    public void InitGearGraphics(BloxGear gear)
    {
        gear.InitEquipGraphics(EquipGraphics);
    }
    public void EquipGear(BloxGear gear)
    {
        if (!m_bloxSlotDict.ContainsKey(gear.EquipSlot))
        {
#if UNITY_EDITOR
            Debug.LogError("no slot found for this gear ", gear);
#endif
            return;
        }

        BloxBaseSlot slot = m_bloxSlotDict[gear.EquipSlot];
        if (slot.IsFilled) return;
        if (m_activeSlots.Contains(slot)) {
#if UNITY_EDITOR
            Debug.LogError("active slots already contains this slot ", gear);
#endif
            return;
        }

        slot.IsFilled = true;
        slot.CurrentGear = gear;
    
        
        gear.OnEquip();
        gear.SetEquipGraphic(EquipGraphics);
        if (slot.CanUpdate) m_activeSlots.Add(slot);
        if (slot.CanUse)
        {
            m_currentGear = gear;
            m_hasGear = true;
        }
    }
    public void UnequipGear(BloxSlotType bloxSlotType)
    {
        Debug.Log("Unequipping");
        if (!m_bloxSlotDict.ContainsKey(bloxSlotType))
        {
#if UNITY_EDITOR
            Debug.LogError("no slot found for this slot type of " + bloxSlotType);
#endif
            return;
        }

        BloxBaseSlot slot = m_bloxSlotDict[bloxSlotType];
        if (!slot.IsFilled) return;
        if (slot.CanUpdate)
        {
            if (!m_activeSlots.Contains(slot))
            {
#if UNITY_EDITOR
                Debug.LogError("active slots already doesn't contain this slot " + bloxSlotType);
#endif
            }
            else m_activeSlots.Remove(slot);

        }

        slot.IsFilled = false;
        slot.CurrentGear.ResetEquipGraphic(EquipGraphics);
        slot.CurrentGear.OnUnequip();
       
        m_hasGear = false;
        m_currentGear = null;
    }

    public void GearAction()
    {
        if (!m_hasGear) return;
        m_currentGear.OnGearAction();
    }
    public void AllActiveGearAction()
    {
        for (int i = 0; i < m_activeSlots.Count; i++) m_activeSlots[i].CurrentGear.OnGearAction();
    }
    private void Update()
    {
        float dt = Time.deltaTime;
        for (int i = 0; i < m_activeSlots.Count; i++) m_activeSlots[i].CurrentGear.OnUpdate(dt);
    }
 

}
