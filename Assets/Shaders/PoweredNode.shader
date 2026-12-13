Shader "Voltage/Powered Node"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        [HDR] _EmissionColor ("Emission Color", Color) = (0.05,0.85,1,1)
        _PulseSpeed ("Pulse Speed", Float) = 1.25
        _PulseStrength ("Pulse Strength", Range(0,1)) = 0.35
        [PerRendererData] _NodePowered ("Node Powered", Float) = 0
        [PerRendererData] _NodeSelected ("Node Selected", Float) = 0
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
            #pragma fragment NodeFragment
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
                float _NodePowered;
                float _NodeSelected;
            CBUFFER_END

            Varyings UnlitVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings output = CommonUnlitVertex(input);
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }

            half4 NodeFragment(Varyings input) : SV_Target
            {
                half4 color = CommonUnlitFragment(input, input.color);
                float2 centeredUv = input.uv - 0.5;
                float radius = length(centeredUv * 2.0);
                float pulse = 0.5 + 0.5 * sin(_Time.y * _PulseSpeed);
                float core = 1.0 - smoothstep(0.08, 0.6, radius);
                float ringRadius = 0.28 + pulse * 0.035;
                float ring = 1.0 - smoothstep(0.025, 0.08, abs(radius - ringRadius));
                float powered = _NodePowered * (1.0 - _NodeSelected);
                float emission = powered * _PulseStrength *
                    (0.25 + 0.75 * pulse) * (core * 0.75 + ring * 0.45);

                color.rgb += _EmissionColor.rgb * emission;
                return color;
            }
            ENDHLSL
        }
    }
}
