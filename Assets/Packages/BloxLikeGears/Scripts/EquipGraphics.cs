using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EquipGraphics
{
    [System.Serializable]
    public struct EquipNameTransformPair
    {
        public string m_name;
        public Transform m_bodypart;
    }

    public List<EquipNameTransformPair> m_initTransformPairs;
    public Dictionary<string,  Transform> BodyParts;

    public Animator m_animator;
    private AnimatorOverrideController m_overrideController;
    public string EquipAnimStateName = "Equip";
    public void SetOverrideController (AnimatorOverrideController controller)
    {
        m_overrideController = controller;
    }
    public void Init()
    {
        BodyParts = new Dictionary<string, Transform>();
        for (int i = 0; i < m_initTransformPairs.Count; i++)
        {
            BodyParts.Add(m_initTransformPairs[i].m_name, m_initTransformPairs[i].m_bodypart);
        }
    }

    public void SetEquipAnim(List<OverrideAnimInfo> overrideAnims, int layer = 1)
    {
        m_animator.SetLayerWeight(layer, 1);
        for (int i = 0; i < overrideAnims.Count; i++)
        {
            m_overrideController[overrideAnims[i].ClipName] = overrideAnims[i].OverrideClip;
        }
    }

    public void ResetAnim(int layer = 1) {
        m_animator.SetLayerWeight(layer, 0);
    }
}
