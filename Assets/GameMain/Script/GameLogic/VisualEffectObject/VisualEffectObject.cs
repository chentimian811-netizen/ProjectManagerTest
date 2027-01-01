using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

//视觉效果的抽象基类
public abstract class VisualEffectObject : MonoBehaviour
{   
    //视觉效果颜色配置类
    public class VisualEffectColor
    {
        //非常拥挤下红色
        [ColorUsage(true,true)]
        public Color red = Color.red;
        //拥挤下黄色
        [ColorUsage(true,true)]
        public Color yellow = Color.yellow;
        //正常状态下绿色
        [ColorUsage(true,true)]
        public Color green = Color.green;

        //根据人流状态返回对应的视觉颜色
        public Color GetColor(EVisualEffectFootTrafficState visualEffectFootTrafficState)
        {
            return visualEffectFootTrafficState == EVisualEffectFootTrafficState.normal ? green : 
            visualEffectFootTrafficState == EVisualEffectFootTrafficState.crowded ? yellow : 
            visualEffectFootTrafficState == EVisualEffectFootTrafficState.VeryCrowded ? red:Color.magenta;
        }

    }
    //视觉效果类型枚举
    public enum EvisualEffectFlag
    {
        //选中视觉效果
        SelectBox,
        //道路视觉效果
        Road,
        //地图关键点效果
        MapKey,
    }

    //当前视觉效果对象的类型
    public EvisualEffectFlag VisualEffectType;

    //当前视觉效果的人流状态
    [FormerlySerializedAs("visualEffectColorState")]
    [SerializeField]
    protected EVisualEffectFootTrafficState visualEffectFootTrafficState;

    //视觉颜色的效果配置
    [SerializeField]
    protected VisualEffectColor visualEffectColor;

    //当对象进入选中状态时调用
    public virtual void OnSelectEnter(EVisualEffectFootTrafficState footTrafficState)
    {
        this.SetColor(footTrafficState);
    }

    //当对象退出选中状态时调用
    public virtual void OnSelectExit(){ }

    protected virtual void SetColor(EVisualEffectFootTrafficState footTrafficState) {}

}
