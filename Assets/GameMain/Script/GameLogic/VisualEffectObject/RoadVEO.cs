using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//道路视觉效果类
public class RoadVEO : VisualEffectObject
{   
    [SerializeField]
    private MeshRenderer meshRenderer;

    private Material meshRendererMat;

    protected void Reset()
    {
        this.VisualEffectType = EvisualEffectFlag.Road;

        this.meshRenderer = this.GetComponent<MeshRenderer>();
    }

    protected void Awake()
    {
        meshRendererMat = meshRenderer.material;
    }

    //当对象进入选中状态时调用
    public override void OnSelectEnter(EVisualEffectFootTrafficState footTrafficState)
    {
        base.OnSelectEnter(footTrafficState);

        //启动MeshRenderer
        this.meshRenderer.enabled = true;
    }

    //当对象退出状态时调用
    public override void OnSelectExit()
    {
        base.OnSelectExit();

        //启动MeshRenderer
        this.meshRenderer.enabled = false;
    }

    //根据人流设置选中框颜色
    protected override void SetColor(EVisualEffectFootTrafficState footTrafficState)
    {
        base.OnSelectEnter(footTrafficState);

        meshRendererMat.SetColor("_HDRColor",visualEffectColor.GetColor(this.visualEffectFootTrafficState));
    }
}
