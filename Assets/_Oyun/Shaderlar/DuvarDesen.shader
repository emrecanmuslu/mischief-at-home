// Duvar kâğıdı / desen (2026-12-21, kullanıcı onaylı; GDD "Duvar renk ve desenleri"): URP Lit'in ileri geçişi, UV dünya uzayından.
// Kutu3B ağı her yüze 0..1 UV verir (yan duvarda U = yükseklik) ve oda şekli duvarları parça parça keser; desen bu yüzden
// mesh UV'si yerine dünya konumundan döşenir: U = duvar boyunca (normalin yatay dikmesi), V = çizicinin tabanından yükseklik.
// _BaseMap_ST.xy = 1 / karo (metre). Statik birleştirmede köşeler zaten dünya uzayında; parça eklerinde desen kaymaz.
// Gölge/derinlik geçişleri URP Lit'ten (aynı UnityPerMaterial: SRP Batcher uyumlu). Saydamlaştırıcı _Surface/_SrcBlend ile saydam eş üretir.
Shader "Yaramaz/DuvarDesen"
{
    Properties
    {
        [MainTexture] _BaseMap("Desen", 2D) = "white" {}
        [MainColor] _BaseColor("Renk", Color) = (1,1,1,1)
        _Smoothness("Parlaklık", Range(0, 1)) = 0.12
        _Metallic("Metal", Range(0, 1)) = 0
        _Cutoff("Alfa kesme", Range(0, 1)) = 0.5
        [HideInInspector] _Surface("__surface", Float) = 0
        [HideInInspector] _Blend("__blend", Float) = 0
        [HideInInspector] _Cull("__cull", Float) = 2
        [HideInInspector] _SrcBlend("__src", Float) = 1
        [HideInInspector] _DstBlend("__dst", Float) = 0
        [HideInInspector] _SrcBlendAlpha("__srcA", Float) = 1
        [HideInInspector] _DstBlendAlpha("__dstA", Float) = 0
        [HideInInspector] _ZWrite("__zw", Float) = 1
        [HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0
        [HideInInspector] _ReceiveShadows("Receive Shadows", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend[_SrcBlend][_DstBlend], [_SrcBlendAlpha][_DstBlendAlpha]
            ZWrite[_ZWrite]
            Cull[_Cull]
            AlphaToMask[_AlphaToMask]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex DuvarVertex
            #pragma fragment LitPassFragment

            #pragma shader_feature_local _RECEIVE_SHADOWS_OFF
            #pragma shader_feature_local_fragment _SURFACE_TYPE_TRANSPARENT

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"

            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ LOD_FADE_CROSSFADE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"

            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            // mat duvar (Mat.mat gibi): parlama ve gök yansıması yok; yoksa Evim'in açık göğü desene mavi-gri vurur
            #define _SPECULARHIGHLIGHTS_OFF 1
            #define _ENVIRONMENTREFLECTIONS_OFF 1
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            // Evim (2026-12-26): 1 iken U nesnenin kendi merkezinden ölçülür; oda karuselde kayarken desen duvarla birlikte gider
            // (dünya x'inden okununca duvarın üstünde akıyordu). Bölümlerde 0 (statik birleştirme: dünya uzayı). OyunAkisi.Ev ayarlar.
            float _DesenNesne;

            Varyings DuvarVertex(Attributes input)
            {
                Varyings o = LitPassVertex(input);
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                float3 n = TransformObjectToWorldNormal(input.normalOS);
                float2 t = float2(-n.z, n.x);
                float l = length(t);
                float3 wr = w - TransformObjectToWorld(float3(0, 0, 0)) * _DesenNesne;
                float u = l > 0.3 ? dot(wr.xz, t / l) : wr.x; // tepe/alt yüz: x
                // V çizicinin tabanından (unity_RendererBounds_Min): yüzen Evim adası süzülürken desen duvarla birlikte gider
                o.uv = float2(u, w.y - unity_RendererBounds_Min.y) * _BaseMap_ST.xy + _BaseMap_ST.zw;
                return o;
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
        UsePass "Universal Render Pipeline/Lit/DEPTHNORMALS"
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
