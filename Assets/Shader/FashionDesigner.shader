Shader "PB/FashionDesigner"
{
    
    Properties
    {
        [NoScaleOffset] _MainTex("Base Sprite (PSB)", 2D) = "white" {}
        [NoScaleOffset] _OverlayTex("Overlay Sprite (PNG)", 2D) = "white" {}
        _OverlayTint("Overlay Tint", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Lighting Off
            Fog { Mode Off }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _OverlayTex;
            float4 _MainTex_TexelSize;
            float4 _OverlayTex_TexelSize;
            float4 _OverlayTint;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 baseCol = tex2D(_MainTex, i.uv) * i.color;

                // Only blend if overlay exists (prevents white box if not set)
                static const bool hasOverlay = _OverlayTex_TexelSize.z > 1;
                if (hasOverlay)
                {
                    fixed4 overlayCol = tex2D(_OverlayTex, i.uv) * _OverlayTint;
                    baseCol = lerp(baseCol, overlayCol, overlayCol.a);
                }

                return baseCol;
            }
            ENDCG
        }
    }
}
