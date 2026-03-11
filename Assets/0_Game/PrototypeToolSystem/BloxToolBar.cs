using System;
using System.Collections.Generic;
#if DOTWEEN
using DG.Tweening;
#elif PRIMETWEEN
#endif
using UnityEngine;
using UnityEngine.UI;

public class BloxToolBar: MonoBehaviour 
{
    [SerializeField] private Blox_UIToolItem GearUIButton;
    [SerializeField] private Transform GearUIButtonContainer;
    [SerializeField] private ScrollRect scrollTool;
    public List<GearToolData> m_gearPrefabs;
    public Dictionary<int, BloxGear> m_gearDictionary = new Dictionary<int, BloxGear>();
    private List<BloxGear> m_gears = new List<BloxGear>();

    public BloxGearController m_gearController;
    public PurchasableItemDataHolder m_dataHolder;

    public bool CanSelect = true;
    private void Awake()
    {
        m_dataHolder = new PurchasableItemDataHolder();
        m_dataHolder.OnAmountFullAction += (id =>
        {
            AddGear(m_gearPrefabs[id]);
            m_gearPrefabs[id].Unlocked = true;
        });
        for (int i = 0; i < m_gearPrefabs.Count; i++)
        {
            m_dataHolder.AddInit(new SkinItemAdStats(0, m_gearPrefabs[i].m_adAmount));
            //AddGear(m_gearPrefabs[i]);
        }

    }
    private void Start()
    {
    }
    public void SelectTool(Blox_UIToolItem item, bool isSelected)
    {
        if (!CanSelect) return;
        if (!m_gears.Contains(item.m_gear) || item.IsSelected == isSelected) return;
        var gear = item.m_gear;
        m_gearController.UnequipGear(gear.EquipSlot);
        if (isSelected)
        {
          
            m_gearController.EquipGear(gear);
        }
      
        
    }
    private void AddGear(GearToolData tooldata)
    {
        int id = tooldata.m_gearPrefab.GetHashCode();
        if (m_gearDictionary.ContainsKey(id))
        {
#if UNITY_EDITOR
            Debug.LogError("already containing gear in inventory");
#endif
            return;
        }
        BloxGear gear = Instantiate(tooldata.m_gearPrefab, m_gearController.transform);
        m_gearController.InitGearGraphics(gear);
        m_gearDictionary.Add(id, gear);
        m_gears.Add(gear);
        gear.gameObject.SetActive(false);

        var uiTool = Instantiate(GearUIButton, GearUIButtonContainer);
        uiTool.m_toolbar = this;
        uiTool.Initialise(tooldata,gear, 1);

        
        gear.OnInitiated();
        SelectTool(uiTool, false);

    }
}
