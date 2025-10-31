Shader "Custom/LakeDistort"
{
    Properties
    {
        _MainTex ("Base (optional)", 2D) = "white" {}
        _Color   ("Tint", Color) = (1,0.2,0.2,1)
        _Speed   ("Wave Speed", Range(0.1,2)) = 0.5
        _Distort ("Distortion Strength", Range(0,1)) = 0.2
        _Emission("Emission", Range(0,2)) = 0.8
        _Alpha   ("Alpha", Range(0,1)) = 0.7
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
            fixed4 _Color; float _Speed, _Distort, _Emission, _Alpha;

            v2f vert(appdata v){
                v2f o; o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv,_MainTex);
                return o;
            }

            fixed4 frag(v2f i):SV_Target{
                // 简单波纹扭曲
                float w = sin((i.uv.x + _Time.y * _Speed) * 10) * 0.02;
                float2 uv = i.uv + float2(w, w) * _Distort;

                fixed4 col = tex2D(_MainTex, uv) * _Color;

                // 发光脉冲
                float pulse = abs(sin(_Time.y * 1.5));
                col.rgb += col.rgb * _Emission * pulse * 0.5;

                col.a = _Alpha;
                return col;
            }
            ENDCG
        }
    }
}
