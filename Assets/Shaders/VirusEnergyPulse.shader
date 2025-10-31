Shader "Custom/VirusEnergyPulse"
{
    Properties
    {
        _MainTex ("Base (optional)", 2D) = "white" {}
        _Tint    ("Tint", Color) = (1,0.2,0.2,1)

        _CoreColor ("Core Color", Color) = (1,0.25,0.25,1)
        _EdgeColor ("Edge Color", Color) = (1,0.6,0.2,1)

        _PulseSpeed ("Pulse Speed", Range(0,10)) = 3.0
        _FlowSpeed  ("Flow Speed",  Range(0,5))  = 0.6
        _Distort    ("Distortion",   Range(0,1)) = 0.15

        _CoreSize   ("Core Size (inner radius)", Range(0,1)) = 0.35
        _Feather    ("Edge Feather",             Range(0.01,1)) = 0.35

        _FresnelPower ("Fresnel Power", Range(1,8)) = 3.0
        _FresnelIntensity ("Fresnel Intensity", Range(0,2)) = 0.5

        _UseAdditive ("Use Additive Blend (0=Alpha)", Range(0,1)) = 1
        _Alpha       ("Alpha (if Alpha blend)", Range(0,1)) = 0.75
    }

    SubShader
    {
        Tags{ "Queue"="Transparent" "RenderType"="Transparent" }
        ZWrite Off
        Cull Back

        // 两种混合：Additive 更像能量体，Alpha 更柔
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex; float4 _MainTex_ST;
            fixed4 _Tint, _CoreColor, _EdgeColor;
            float _PulseSpeed, _FlowSpeed, _Distort;
            float _CoreSize, _Feather;
            float _FresnelPower, _FresnelIntensity;
            float _UseAdditive, _Alpha;

            struct appdata { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; };
            struct v2f {
                float4 pos:SV_POSITION;
                float2 uv:TEXCOORD0;
                float3 wPos:TEXCOORD1;
                float3 wN  :TEXCOORD2;
                float3 wV  :TEXCOORD3;
            };

            v2f vert(appdata v){
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = TRANSFORM_TEX(v.uv, _MainTex);
                o.wPos= mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wN  = UnityObjectToWorldNormal(v.normal);
                o.wV  = _WorldSpaceCameraPos.xyz - o.wPos;
                return o;
            }

            // 简单 3D 程序噪声（廉价：叠加正弦）
            float hash(float3 p){ return frac(sin(dot(p,float3(12.9898,78.233,37.719))) * 43758.5453); }
            float cheapNoise(float3 p){
                return (sin(p.x)+sin(p.y*1.3)+sin(p.z*1.7))*0.3333*0.5+0.5;
            }

            fixed4 frag(v2f i):SV_Target
            {
                // 物体空间坐标与半径（把世界转物体）
                float3 objPos = mul(unity_WorldToObject, float4(i.wPos,1)).xyz;
                float r = length(objPos);          // 0(中心) ~ 约1(边缘)，取决于模型尺寸
                // 归一化到 0..1，CoreSize 越小中心越亮
                float core = smoothstep(_CoreSize, _CoreSize - _Feather, r); // 中心亮: r < CoreSize
                core = 1.0 - core; // 0..1 中心1边0

                // 流动/扭曲：基于物体空间 + 时间
                float3 p = objPos * 4.0 + _Time.y * _FlowSpeed;
                float n  = cheapNoise(p);
                float swirl = sin((objPos.x+objPos.y+objPos.z)*6 + _Time.y * _PulseSpeed);
                float distort = lerp(0, swirl*0.1 + (n-0.5)*0.2, _Distort);

                // Fresnel（轻微轮廓，不洗白）
                float3 N = normalize(i.wN);
                float3 V = normalize(i.wV);
                float fres = pow(1.0 - saturate(dot(N,V)), _FresnelPower) * _FresnelIntensity;

                // 颜色：中心 CoreColor，向外渐变到 EdgeColor，再叠 Fresnel
                fixed3 baseCol = lerp(_EdgeColor.rgb, _CoreColor.rgb, core);
                // 发光脉冲
                float pulse = abs(sin(_Time.y * _PulseSpeed))*0.5 + 0.5; // 0.5..1
                baseCol *= (0.8 + 0.4 * pulse);

                // 贴图可选调色
                fixed3 texCol = tex2D(_MainTex, i.uv + distort).rgb * _Tint.rgb;
                fixed3 col = lerp(texCol, baseCol, 0.65) + fres;

                // 不同混合模式控制 alpha
                float a = (_UseAdditive > 0.5) ? saturate(core*0.9 + fres*0.5) : _Alpha * saturate(core + fres);
                return fixed4(col, a);
            }
            ENDCG
        }
    }
    FallBack Off
}
