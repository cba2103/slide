Shader "PS1Horror/Low Res Composite"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _DitherStrength ("Dither Strength", Range(0, 1)) = 0.02
        _ScanlineStrength ("Scanline Strength", Range(0, 1)) = 0.005
        _ColorSteps ("Color Steps", Float) = 32
    }

    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always
        Blend One Zero

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _DitherStrength;
            float _ScanlineStrength;
            float _ColorSteps;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.screenPos = ComputeScreenPos(o.vertex);
                return o;
            }

            float Bayer4(float2 p)
            {
                int x = (int)fmod(p.x, 4.0);
                int y = (int)fmod(p.y, 4.0);
                int index = x + y * 4;
                float values[16] = {
                    0, 8, 2, 10,
                    12, 4, 14, 6,
                    3, 11, 1, 9,
                    15, 7, 13, 5
                };
                return values[index] / 16.0;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                float2 pixel = i.screenPos.xy / max(i.screenPos.w, 0.0001) * _ScreenParams.xy;
                float dither = (Bayer4(pixel) - 0.5) * _DitherStrength;
                float steps = max(4, _ColorSteps);

                col.rgb = floor(saturate(col.rgb + dither) * steps + 0.5) / steps;
                float scan = (fmod(pixel.y, 2.0) < 1.0) ? 1.0 : 1.0 - _ScanlineStrength;
                col.rgb *= scan;
                return col;
            }
            ENDCG
        }
    }
}
