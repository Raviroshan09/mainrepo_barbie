Shader "Custom/NewSurfaceShader"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Main Texture", 2D) = "white" {}
        _MainColor("Main color", Color) = (1,1,1,1)

        [NoScaleOffset] _Highlight("Highlight", 2D) = "white" {}
        _HighlightColor("Highlight Color", Color) = (1,1,1,1)
        _Highlight_ST("Highlight Tiling & Offset", Vector) = (1,1,0,0)

        [NoScaleOffset] _ShadowTex("Shadow", 2D) = "white" {}
        _ShadowColor("Shadow Color", Color) = (1,1,1,1)
        _ShadowTex_ST("Shadow Tiling & Offset", Vector) = (1,1,0,0)

        [NoScaleOffset] _PatternTex("Pattern", 2D) = "white" {}
        _PatternColor("Pattern Color", Color) = (1,1,1,1)
        _PatternTex_ST("Pattern Tiling & Offset", Vector) = (1,1,0,0)

        [NoScaleOffset]_BaseTex("Base Texture", 2D) = "white" {}
        _BaseColor("Base Color", Color) = (1,1,1,1)
        _BaseTex_ST("Base Tiling & Offset", Vector) = (1,1,0,0)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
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
            sampler2D _BaseTex;
            sampler2D _Highlight;
            sampler2D _ShadowTex;
            sampler2D _PatternTex;

            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            float4 _BaseTex_TexelSize;
            float4 _ShadowTex_TexelSize;
            float4 _Highlight_TexelSize;
            float4 _PatternTex_TexelSize;

            float4 _MainColor;
            float4 _BaseColor;
            float4 _HighlightColor;
            float4 _ShadowColor;
            float4 _PatternColor;

            float4 _BaseTex_ST;
            float4 _Highlight_ST;
            float4 _ShadowTex_ST;
            float4 _PatternTex_ST;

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
            fixed4 col = tex2D(_MainTex, i.uv) * _MainColor;

            float2 MainSize = float2(1.0 / _MainTex_TexelSize.x, 1.0 / _MainTex_TexelSize.y);
            float2 BaseUV;

    // Base (preserves its own proportion)
    if (_BaseTex_TexelSize.z > 1)
    {
        float2 BaseSize = float2(1.0 / _BaseTex_TexelSize.x, 1.0 / _BaseTex_TexelSize.y);
        float2 scale = MainSize / BaseSize;
         BaseUV = (i.uv - 0.5) * scale + 0.5 + _BaseTex_ST.zw;
        BaseUV *= _BaseTex_ST.xy;

        fixed4 BaseCol = tex2D(_BaseTex, BaseUV) * _BaseColor;
        float alphaMask = tex2D(_MainTex, i.uv).a;
        BaseCol.a *= alphaMask;
        col = lerp(col, float4(BaseCol.rgb, 1), BaseCol.a);
    }

    // Pattern (preserves its own proportion)
    if (_PatternTex_TexelSize.z > 1){
        float2 PatternSize = float2(1.0 / _PatternTex_TexelSize.x, 1.0 / _PatternTex_TexelSize.y);
        float2 scale = MainSize / PatternSize;
        float2 PatternUV = (i.uv - 0.5) * scale + 0.5 + _PatternTex_ST.zw;
        PatternUV *= _PatternTex_ST.xy;

        fixed4 PatternCol = tex2D(_PatternTex, PatternUV) * _PatternColor;

        // Apply alpha masking from base texture
        float alphaMask = tex2D(_BaseTex, BaseUV).a;
        PatternCol.a *= alphaMask;

        col = lerp(col, float4(PatternCol.rgb, 1), PatternCol.a);
    }

    // Shadow (preserves its own proportion)
    if (_ShadowTex_TexelSize.z > 1)
    {
        float2 shadowSize = float2(1.0 / _ShadowTex_TexelSize.x, 1.0 / _ShadowTex_TexelSize.y);
        float2 scale = MainSize / shadowSize;
        float2 shadowUV = (i.uv - 0.5) * scale + 0.5 + _ShadowTex_ST.zw;
        shadowUV *= _ShadowTex_ST.xy;

        fixed4 shadowCol = tex2D(_ShadowTex, shadowUV) * _ShadowColor;
        col = lerp(col, float4(shadowCol.rgb, 1), shadowCol.a);
    }

    // Highlight (preserves its own proportion)
    if (_Highlight_TexelSize.z > 1)
    {
        float2 highlightSize = float2(1.0 / _Highlight_TexelSize.x, 1.0 / _Highlight_TexelSize.y);
        float2 scale = MainSize / highlightSize;
        float2 highlightUV = (i.uv - 0.5) * scale + 0.5 + _Highlight_ST.zw;
        highlightUV *= _Highlight_ST.xy;

        fixed4 highlightCol = tex2D(_Highlight, highlightUV) * _HighlightColor;
        col = lerp(col, float4(highlightCol.rgb, 1), highlightCol.a);
    }

    return col;
}
            ENDCG
        }
    }
}
