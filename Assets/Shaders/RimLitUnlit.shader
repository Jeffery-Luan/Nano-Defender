Shader "Custom/RimLitUnlit"
{
    Properties
    {
        _MainTex   ("Albedo (optional)", 2D) = "white" {}
        _Color     ("Base Color", Color) = (1,1,1,1)

        _RimColor  ("Rim Color", Color) = (1,0.3,0.3,1)
        _RimPower  ("Rim Power (edge sharpness)", Range(0.5,8)) = 2.5
        _RimIntensity ("Rim Intensity", Range(0,3)) = 1.2

        // 可选：受击脉冲（不开启时保持 0）
        _HitStrength ("Hit Pulse Strength (optional)", Range(0,1)) = 0
        _PulseSpeed  ("Pulse Speed", Range(0,10)) = 4
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100
        Cull Back
        ZWrite On
        // 不用透明混合；Rim 作为自发光叠加到基色

        Pass
        {
            CGPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            fixed4 _RimColor;
            float  _RimPower;
            float  _RimIntensity;

            float  _HitStrength;
            float  _PulseSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos   : SV_POSITION;
                float2 uv    : TEXCOORD0;
                float3 wN    : TEXCOORD1; // world normal
                float3 wV    : TEXCOORD2; // world view dir
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);

                // 世界空间法线 & 视线方向
                float3 wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wN = UnityObjectToWorldNormal(v.normal);
                o.wV = _WorldSpaceCameraPos.xyz - wPos;

                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 基色
                fixed4 baseCol = tex2D(_MainTex, i.uv) * _Color;

                // 归一化
                float3 N = normalize(i.wN);
                float3 V = normalize(i.wV);

                // Fresnel 风格 Rim：1 - dot(N, V)
                float rim = 1.0 - saturate(dot(N, V));
                rim = pow(rim, _RimPower);

                // 受击脉冲（可选，_HitStrength==0 时无效果）
                float pulse = 1.0 + _HitStrength * 0.8 * abs(sin(_Time.y * _PulseSpeed));

                fixed3 rimCol = _RimColor.rgb * (rim * _RimIntensity * pulse);

                // 自发光叠加
                fixed3 rgb = baseCol.rgb + rimCol;

                return fixed4(rgb, 1.0);
            }
            ENDCG
        }
    }
    FallBack Off
}
