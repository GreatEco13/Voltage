Shader "Voltage/Powered Door"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        [HDR] _EmissionColor ("Emission Color", Color) = (0.05,0.85,1,1)
        _PulseSpeed ("Pulse Speed", Float) = 1.25
        _PulseStrength ("Pulse Strength", Range(0,1)) = 0.4
        [PerRendererData] _DoorPowered ("Door Powered", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "CanUseSpriteAtlas" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex UnlitVertex
            #pragma fragment DoorFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY SKINNED_SPRITE

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _EmissionColor;
                float _PulseSpeed;
                float _PulseStrength;
                float _DoorPowered;
            CBUFFER_END

            Varyings UnlitVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();

                input.positionOS =
                    UnityFlipSprite(
                        input.positionOS,
                        unity_SpriteProps.xy);

                Varyings output =
                    CommonUnlitVertex(input);

                output.color =
                    input.color *
                    _Color *
                    unity_SpriteColor;

                return output;
            }

            half4 DoorFragment(Varyings input) : SV_Target
            {
                half4 color =
                    CommonUnlitFragment(
                        input,
                        input.color);

                float powered =
                    saturate(_DoorPowered);

                float pulse =
                    0.5 +
                    0.5 *
                    sin(_Time.y * _PulseSpeed);

                float phase =
                    (input.uv.x * 5.0 +
                     input.uv.y * 2.0) *
                    6.2831853 -
                    _Time.y * _PulseSpeed;

                float trace =
                    smoothstep(
                        0.72,
                        0.98,
                        0.5 +
                        0.5 *
                        sin(phase));

                float energy =
                    powered *
                    _PulseStrength *
                    (0.55 + pulse * 0.45);

                color.rgb +=
                    _EmissionColor.rgb *
                    energy *
                    (0.45 + trace * 0.35);

                return color;
            }

            ENDHLSL
        }
    }
}