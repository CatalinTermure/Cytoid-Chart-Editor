Shader "Cytoid/HoldTriangleBatch"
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
                float2 worldPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            UNITY_INSTANCING_BUFFER_START(PerInstanceProps)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float4, _TilingProps)
            UNITY_INSTANCING_BUFFER_END(PerInstanceProps)

            uniform sampler2D _BaseMap;
            uniform float4 _BaseMap_ST;

            v2f vert(appdata v) {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.vertex = UnityWorldToClipPos(worldPos);
                o.worldPos = worldPos.xy;
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);

                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                UNITY_SETUP_INSTANCE_ID(i);

                fixed4 instanceColor = UNITY_ACCESS_INSTANCED_PROP(PerInstanceProps, _Color);
                float4 instanceTiling = UNITY_ACCESS_INSTANCED_PROP(PerInstanceProps, _TilingProps);

                float2 tiling = instanceTiling.xy;
                float2 offset = instanceTiling.zw;

                float2 uv = i.worldPos * tiling + offset;
                fixed4 texColor = tex2D(_BaseMap, uv);

                return texColor * instanceColor;
            }
            ENDCG
        }
    }
}