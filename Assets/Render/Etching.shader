Shader "Custom/Etching"
{
    Properties
    {
        _HatchLight ("Hatch Light", 2D) = "white" {}
        _HatchMid ("Hatch Mid", 2D) = "white" {}
        _HatchDark ("Hatch Dark", 2D) = "white" {}
        _Scale ("Hatch Scale", Float) = 2
        _Wobble ("Wobble", Float) = 0.01
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_HatchLight); SAMPLER(sampler_HatchLight);
            TEXTURE2D(_HatchMid);   SAMPLER(sampler_HatchMid);
            TEXTURE2D(_HatchDark);  SAMPLER(sampler_HatchDark);
            float _Scale, _Wobble;
            float _BoilTime;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
                float3 normalOS : TEXCOORD2;
                float3 normalWS : TEXCOORD3;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionOS = input.positionOS.xyz;
                output.normalOS = input.normalOS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float noise(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            // triplanar sample in object space so lines stick to the object
            float triplanar(TEXTURE2D_PARAM(tex, samp), float3 pos, float3 normal)
            {
                float3 weights = abs(normal);
                weights /= (weights.x + weights.y + weights.z);
                float x = SAMPLE_TEXTURE2D(tex, samp, pos.yz).r;
                float y = SAMPLE_TEXTURE2D(tex, samp, pos.xz).r;
                float z = SAMPLE_TEXTURE2D(tex, samp, pos.xy).r;
                return x * weights.x + y * weights.y + z * weights.z;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.normalWS);
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                float light = saturate(dot(normal, mainLight.direction)) * mainLight.shadowAttenuation;
                light = saturate(light + 0.15); // small ambient

                float wobble = (noise(floor(input.positionOS.xy * 20) + _BoilTime) - 0.5) * _Wobble;
                float3 pos = input.positionOS * _Scale + wobble;

                float hatch = 1;
                if (light < 0.8) hatch *= triplanar(TEXTURE2D_ARGS(_HatchLight, sampler_HatchLight), pos, input.normalOS);
                if (light < 0.55) hatch *= triplanar(TEXTURE2D_ARGS(_HatchMid, sampler_HatchMid), pos, input.normalOS);
                if (light < 0.3) hatch *= triplanar(TEXTURE2D_ARGS(_HatchDark, sampler_HatchDark), pos, input.normalOS);
                if (light < 0.12) hatch *= 0.2;

                return half4(hatch, hatch, hatch, 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}