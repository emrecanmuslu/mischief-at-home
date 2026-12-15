// Kapı boşluğu sahne hilesi (2026-12-15, anne geliyor), 1. adım: kapı açıklığında duvardan önde hiçbir şey yoksa stencil'e 1 yazar.
// Renge ve derinliğe dokunmaz. Açıklığın önündeki eşya (masa, anne) derinlik testinde kazanır, işaretlenmez.
Shader "Yaramaz/PortalMaske"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+1" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Isaret"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ColorMask 0
            ZWrite Off
            ZTest LEqual
            Cull Back
            Stencil { Ref 77 Comp Always Pass Replace }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Girdi { float4 konum : POSITION; };
            struct Cikti { float4 konum : SV_POSITION; };
            Cikti vert(Girdi g) { Cikti c; c.konum = TransformObjectToHClip(g.konum.xyz); return c; }
            half4 frag(Cikti c) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
