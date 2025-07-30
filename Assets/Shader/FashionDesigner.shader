Shader "PB/FashionDesigner"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Texture", 2D) ="white" {}
        [NoScaleOffset] _OverlayBelowTex("Overlay Below Pattern Texture", 2D) = "white" {}
        [NoScaleOffset] _OverlayAboveTex("Overlay Above Pattern Texture", 2D) = "white" {}
        [NoScaleOffset] _PatternMaskTex("Pattern Mask", 2D) = "white" {}
        _PatternTex("Pattern Texture", 2D) = "white" {}
        _PatternColor("Pattern Color", Color) = (1,1,1,1)
        _PatternReferenceSize("Pattern Reference Size", Float) = 512
        _PatternScrollSpeedX("Pattern Scroll Speed X", Float) = 0
        _PatternScrollSpeedY("Pattern Scroll Speed Y", Float) = 0
    }
    SubShader
    {
        Tags
        {
            "RenderType"="Transparent" "Queue"="Transparent"
        }
        LOD 100
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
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
            sampler2D _MainTex;
            sampler2D _PatternTex;
            sampler2D _PatternMaskTex;
            sampler2D _OverlayBelowTex;
            sampler2D _OverlayAboveTex;
            float _PatternTiling;
            float _PatternReferenceSize;
            float4 _PatternTex_ST;
            float4 _MainTex_TexelSize;
            float4 _PatternTex_TexelSize;
            float4 _PatternMaskTex_TexelSize;
            float4 _OverlayAboveTex_TexelSize;
            float4 _OverlayBelowTex_TexelSize;
            float4 _PatternColor;
            float4 _MainTex_ST;
            float _PatternScrollSpeedX;
            float _PatternScrollSpeedY;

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
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= i.color;
                static const bool hasOverlayBelowTexture = _OverlayBelowTex_TexelSize.z > 1;
                if (hasOverlayBelowTexture)
                {
                    fixed4 overlayBelowCol = tex2D(_OverlayBelowTex, i.uv);
                    col = lerp(col, float4(overlayBelowCol.rgb, 1), overlayBelowCol.a);
                }
                static const bool hasPatternTexture = _PatternTex_TexelSize.z > 1;
                if (hasPatternTexture)
                {
                    static const float2 uvScale = float2(_MainTex_TexelSize.z / _PatternReferenceSize, _MainTex_TexelSize.w / _PatternReferenceSize);
                    float2 patternScroll = float2(_PatternScrollSpeedX, _PatternScrollSpeedY) * _Time.y;
                    float2 patternUV = i.uv * uvScale * _PatternTex_ST.xy + _PatternTex_ST.zw + patternScroll;

                    fixed4 patternCol = tex2D(_PatternTex, patternUV);
                    patternCol *= _PatternColor;
                    static const bool hasPatternMask = _PatternMaskTex_TexelSize.z > 1;
                    float4 patternMaskCol;
                    if (hasPatternMask)
                    {
                        patternMaskCol = tex2D(_PatternMaskTex, i.uv);
                    }
                    else
                    {
                        patternMaskCol = float4(1, 1, 1, tex2D(_MainTex, i.uv).a);
                    }
                    patternCol *= patternMaskCol;
                    col = lerp(col, float4(patternCol.rgb, 1), patternCol.a);
                }
                static const bool hasOverlayAboveTexture = _OverlayAboveTex_TexelSize.z > 1;
                if (hasOverlayAboveTexture)
                {
                    fixed4 overlayAboveCol = tex2D(_OverlayAboveTex, i.uv);
                    col = lerp(col, float4(overlayAboveCol.rgb, 1), overlayAboveCol.a);
                }
                return col;
            }
            ENDCG
        }
    }
}