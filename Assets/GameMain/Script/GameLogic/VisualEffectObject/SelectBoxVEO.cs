using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//选中框视觉效果类
public class SelectBoxVEO :VisualEffectObject
{
    //选中对象上的MeshRenderer组件
    [SerializeField] private MeshRenderer meshRenderer;

    //选中框材质
    private Material meshRendererMat;

    //自动设置当前视觉效果类型为SelectBox 自动获取当前对象上的MeshRenderer组件
    private void Reset()
    {
        this.VisualEffectType = EvisualEffectFlag.SelectBox;

        this.meshRenderer = this.GetComponent<MeshRenderer>();
    }

    //获取并缓存meshRenderer材质实例 方便后续修改选中框颜色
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
