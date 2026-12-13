Shader "Voltage/Conductive Surface"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        [HDR] _EnergizedColor ("Energized Color", Color) = (0.02,0.8,1,1)
        _PulseSpeed ("Pulse Speed", Float) = 1
        _GlowStrength ("Glow Strength", Range(0,1)) = 0.45
        [PerRendererData] _Energized ("Energized", Float) = 0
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
            #pragma fragment SurfaceFragment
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
                half4 _EnergizedColor;
                float _PulseSpeed;
                float _GlowStrength;
                float _Energized;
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

            half4 SurfaceFragment(Varyings input) : SV_Target
            {
                half4 color = CommonUnlitFragment(input, input.color);
                float phase = (input.uv.x * 8.0 + input.uv.y * 1.5) *
                    6.2831853 - _Time.y * _PulseSpeed;
                float bands = smoothstep(0.58, 0.94, 0.5 + 0.5 * sin(phase));
                float pulse = 0.65 + 0.35 * sin(_Time.y * _PulseSpeed * 0.7);
                float energy = _Energized * _GlowStrength *
                    (0.2 + bands * 0.55 + pulse * 0.25);

                color.rgb = lerp(color.rgb, _EnergizedColor.rgb, saturate(energy));
                color.rgb += _EnergizedColor.rgb * energy * 0.45;
                return color;
            }
            ENDHLSL
        }
    }
}
