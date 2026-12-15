// Kapı boşluğu sahne hilesi, 2. adım: yalnız stencil'i 77 olan (açıklık) piksellerde derinliği "en uzağa" siler ve stencil'i temizler.
// Ardından çizilen koridor (Geometry+3) ve anne (Geometry+4) duvarın içinden görünür; duvarın geri kalanı onları örter.
Shader "Yaramaz/PortalDerinlik"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+2" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "DerinlikSil"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ColorMask 0
            ZWrite On
            ZTest Always
            Cull Back
            Stencil { Ref 77 Comp Equal Pass Zero }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Girdi { float4 konum : POSITION; };
            struct Cikti { float4 konum : SV_POSITION; };
            Cikti vert(Girdi g) { Cikti c; c.konum = TransformObjectToHClip(g.konum.xyz); return c; }
            float frag(Cikti c) : SV_Depth
            {
            #if UNITY_REVERSED_Z
                return 0.0;
            #else
                return 1.0;
            #endif
            }
            ENDHLSL
        }
    }
}
