using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum BloxSlotType
{
    HAND_RIGHT,
    HEAD,
    BODY,
    HAND_LEFT
};
public class BloxBaseSlot : MonoBehaviour
{
    public BloxSlotType SlotType;

    public bool IsFilled;
    public BloxGear CurrentGear;

    public bool CanUpdate;
    public bool CanUse;
    
}
