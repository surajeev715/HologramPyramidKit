//Soft round dot for the snowflakes of SnowFall. Unlit, so the flakes look the same from every side of the pyramid.
//It needs no texture: the dot is computed from the particle's UV, and the particle color sets its color and fading.
Shader "Hologram/Snowflake"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _Softness ("Edge Softness", Range(0.01, 1)) = 0.6
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "PreviewType" = "Plane" }

        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Softness;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                //-1 to 1, so the middle of the particle is at 0.
                o.uv = v.uv * 2 - 1;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                //Fully visible in the middle, fading out toward the particle's edge.
                float alpha = 1 - smoothstep(1 - _Softness, 1, length(i.uv));
                return fixed4(i.color.rgb, i.color.a * alpha);
            }
            ENDCG
        }
    }
}
