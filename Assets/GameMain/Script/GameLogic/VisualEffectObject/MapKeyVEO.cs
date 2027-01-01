using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//地图关键视觉效果类
public class MapKeyVEO : VisualEffectObject
{
    [SerializeField]
    private MeshRenderer meshRenderder;

    //关键点对应的粒子系统
    [SerializeField]
    private ParticleSystem particleSys;


    [SerializeField]
    private Image rootImage;

    [SerializeField]
    private Image panelBackgroundImage;

    private Material meshRanderderMat;

    //粒子系统使用的材质实例
    private Material particleSystemMat;

    protected void Reset()
    {
        this.VisualEffectType = EvisualEffectFlag.MapKey;

        this.meshRenderder = this.GetComponent<MeshRenderer>();

        this.particleSys = this.transform.Find("Particle System/MapKeyWaveKey").GetComponentInChildren<ParticleSystem>();
        
        this.rootImage = this.transform.Find("Canvas/Root").GetComponent<Image>();

        this.panelBackgroundImage = this.transform.Find("Canvas/Root/PanelBaclGround").GetComponent<Image>();
    }

    private void Awake()
    {
        meshRanderderMat = this.meshRenderder.material;

        particleSystemMat = particleSys.GetComponent<ParticleSystemRenderer>().material;
    }

    //根据人流状态设置地图关键点的颜色
    protected override void SetColor(EVisualEffectFootTrafficState footTarfficState)
    {
        base.SetColor(footTarfficState);

        meshRanderderMat.SetColor("_EmissionColor",visualEffectColor.GetColor(this.visualEffectFootTrafficState));

        particleSystemMat.SetColor("_EmissionColor", visualEffectColor.GetColor(this.visualEffectFootTrafficState));

        //修改根节点Image颜色
        rootImage.color = visualEffectColor.GetColor(this.visualEffectFootTrafficState);

        //背景面板
        panelBackgroundImage.color = visualEffectColor.GetColor(this.visualEffectFootTrafficState);


    }
}
