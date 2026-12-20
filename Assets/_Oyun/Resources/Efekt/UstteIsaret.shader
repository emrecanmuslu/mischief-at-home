// İpucu işareti üstte (Revize 6, 2026-12-20): hedef yer işareti / ipucu noktaları bir şeyin (çocuk, mobilya) ARKASINDA kalınca
// örtülen kısmı yarı saydam düz renkle çizilir (röntgen gibi); görünen kısmı asıl malzemesiyle durur. Derinlik yazmaz.
Shader "Yaramaz/UstteIsaret"
{
    Properties { _BaseColor ("Renk", Color) = (1, 0.84, 0.42, 0.6) }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+50" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Ustte"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Greater
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            CBUFFER_END
            struct Girdi { float4 konum : POSITION; };
            struct Cikti { float4 konum : SV_POSITION; };
            Cikti vert(Girdi g) { Cikti c; c.konum = TransformObjectToHClip(g.konum.xyz); return c; }
            half4 frag(Cikti c) : SV_Target { return _BaseColor; }
            ENDHLSL
        }
    }
}
