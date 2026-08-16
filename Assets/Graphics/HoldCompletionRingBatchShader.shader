Shader "Cytoid/HoldCompletionRingBatch"
{
    Properties
    {
        _BaseMap ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags
        {
            "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"
        }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            UNITY_INSTANCING_BUFFER_START(PerInstanceProps)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float4, _FillProps)
            UNITY_INSTANCING_BUFFER_END(PerInstanceProps)

            uniform sampler2D _BaseMap;
            uniform float4 _BaseMap_ST;

            #define TWO_PI 6.28318530718

            v2f vert(appdata v) {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);

                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                UNITY_SETUP_INSTANCE_ID(i);

                fixed4 instanceColor = UNITY_ACCESS_INSTANCED_PROP(PerInstanceProps, _Color);
                float4 instanceFillProps = UNITY_ACCESS_INSTANCED_PROP(PerInstanceProps, _FillProps);

                float fillAmount = instanceFillProps.x;
                if (fillAmount <= 0.0) {
                    discard;
                }

                // UV is in [0, 1]. Center is at (0.5, 0.5)
                float2 centeredUV = i.uv - 0.5;

                // Radial angle starting from top (0, 0.5) and increasing clockwise:
                float angle = frac(atan2(centeredUV.x, centeredUV.y) / TWO_PI);
                // Hold completion rings extend with a bit of white
                float extendedAngle = angle / 1.33f;

                if (extendedAngle > fillAmount) {
                    discard;
                }

                fixed4 texColor = tex2D(_BaseMap, i.uv);

                if (angle > fillAmount) {
                    return texColor;
                }

                fixed4 finalColor = texColor * instanceColor;

                if (finalColor.a <= 0.001) {
                    discard;
                }

                return finalColor;
            }
            ENDCG
        }
    }
}