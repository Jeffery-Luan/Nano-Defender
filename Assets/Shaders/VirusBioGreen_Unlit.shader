Shader "Custom/VirusBioGreen_Unlit"
{
    Properties
    {
        _BaseColor   ("Base Green", Color) = (0.25, 0.95, 0.45, 1)
        _AlbedoTex   ("Albedo (optional)", 2D) = "white" {}

        _VeinTex     ("Vein/Cell Texture (tileable)", 2D) = "gray" {}
        _VeinScale   ("Triplanar Scale", Float) = 1.6
        _VeinContrast("Vein Contrast", Range(0.5, 4)) = 2.0
        _VeinThreshold("Vein Threshold", Range(0.0, 1.0)) = 0.45

        _GlowColor   ("Glow Color", Color) = (0.6, 1.0, 0.7, 1)
        _GlowIntensity("Glow Intensity", Range(0, 3)) = 1.2
        _PulseSpeed  ("Pulse Speed", Range(0, 10)) = 3.0

        _RimColor    ("Rim (subtle)", Color) = (0.8, 1.0, 0.9, 1)
        _RimPower    ("Rim Power", Range(1, 8)) = 4.0
        _RimIntensity("Rim Intensity", Range(0, 1)) = 0.2
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _AlbedoTex; float4 _AlbedoTex_ST;
            sampler2D _VeinTex;
            fixed4 _BaseColor;
            float  _VeinScale, _VeinContrast, _VeinThreshold;
            fixed4 _GlowColor; float _GlowIntensity, _PulseSpeed;
            fixed4 _RimColor;  float _RimPower, _RimIntensity;

            struct appdata {
                float4 vertex: POSITION;
                float3 normal: NORMAL;
                float2 uv    : TEXCOORD0;
            };
            struct v2f {
                float4 pos : SV_POSITION;
                float3 wPos: TEXCOORD0;
                float3 wN  : TEXCOORD1;
                float2 uv  : TEXCOORD2;
                float3 wV  : TEXCOORD3;
            };

            v2f vert(appdata v){
                v2f o;
                float3 wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos  = UnityObjectToClipPos(v.vertex);
                o.wPos = wPos;
                o.wN   = UnityObjectToWorldNormal(v.normal);
                o.uv   = TRANSFORM_TEX(v.uv, _AlbedoTex);
                o.wV   = _WorldSpaceCameraPos.xyz - wPos;
                return o;
            }

            float triSampleR(sampler2D tex, float3 wpos, float3 wn, float scale){
                float3 n = abs(normalize(wn)) + 1e-5;
                n /= (n.x + n.y + n.z);
                float2 uvX = wpos.zy * scale;
                float2 uvY = wpos.xz * scale;
                float2 uvZ = wpos.xy * scale;
                float sx = tex2D(tex, uvX).r;
                float sy = tex2D(tex, uvY).r;
                float sz = tex2D(tex, uvZ).r;
                return sx * n.x + sy * n.y + sz * n.z;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 N = normalize(i.wN);
                float3 V = normalize(i.wV);

                // Base
                fixed3 baseCol = _BaseColor.rgb * tex2D(_AlbedoTex, i.uv).rgb;

                // Triplanar vein mask
                float vein = triSampleR(_VeinTex, i.wPos * 0.5, N, _VeinScale);
                vein = pow(saturate(vein), _VeinContrast);
                float mask = saturate((vein - _VeinThreshold) / max(1e-3, 1.0 - _VeinThreshold));

                // Emissive pulse on veins
                float pulse = 0.5 + 0.5 * sin(_Time.y * _PulseSpeed);
                fixed3 glow = _GlowColor.rgb * (mask * _GlowIntensity * pulse);

                // Subtle rim (unlit)
                float fres = pow(1.0 - saturate(dot(N, V)), _RimPower);
                fixed3 rim  = _RimColor.rgb * (fres * _RimIntensity);

                return fixed4(baseCol + glow + rim, 1.0);
            }
            ENDCG
        }
    }
    FallBack Off
}
