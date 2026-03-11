using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BloxGearInventory : MonoBehaviour
{
    public List<BloxGear> m_gearPrefabs;
    public Dictionary<int, BloxGear> m_gearDictionary = new Dictionary<int, BloxGear>();
    private List<BloxGear> m_gears = new List<BloxGear>();

    private BloxGearController m_gearController;
    private int m_currentGearIndex = 0;
   
    private void Awake()
    {
        m_gearController = GetComponent<BloxGearController>();
        for (int i = 0; i < m_gearPrefabs.Count; i++) AddGear(m_gearPrefabs[i]);
    }
    private void Start()
    {
        foreach (BloxGear gear in m_gears) SwapGear(gear);
        //f (m_gears.Count > 0) m_gearController.EquipGear(m_gears[0]);
    }
    private void AddGear(BloxGear gearPrefab)
    {
        int id = gearPrefab.GetHashCode();
        if (m_gearDictionary.ContainsKey(id))
        {
#if UNITY_EDITOR
            Debug.LogError("already containing gear in inventory");
#endif
            return;
        }
        BloxGear gear = Instantiate(gearPrefab, transform);
        m_gearDictionary.Add(id, gear);
        m_gears.Add(gear);
    }

    public void SwapGear(BloxGear gear)
    {
        if (!m_gears.Contains(gear)) return;
        m_currentGearIndex = m_gears.IndexOf(gear);
        Debug.Log("Unequipping inventory", gear);
        m_gearController.UnequipGear(gear.EquipSlot);
        m_gearController.EquipGear(gear);

    }
    
    public void CycleGear()
    {
        m_currentGearIndex = (m_currentGearIndex + 1) % m_gears.Count;
        BloxGear gear = m_gears[m_currentGearIndex];
        m_gearController.UnequipGear(gear.EquipSlot);
        m_gearController.EquipGear(gear);
    }
}
