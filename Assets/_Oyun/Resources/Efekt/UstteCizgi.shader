// Üstte çizgi (2026-12-29, kullanıcı bulgusu S61): robot süpürgenin nişan çizgisi halının/kilimin altına giriyordu. Yerde çizilen
// yardımcı çizgiler (nişan, yol) derinliğe bakmadan her zaman en üstte görünür: doku x renk x köşe rengi, saydam, derinlik yazmaz.
Shader "Yaramaz/UstteCizgi"
{
    Properties
    {
        _BaseMap ("Doku", 2D) = "white" {}
        _BaseColor ("Renk", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+60" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Ustte"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            CBUFFER_END
            struct Girdi { float4 konum : POSITION; float2 uv : TEXCOORD0; half4 renk : COLOR; };
            struct Cikti { float4 konum : SV_POSITION; float2 uv : TEXCOORD0; half4 renk : COLOR; };
            Cikti vert(Girdi g)
            {
                Cikti c;
                c.konum = TransformObjectToHClip(g.konum.xyz);
                c.uv = TRANSFORM_TEX(g.uv, _BaseMap);
                c.renk = g.renk;
                return c;
            }
            half4 frag(Cikti c) : SV_Target { return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, c.uv) * _BaseColor * c.renk; }
            ENDHLSL
        }
    }
}
