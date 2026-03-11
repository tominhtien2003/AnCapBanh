using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Carpet_Equipment : BloxGear
{
    public CarpetMovement m_movement;
    public override void OnInitiated()
    {
        base.OnInitiated();
        m_movement = transform.parent.parent.GetComponentInChildren<CarpetMovement>();
    }

    public override void OnEquip()
    {
        base.OnEquip();
        m_movement.CanEnterCarpet = true;
    }

    public override void OnUnequip()
    {
        base.OnUnequip();
        m_movement.CanEnterCarpet = false;
    }
}
