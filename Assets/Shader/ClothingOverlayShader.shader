Shader "PB/ClothingOverlayShader"
{
    Properties
    {
    [NoScaleOffset] _MainTex ("Main Texture", 2D) = "white" {}
    
    //This is psb file resolution, checked in finder
    //Curvy frock 1125.4.   1903
    _ReferenceResolution("Reference Resolution", Vector) = (2062.782, 4095.855, 0, 0)
    
    [NoScaleOffset] _Highlight("Highlight", 2D) = "white" {}
    _HighlightColor("Highlight Color", Color) = (1,1,1,1)
    _Highlight_ST("Highlight Tiling & Offset", Vector) = (1,1,0,0)
    
    [NoScaleOffset] _ShadowTex("Shadow", 2D) = "white" {}
    _ShadowColor("Shadow Color", Color) = (1,1,1,1)
    _ShadowTex_ST("Shadow Tiling & Offset", Vector) = (1,1,0,0)
    
    [NoScaleOffset] _PatternTex("Pattern", 2D) = "white" {}
    _PatternColor("Pattern Color", Color) = (1,1,1,1)
    _PatternTex_ST("Pattern Tiling & Offset", Vector) = (1,1,0,0)

    [NoScaleOffset]_BasePattern("Base Pattern", 2D) = "white" {}
    _BasePatternColor("Base Pattern Color", Color) = (1,1,1,1)
    _BasePatternTex_ST("Base Tiling & Offset", Vector) = (1,1,0,0)

    [NoScaleOffset]_BaseTex("Base Texture", 2D) = "white" {}
    _BaseColor("Base Color", Color) = (1,1,1,1)
    _BaseTex_ST("Base Tiling & Offset", Vector) = (1,1,0,0)
    
    // New Ultimate Mask property
    [NoScaleOffset]_UltimateMask("Ultimate Mask", 2D) = "white" {}
    _UltimateMask_ST("Ultimate Mask Tiling & Offset", Vector) = (1,1,0,0)
    }
    
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
    
    LOD 100
    
    Pass
    {
    Tags { "Queue"="Transparent" "RenderType"="Transparent" }
    Blend One OneMinusSrcAlpha
    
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
    sampler2D _BasePattern;
    sampler2D _UltimateMask; // New ultimate mask sampler
    
    float4 _MainTex_ST;
    float4 _MainTex_TexelSize;
    float4 _BaseTex_TexelSize;
    float4 _ShadowTex_TexelSize;
    float4 _Highlight_TexelSize;
    float4 _PatternTex_TexelSize;
    float4 _BasePattern_TexelSize;
    float4 _UltimateMask_TexelSize; // New ultimate mask texel size
    
    float4 _BaseColor;
    float4 _HighlightColor;
    float4 _ShadowColor;
    float4 _PatternColor;
    float4 _BasePatternColor;
    
    float4 _BaseTex_ST;
    float4 _Highlight_ST;
    float4 _ShadowTex_ST;
    float4 _PatternTex_ST;
    float4 _BasePatternTex_ST;
    float4 _UltimateMask_ST; // New ultimate mask tiling & offset
    
    float4 _ReferenceResolution;
    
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
        float2 RefSize = _ReferenceResolution.xy;
        float2 BaseUV;
        fixed4 col = float4(0, 0, 0, 0);
    
        float alphaMask = tex2D(_MainTex, i.uv).a;
        
        // Calculate ultimate mask early (if assigned)
        float ultimateMask = 1.0;
        if (_UltimateMask_TexelSize.z > 1) // Check if texture is assigned
        {
            float2 ultimateMaskSize = float2(1.0 / _UltimateMask_TexelSize.x, 1.0 / _UltimateMask_TexelSize.y);
            float2 scale = RefSize / ultimateMaskSize;
            float2 ultimateMaskUV = (i.uv - 0.5) * scale + 0.5 + _UltimateMask_ST.zw;
            ultimateMaskUV *= _UltimateMask_ST.xy;
            
            // Use the alpha channel of the ultimate mask (white cutout with transparency)
            ultimateMask = tex2D(_UltimateMask, ultimateMaskUV).a;
        }
        
        // Apply ultimate mask to the main alpha mask
        alphaMask *= ultimateMask;

        fixed4 BaseCol;
        // Base (preserves its own proportion relative to reference resolution)
        if (_BaseTex_TexelSize.z > 1)
        {
            float2 BaseSize = float2(1.0 / _BaseTex_TexelSize.x, 1.0 / _BaseTex_TexelSize.y);
            float2 scale = RefSize / BaseSize;
            BaseUV = (i.uv - 0.5) * scale + 0.5 + _BaseTex_ST.zw;
            BaseUV *= _BaseTex_ST.xy;
    
            BaseCol = tex2D(_BaseTex, BaseUV) * _BaseColor;
            BaseCol.rgb *= BaseCol.a; // Premultiply before lerp
            col = lerp(col, BaseCol, BaseCol.a);
        }

        //Base Pattern (preserves its own proportion relative to reference resolution)
        if (_BasePattern_TexelSize.z > 1)
        {
            float2 BasePatternSize = float2(1.0 / _BasePattern_TexelSize.x, 1.0 / _BasePattern_TexelSize.y);
            float2 scale = RefSize / BasePatternSize;
            float2 BasePatternUV = (i.uv - 0.5) * scale + 0.5 + _BasePatternTex_ST.zw;
            BasePatternUV *= _BasePatternTex_ST.xy; 

            fixed4 BasePatternCol = tex2D(_BasePattern, BasePatternUV) * _BasePatternColor;
            BasePatternCol.a *= alphaMask ; 
            col = lerp(col, float4(BasePatternCol.rgb, 1), BasePatternCol.a);
        }
    
        // Pattern (preserves its own proportion relative to reference resolution)
        if (_PatternTex_TexelSize.z > 1)
        {
            float2 PatternSize = float2(1.0 / _PatternTex_TexelSize.x, 1.0 / _PatternTex_TexelSize.y);
            float2 scale = RefSize / PatternSize;
            float2 PatternUV = (i.uv - 0.5) * scale + 0.5 + _PatternTex_ST.zw;
            PatternUV *= _PatternTex_ST.xy;
    
            fixed4 PatternCol = tex2D(_PatternTex, PatternUV) * _PatternColor;
            float baseAlphaMask = tex2D(_BaseTex, BaseUV).a;
            PatternCol.a *= alphaMask * baseAlphaMask;
            col = lerp(col, float4(PatternCol.rgb, 1), PatternCol.a);
        }
    
        // Shadow
        if (_ShadowTex_TexelSize.z > 1)
        {
            float2 shadowSize = float2(1.0 / _ShadowTex_TexelSize.x, 1.0 / _ShadowTex_TexelSize.y);
            float2 scale = RefSize / shadowSize;
            float2 shadowUV = (i.uv - 0.5) * scale + 0.5 + _ShadowTex_ST.zw;
            shadowUV *= _ShadowTex_ST.xy;
    
            fixed4 shadowCol = tex2D(_ShadowTex, shadowUV) * _ShadowColor;
            shadowCol.a *= alphaMask;
            //col = lerp(col, float4(shadowCol.rgb, 1), shadowCol.a);
            col.rgb = lerp(col.rgb, col.rgb * shadowCol.rgb, shadowCol.a);
        }
    
        // Highlight
        if (_Highlight_TexelSize.z > 1)
        {
            float2 highlightSize = float2(1.0 / _Highlight_TexelSize.x, 1.0 / _Highlight_TexelSize.y);
            float2 scale = RefSize / highlightSize;
            float2 highlightUV = (i.uv - 0.5) * scale + 0.5 + _Highlight_ST.zw;
            highlightUV *= _Highlight_ST.xy;
    
            fixed4 highlightCol = tex2D(_Highlight, highlightUV) * _HighlightColor;
            highlightCol.a *= alphaMask;
            col = lerp(col, float4(highlightCol.rgb, 1), highlightCol.a);
        }
        
        // Apply final ultimate mask to the entire result
        // If no ultimate mask or mask value is 0, make it completely transparent
        if (_UltimateMask_TexelSize.z > 1 && ultimateMask < 0.01)
        {
            return float4(0, 0, 0, 0); // Completely transparent
        }
        
        col.a *= ultimateMask;
    
        // Final alpha should be alphaMask (which now includes ultimate mask)
        //col.a = alphaMask;
    
        return col;
    }
    
    ENDCG
    }
    }
}