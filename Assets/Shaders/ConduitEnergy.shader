Shader "Voltage/Conduit Energy"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        [HDR] _EnergyColor ("Energy Color", Color) = (0.05,0.85,1,1)
        _FlowSpeed ("Flow Speed", Float) = 0.75
        _GlowStrength ("Glow Strength", Range(0,1)) = 0.55
        [PerRendererData] _FlowDirection ("Flow Direction", Float) = 1
        [PerRendererData] _FlowPosition ("Flow Position", Range(0,1)) = 0
        [PerRendererData] _Powered ("Powered", Float) = 0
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
            #pragma fragment EnergyFragment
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
                half4 _EnergyColor;
                float _FlowSpeed;
                float _GlowStrength;
                float _FlowDirection;
                float _FlowPosition;
                float _Powered;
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

            half4 EnergyFragment(Varyings input) : SV_Target
            {
                half4 color = CommonUnlitFragment(input, input.color);
                float routePhase = frac(_FlowPosition - _Time.y * _FlowSpeed);
                float routeDistance = min(routePhase, 1.0 - routePhase);
                float routePulse = 1.0 - smoothstep(0.035, 0.18, routeDistance);

                float localU = _FlowDirection < 0.0 ? 1.0 - input.uv.x : input.uv.x;
                float localPhase = frac(localU * 2.0 - _Time.y * _FlowSpeed);
                float localDistance = min(localPhase, 1.0 - localPhase);
                float localPulse = 1.0 - smoothstep(0.04, 0.2, localDistance);

                float energy = _Powered * _GlowStrength *
                    (0.12 + routePulse * 0.7 + localPulse * 0.25);
                color.rgb = lerp(color.rgb, _EnergyColor.rgb, saturate(energy));
                color.rgb += _EnergyColor.rgb * energy * 0.3;
                return color;
            }
            ENDHLSL
        }
    }
}
