// Çocuğun yüzündeki çikolata lekesi (mobil test 3, 2026-12-22; Seviye 15 yüz silme penceresi).
// Çocuk ağının ten alt ağı aynı kemiklerle ikinci kez, saydam kat olarak çizilir; leke yüzün UV'sindeki maske dokusundan okunur
// (KecePopUp.Leke: maske CPU'da damgalanır, peçete sürtüldükçe azalır). Kalın yer koyu ve parlak, kenar
// lekeli ve yumuşak. Yalnız pencere açıkken var; Update yok.
Shader "Yaramaz/CikolataLeke"
{
    Properties
    {
        _Maske ("Maske (R)", 2D) = "black" {}
        _Pencere ("Maske penceresi (UV koken xy, 1/boy zw)", Vector) = (0,0,1,1)
        _Renk ("Renk", Color) = (0.40, 0.22, 0.11, 1)
        _Parlak ("Parlaklik", Range(0,1)) = 0.5
        _Yogunluk ("Yogunluk", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-10" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Leke"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Offset -1, -1
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Maske); SAMPLER(sampler_Maske);
            CBUFFER_START(UnityPerMaterial)
                float4 _Maske_ST; float4 _Pencere; half4 _Renk; half _Parlak, _Yogunluk;
            CBUFFER_END

            struct G { float4 pos : POSITION; float3 nrm : NORMAL; float2 uv : TEXCOORD0; };
            struct C { float4 pos : SV_POSITION; float3 nW : TEXCOORD0; float3 pW : TEXCOORD1; float2 uv : TEXCOORD2; };

            C vert (G g)
            {
                C c;
                c.pW = TransformObjectToWorld(g.pos.xyz);
                c.pos = TransformWorldToHClip(c.pW);
                c.nW = TransformObjectToWorldNormal(g.nrm);
                c.uv = g.uv;
                return c;
            }

            half4 frag (C c) : SV_Target
            {
                float2 q = (c.uv - _Pencere.xy) * _Pencere.zw; // ağzı ortalayan maske penceresi (dışı kenar pikselleri: boş)
                half m = SAMPLE_TEXTURE2D(_Maske, sampler_Maske, saturate(q)).r;
                // ince kenar: az kalan leke yarı saydam bulaşık, kalın yer dolu
                half a = smoothstep(0.04, 0.5, m) * 0.94 * _Yogunluk * _Renk.a;
                clip(a - 0.01);
                float3 N = normalize(c.nW);
                Light L = GetMainLight();
                float d = saturate(dot(N, L.direction)) * 0.45 + 0.55;
                float3 V = normalize(GetWorldSpaceViewDir(c.pW));
                float sp = pow(saturate(dot(N, normalize(L.direction + V))), 40.0) * _Parlak * smoothstep(0.35, 0.8, m);
                float3 isik = d * L.color * 0.8 + SampleSH(N) * 0.6;
                float3 r = _Renk.rgb * lerp(1.25, 0.85, m) * lerp(isik, 1.0, 0.45) + sp * L.color;
                return half4(r, saturate(a + sp * 0.4));
            }
            ENDHLSL
        }
    }
}
