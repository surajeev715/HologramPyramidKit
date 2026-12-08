//Foil look for the balloons, like a matcap: the "studio light" is fixed to the camera, so the balloons are shaded the same way
//in every view of the pyramid. It needs no scene lights (the scene has none) and never reflects the background.
//Shading: lit side brighter, other side and the outline darker, plus a sharp highlight and a broad sheen.
Shader "Hologram/Balloon Foil"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _LightDirection ("Light Direction (camera space: x right, y up, z towards camera)", Vector) = (-0.45, 0.6, 0.65, 0)
        _Shadow ("Shadow Strength", Range(0, 1)) = 0.6
        _EdgeDarkening ("Edge Darkening", Range(0, 1)) = 0.55
        _HighlightColor ("Highlight Color", Color) = (1, 1, 1, 1)
        _HighlightStrength ("Highlight Strength", Range(0, 2)) = 0.9
        _HighlightSharpness ("Highlight Sharpness", Range(4, 256)) = 60
        _SheenStrength ("Sheen Strength", Range(0, 1)) = 0.3
        _SheenSharpness ("Sheen Sharpness", Range(1, 32)) = 6
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }

        //Both sides, so the thin shreds of a popped balloon stay visible from behind.
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            fixed4 _Color;
            float4 _LightDirection;
            float _Shadow;
            float _EdgeDarkening;
            fixed4 _HighlightColor;
            float _HighlightStrength;
            float _HighlightSharpness;
            float _SheenStrength;
            float _SheenSharpness;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 viewNormal : TEXCOORD0;
                float3 viewPos : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.viewNormal = mul((float3x3)UNITY_MATRIX_IT_MV, v.normal);
                o.viewPos = UnityObjectToViewPos(v.vertex);
                return o;
            }

            fixed4 frag(v2f i, fixed facing : VFACE) : SV_Target
            {
                float3 n = normalize(i.viewNormal) * (facing > 0 ? 1 : -1);
                float3 toCamera = normalize(-i.viewPos);
                float3 toLight = normalize(_LightDirection.xyz);
                float3 halfway = normalize(toLight + toCamera);

                //Soft light and shadow (half Lambert), so the dark side never turns black.
                float lit = dot(n, toLight) * 0.5 + 0.5;
                float shade = lerp(1 - _Shadow, 1, lit);

                //Darker towards the outline, which makes the round shape readable.
                float edge = 1 - saturate(dot(n, toCamera));
                shade *= 1 - _EdgeDarkening * edge * edge;

                float facingLight = saturate(dot(n, halfway));
                float highlight = pow(facingLight, _HighlightSharpness) * _HighlightStrength;
                float sheen = pow(facingLight, _SheenSharpness) * _SheenStrength;

                fixed3 color = _Color.rgb * shade + _HighlightColor.rgb * (highlight + sheen);
                return fixed4(color, 1);
            }
            ENDCG
        }
    }
}
