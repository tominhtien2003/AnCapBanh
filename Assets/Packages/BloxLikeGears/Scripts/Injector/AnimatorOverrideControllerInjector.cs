using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorOverrideControllerInjector : MonoBehaviour
{
    public BloxGearController m_gearController;
    public BaseMovementBloxState m_state;
    private void Awake()
    {
        AnimatorOverrideController overrider = new AnimatorOverrideController(m_state.m_stateAnimationController);
        m_state.m_stateAnimationController = overrider;
        m_gearController.EquipGraphics.SetOverrideController(overrider);

    }
}
