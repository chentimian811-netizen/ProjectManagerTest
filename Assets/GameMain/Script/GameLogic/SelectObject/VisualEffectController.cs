using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 可视化特效控制
/// </summary>
public class VisualEffectController : MonoBehaviour
{
    [SerializeField] private ECanSelectObjectFlag m_CanSelectObjectFlag;

    // [SerializeField] private List<VisualEffectObject> m_SelectShowVisualEffectObject;

    public ECanSelectObjectFlag CanSelectObjectFlag => m_CanSelectObjectFlag;
}
