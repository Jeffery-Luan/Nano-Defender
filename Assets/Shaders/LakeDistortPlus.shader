Shader "Custom/LakeDistortPlus"
{
    Properties
    {
        _MainTex ("Base (optional)", 2D) = "white" {}

        _ColorA  ("Color A", Color) = (1,0.2,0.2,1)
        _ColorB  ("Color B", Color) = (1,0.65,0.25,1)
        _ColorBlend ("Color blend: 0=time, 1=radius", Range(0,1)) = 0.35

        _Speed   ("Global Speed", Range(0.1,3)) = 1.0
        _Distort ("Distortion Strength", Range(0,1)) = 0.35

        _WaveAmp ("XY Wave Amplitude", Range(0,0.1)) = 0.035
        _WaveFreq("XY Wave Frequency", Range(1,30))  = 12

        _RippleAmp ("Radial Ripple Amp", Range(0,0.1)) = 0.045
        _RippleFreq("Radial Ripple Freq", Range(1,40)) = 18
        _RippleSpeed("Radial Ripple Speed", Range(0.1,5)) = 1.3

        _Emission ("Emission", Range(0,3)) = 1.0
        _Alpha    ("Alpha", Range(0,1)) = 0.7
    }
    SubShader
    {
        Tags{ "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
            struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };

            sampler2D _MainTex; float4 _MainTex_ST;

            fixed4 _ColorA, _ColorB;
            float  _ColorBlend;

            float _Speed, _Distort;
            float _WaveAmp, _WaveFreq;
            float _RippleAmp, _RippleFreq, _RippleSpeed;
            float _Emission, _Alpha;

            v2f vert(appdata v){
                v2f o; o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i):SV_Target
            {
                float t = _Time.y * _Speed;

                // --- 1) 双向波（更明显） ---
                float xwave = sin((i.uv.x * _WaveFreq) + t);
                float ywave = sin((i.uv.y * (_WaveFreq*1.3)) - t*0.8);
                float xy = (xwave + ywave) * _WaveAmp;

                // --- 2) 径向涟漪（从中心往外） ---
                float2 p  = i.uv - 0.5;               // 以UV中心为圆心
                float  r  = length(p);
                float  rip = sin(r * _RippleFreq - t * _RippleSpeed);
                // 半径越大衰减，避免边缘过乱
                rip *= _RippleAmp / (1.0 + r*4.0);

                // 总扭曲
                float d = (xy + rip) * _Distort;
                float2 uv = i.uv + float2(d, d);

                // --- 3) 颜色在两色之间动态过渡 ---
                // 时间分量：缓慢呼吸
                float timeBlend = 0.5 + 0.5 * sin(t*0.9);
                // 半径分量：中心→边缘渐变
                float radialBlend = saturate(r*1.4);
                float blend = lerp(timeBlend, radialBlend, _ColorBlend);

                fixed4 baseCol = tex2D(_MainTex, uv);
                fixed4 tint    = lerp(_ColorA, _ColorB, blend);
                fixed4 col     = baseCol * tint;

                // --- 4) 发光脉冲与波动同步（更醒目） ---
                float pulse = 0.3 + 0.7 * abs(sin(t*1.6 + r*2.0));
                col.rgb += tint.rgb * _Emission * pulse;

                col.a = _Alpha;
                return col;
            }
            ENDCG
        }
    }
}
