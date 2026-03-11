using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GearPurchasableZone : BaseAdZone
{
    public int m_id;
    public override int ItemId { get => m_id; set => m_id = value; }

    public BloxToolBar m_toolBar;
    public MeshFilter m_mesh;
    public MeshRenderer m_renderer;
    protected void Start()
    {
        if (m_toolBar.m_gearPrefabs[m_id].Unlocked) gameObject.SetActive(false);
        else
        {
            var v = m_toolBar.m_gearPrefabs[m_id].m_gearPrefab.m_equipGraphic;
            m_mesh.sharedMesh = v.GetComponent<MeshFilter>().sharedMesh;
            m_renderer.sharedMaterials = v.GetComponent<MeshRenderer>().sharedMaterials;
            gameObject.SetActive(true);
            m_toolBar.m_dataHolder.AddItem(this);
        }
    }
    protected override void TryUnlock()
    {
        var v = UIController.GetUI<UnlockGearPopup>();
        v.SetGearData(this, m_toolBar.m_gearPrefabs[m_id]);
        v.Show();
    }
}
