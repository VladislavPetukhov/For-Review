Shader "Custom/CRT_Overlay"
{
    Properties
    {
        _ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.3
        _ScanlineCount ("Scanline Count", Float) = 200
        _VignetteIntensity ("Vignette Intensity", Range(0, 1)) = 0.5
        _CurvatureAmount ("Curvature", Range(0, 0.5)) = 0.1
        _ChromaOffset ("Chroma Offset", Range(0, 0.02)) = 0.005
        _NoiseIntensity ("Noise Intensity", Range(0, 1)) = 0.05
        _FlickerSpeed ("Flicker Speed", Float) = 3.0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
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
            };

            float _ScanlineIntensity;
            float _ScanlineCount;
            float _VignetteIntensity;
            float _CurvatureAmount;
            float _ChromaOffset;
            float _NoiseIntensity;
            float _FlickerSpeed;

            float2 ApplyCurvature(float2 uv)
            {
                float2 centered = uv * 2.0 - 1.0;
                float2 offset = centered.yx * centered.yx * _CurvatureAmount;
                centered += centered * offset;
                return centered * 0.5 + 0.5;
            }

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = ApplyCurvature(IN.uv);

                // curvature
                if (uv.x < 0 || uv.x > 1 || uv.y < 0 || uv.y > 1)
                    return half4(0, 0, 0, 1);

                // scanlines
                float scanline = sin(uv.y * _ScanlineCount * 3.14159) * 0.5 + 0.5;
                scanline = lerp(1.0, scanline, _ScanlineIntensity);

                // vignette
                float2 vigUV = uv * 2.0 - 1.0;
                float vignette = 1.0 - dot(vigUV, vigUV) * _VignetteIntensity;
                vignette = saturate(vignette);

                // chromatic aberration
                float chromaR = sin(uv.y * _ScanlineCount * 3.14159 + _ChromaOffset * 100) * _ChromaOffset;
                float chromaB = sin(uv.y * _ScanlineCount * 3.14159 - _ChromaOffset * 100) * _ChromaOffset;
                float r = saturate(chromaR + 0.0);
                float g = 0.0;
                float b = saturate(chromaB + 0.0);

                // noise
                float noise = Hash(float2(uv.x + _Time.y * 0.1, uv.y + _Time.y * 0.07));
                noise = (noise - 0.5) * _NoiseIntensity;

                // flicker
                float flicker = 1.0 + sin(_Time.y * _FlickerSpeed) * 0.02;

                float3 color = float3(r, g, b);
                color += noise;
                color *= scanline * vignette * flicker;

                float alpha = (1.0 - vignette * (1.0 - _VignetteIntensity)) * scanline;
                alpha = saturate(alpha * 0.6 + 0.1);

                return half4(saturate(color), alpha);
            }
            ENDHLSL
        }
    }
}