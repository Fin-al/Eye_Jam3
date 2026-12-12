Shader "Custom/EtchingPost"
{
    Properties
    {
        _HatchLight ("Hatch Light", 2D) = "white" {}
        _HatchMid ("Hatch Mid", 2D) = "white" {}
        _HatchDark ("Hatch Dark", 2D) = "white" {}
        _PaperTex ("Paper Texture", 2D) = "white" {}
        _PaperColor ("Paper Color", Color) = (0.89, 0.84, 0.70, 1)
        _InkColor ("Ink Color", Color) = (0.1, 0.07, 0.05, 1)
        _HatchScale ("Hatch Scale", Float) = 0.5
        _Exposure ("Exposure", Float) = 8
        _LightLimit ("Light Limit", Float) = 0.75
        _MidLimit ("Mid Limit", Float) = 0.5
        _DarkLimit ("Dark Limit", Float) = 0.25
        _Jitter ("Band Jitter", Float) = 0.08
        _ColorAmount ("Color Amount", Range(0, 1)) = 0.8
        _InkTint ("Ink Tint", Range(0, 1)) = 0.3
        _OutlineThreshold ("Outline Threshold", Float) = 0.4
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            TEXTURE2D(_HatchLight); SAMPLER(sampler_HatchLight);
            TEXTURE2D(_HatchMid);   SAMPLER(sampler_HatchMid);
            TEXTURE2D(_HatchDark);  SAMPLER(sampler_HatchDark);
            TEXTURE2D(_PaperTex);   SAMPLER(sampler_PaperTex);
            float4 _PaperColor, _InkColor;
            float _HatchScale, _Exposure, _LightLimit, _MidLimit, _DarkLimit, _Jitter;
            float _ColorAmount, _InkTint, _OutlineThreshold, _BoilTime;

            float noise(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            float triplanar(TEXTURE2D_PARAM(tex, samp), float3 pos, float3 normal)
            {
                float3 weights = abs(normal);
                weights /= (weights.x + weights.y + weights.z);
                float x = SAMPLE_TEXTURE2D(tex, samp, pos.yz).r;
                float y = SAMPLE_TEXTURE2D(tex, samp, pos.xz).r;
                float z = SAMPLE_TEXTURE2D(tex, samp, pos.xy).r;
                return x * weights.x + y * weights.y + z * weights.z;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float2 wobble = (float2(noise(floor(uv * 150) + _BoilTime), noise(floor(uv * 150) + _BoilTime + 7)) - 0.5) * 0.002;
                float2 texel = 1.0 / _ScreenParams.xy;

                float3 sceneColor = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv).rgb;
                float brightness = dot(sceneColor, float3(0.299, 0.587, 0.114));

                // keep the color of the scene (colored lights and objects)
                float3 chroma = sceneColor / max(max(sceneColor.r, max(sceneColor.g, sceneColor.b)), 0.0001);
                float chromaWeight = saturate(brightness * 4);
                chroma = lerp(float3(1, 1, 1), chroma, chromaWeight * _ColorAmount);

                // exposure curve: small light changes become big brightness changes
                brightness = 1 - exp(-brightness * _Exposure);
                brightness += (noise(uv * _ScreenParams.xy * 0.5 + _BoilTime) - 0.5) * _Jitter;

                float depth = SampleSceneDepth(uv);
                float3 normal = SampleSceneNormals(uv);
                float3 worldPosition = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                float3 hatchPosition = worldPosition * _HatchScale + float3(wobble, wobble.x);

                float hatch = 1;
                bool isSky = depth < 0.0001;
                if (!isSky)
                {
                    if (brightness < _LightLimit) hatch *= triplanar(TEXTURE2D_ARGS(_HatchLight, sampler_HatchLight), hatchPosition, normal);
                    if (brightness < _MidLimit) hatch *= triplanar(TEXTURE2D_ARGS(_HatchMid, sampler_HatchMid), hatchPosition, normal);
                    if (brightness < _DarkLimit) hatch *= triplanar(TEXTURE2D_ARGS(_HatchDark, sampler_HatchDark), hatchPosition, normal);
                }

                float depthA = SampleSceneDepth(uv + wobble + texel * float2(1, 1));
                float depthB = SampleSceneDepth(uv + wobble + texel * float2(-1, -1));
                float3 normalA = SampleSceneNormals(uv + wobble + texel * float2(1, 1));
                float3 normalB = SampleSceneNormals(uv + wobble + texel * float2(-1, -1));
                float depthEdge = saturate(abs(depthA - depthB) * 400);
                float normalEdge = length(normalA - normalB);
                float outline = step(_OutlineThreshold, max(depthEdge, normalEdge));

                float ink = saturate((1 - hatch) + outline);
                float3 paper = _PaperColor.rgb * SAMPLE_TEXTURE2D(_PaperTex, sampler_PaperTex, uv * 3).rgb * chroma;
                float3 inkColor = lerp(_InkColor.rgb, _InkColor.rgb * chroma * 2, _InkTint);
                return float4(lerp(paper, inkColor, ink), 1);
            }
            ENDHLSL
        }
    }
}