// Çocuğun üstündeki kaza izi katmanı (2026-12-16): un, çamur, su, pudra, ruj, toz...
// Çocuk ağının kopyası (CocukIzMesh) üstüne saydam çizilir. Bölge maskeleri tepe rengi ve uv3'te (bağ pozunda pişirildi):
//   renk.r yüz, renk.g saç/başın üstü, renk.b eller+önkollar, renk.a bacak+ayak; uv3.x ince gürültü, uv3.y iri gürültü, uv3.z gövde/giysi, uv3.w yukarı bakan yüzey.
Shader "Yaramaz/CocukIzi"
{
    Properties
    {
        _Renk ("Renk", Color) = (1,1,1,1)
        _Bolge1 ("Bolge yuz/sac/el/bacak", Vector) = (1,1,1,1)
        _Bolge2 ("Bolge govde/ust", Vector) = (1,0,0,0)
        _Esik ("Gurultu esigi", Range(0,1)) = 0.5
        _Yumusak ("Kenar yumusakligi", Range(0.01,0.5)) = 0.12
        _Kaba ("Iri gurultu orani", Range(0,1)) = 0.5
        _Yogunluk ("Yogunluk", Range(0,1)) = 1
        _Parlak ("Parlaklik", Range(0,1)) = 0
        _Ilerleme ("Ilerleme (beliris)", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-10" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Iz"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Offset -1, -1
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Renk; float4 _Bolge1; float4 _Bolge2;
                half _Esik, _Yumusak, _Kaba, _Yogunluk, _Parlak, _Ilerleme;
            CBUFFER_END

            struct G { float4 pos : POSITION; float3 nrm : NORMAL; half4 col : COLOR; float4 uv3 : TEXCOORD2; };
            struct C { float4 pos : SV_POSITION; float3 nW : TEXCOORD0; float3 pW : TEXCOORD1; half4 col : TEXCOORD2; float4 uv3 : TEXCOORD3; };

            C vert (G g)
            {
                C c;
                c.pW = TransformObjectToWorld(g.pos.xyz);
                c.pos = TransformWorldToHClip(c.pW);
                c.nW = TransformObjectToWorldNormal(g.nrm);
                c.col = g.col; c.uv3 = g.uv3;
                return c;
            }

            half4 frag (C c) : SV_Target
            {
                float maske = saturate(dot(_Bolge1, (float4)c.col) + dot(_Bolge2.xy, c.uv3.zw));
                float n = lerp(c.uv3.x, c.uv3.y, _Kaba);
                // bölge ne kadar güçlüyse eşik o kadar düşer (yüz/saç dolu, kenarlar lekeli); ince gürültü tozlu doku verir
                float esik = lerp(1.2, _Esik - maske * 0.3, _Ilerleme);
                float a = saturate(maske * 1.6) * smoothstep(esik - _Yumusak, esik + _Yumusak, n) * lerp(0.7, 1.0, c.uv3.x) * _Yogunluk * _Renk.a;
                clip(a - 0.01);
                float3 N = normalize(c.nW);
                Light L = GetMainLight(TransformWorldToShadowCoord(c.pW));
                float d = saturate(dot(N, L.direction)) * 0.45 + 0.55;
                float3 V = normalize(GetWorldSpaceViewDir(c.pW));
                float sp = pow(saturate(dot(N, normalize(L.direction + V))), 48.0) * _Parlak * 1.6;
                float3 isik = d * L.color * lerp(1.0, L.shadowAttenuation, 0.4) * 0.8 + SampleSH(N) * 0.6;
                float3 r = _Renk.rgb * lerp(isik, 1.0, 0.35) * lerp(0.92, 1.08, c.uv3.x) + sp * L.color;
                return half4(r, saturate(a + sp * 0.5));
            }
            ENDHLSL
        }
    }
}
