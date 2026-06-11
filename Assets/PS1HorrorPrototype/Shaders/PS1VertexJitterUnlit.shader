Shader "PS1Horror/Vertex Jitter Unlit"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _MainTex ("Texture", 2D) = "white" {}
        _JitterGrid ("Vertex Snap Grid", Float) = 0.05
        _ColorSteps ("Color Steps", Float) = 16
        _FogStrength ("Fog Strength", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 80

        Pass
        {
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float fogCoord : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _MainTex_ST;
                float _JitterGrid;
                float _ColorSteps;
                float _FogStrength;
            CBUFFER_END

            float _PS1SceneDarkness;
            float4 _PS1FlashlightPosition;
            float4 _PS1FlashlightDirection;
            float4 _PS1FlashlightParams;
            float4 _PS1FlashlightBlendParams;
            float4 _PS1FlashlightColor;

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 world = TransformObjectToWorld(input.positionOS.xyz);

                if (_JitterGrid > 0.0001)
                {
                    world = floor(world / _JitterGrid + 0.5) * _JitterGrid;
                }

                output.positionHCS = TransformWorldToHClip(world);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.fogCoord = ComputeFogFactor(output.positionHCS.z);
                output.worldPos = world;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half4 color = tex * _BaseColor;

                float steps = max(4, _ColorSteps);
                color.rgb = floor(saturate(color.rgb) * steps + 0.5) / steps;
                float3 revealedColor = color.rgb;
                color.rgb *= 1.0 - saturate(_PS1SceneDarkness);
                color.rgb = lerp(color.rgb, MixFog(color.rgb, input.fogCoord), _FogStrength);

                if (_PS1FlashlightParams.w > 0.5)
                {
                    float3 toPixel = input.worldPos - _PS1FlashlightPosition.xyz;
                    float distanceToPixel = length(toPixel);
                    float3 lightDirection = normalize(toPixel);
                    float coneDot = dot(lightDirection, normalize(_PS1FlashlightDirection.xyz));
                    float range01 = saturate(distanceToPixel / max(0.001, _PS1FlashlightParams.x));

                    float outerCone = _PS1FlashlightParams.y;
                    float edgeWidth = max(0.02, 0.24 * _PS1FlashlightBlendParams.w);
                    float angleMask = smoothstep(outerCone - edgeWidth, outerCone + 0.001, coneDot);
                    float rangeMask = smoothstep(1.0, 0.82, range01);

                    float beam = angleMask * rangeMask * _PS1FlashlightBlendParams.x;
                    float3 flashlightColor = lerp(float3(1.0, 1.0, 1.0), _PS1FlashlightColor.rgb, 0.75);
                    color.rgb = lerp(color.rgb, revealedColor * flashlightColor, saturate(beam));
                }

                return color;
            }
            ENDHLSL
        }
    }
}
