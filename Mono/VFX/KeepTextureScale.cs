using System.Collections.Generic;
using UnityEngine;

namespace CraterGeneratorsMod.Mono.VFX;

public class KeepTextureScale : MonoBehaviour
{
    private static readonly int[] TargetTextureProps =
    {
        Shader.PropertyToID("_MainTex"),
        Shader.PropertyToID("_BumpMap"),
        Shader.PropertyToID("_NormalMap"),
        Shader.PropertyToID("_ParallaxMap"),
        Shader.PropertyToID("_DetailNormalMap")
    };

    private struct ScaledSlot
    {
        public Material Mat;
        public int PropId;
        public Vector2 BaseScale;
    }

    private readonly List<ScaledSlot> _slots = new();
    private Vector3 _lastScale;

    private void Awake()
    {
        _lastScale = transform.localScale;
        CacheSlots();
        UpdateTiling();
    }

    private void Update()
    {
        if (transform.localScale != _lastScale)
        {
            _lastScale = transform.localScale;
            UpdateTiling();
        }
    }

    private void CacheSlots()
    {
        _slots.Clear();

        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
        {
            if (renderer == null) continue;

            foreach (var mat in renderer.materials)
            {
                if (mat == null) continue;

                foreach (var propId in TargetTextureProps)
                {
                    if (!mat.HasProperty(propId)) continue;

                    var tex = mat.GetTexture(propId);
                    if (tex == null) continue;

                    tex.wrapMode = TextureWrapMode.Repeat;
                    _slots.Add(new ScaledSlot
                    {
                        Mat = mat,
                        PropId = propId,
                        BaseScale = mat.GetTextureScale(propId)
                    });
                }
            }
        }
    }

    private void UpdateTiling()
    {
        var s = transform.localScale;
        float factor = Mathf.Max(0.01f, (Mathf.Abs(s.x) + Mathf.Abs(s.y) + Mathf.Abs(s.z)) / 3f);

        foreach (var slot in _slots)
        {
            if (slot.Mat != null)
            {
                slot.Mat.SetTextureScale(slot.PropId, slot.BaseScale * factor);
            }
        }
    }
}