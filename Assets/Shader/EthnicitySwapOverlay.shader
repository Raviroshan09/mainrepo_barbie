Shader "PB/EthnicitySwapOverlay"
{

Properties
{
[NoScaleOffset] _MainTex("Base Sprite (PSB)", 2D) = "white" {}
[NoScaleOffset] _OverlayTex("Overlay Texture", 2D) = "white" {}
_OverlayOffset("Overlay Offset (X, Y)", Vector) = (0, 0, 0, 0)
_BaseOpacity("Base Opacity", Range(0, 1)) = 1

// New Ultimate Mask property
[NoScaleOffset]_UltimateMask("Ultimate Mask", 2D) = "white" {}
_UltimateMask_ST("Ultimate Mask Tiling & Offset", Vector) = (1,1,0,0)
_MaskOpacity("Mask Opacity", Range(0, 1)) = 0

}

SubShader
{
Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
LOD 100

Pass
{
Blend SrcAlpha OneMinusSrcAlpha
Cull Off
ZWrite Off

CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

sampler2D _MainTex;
sampler2D _OverlayTex;
sampler2D _UltimateMask; // New ultimate mask sampler
float4 _MainTex_TexelSize;
float4 _OverlayTex_TexelSize;
float4 _UltimateMask_TexelSize; // New ultimate mask texel size
float4 _OverlayOffset;
float4 _UltimateMask_ST; // New ultimate mask tiling & offset
float _BaseOpacity;
float _MaskOpacity;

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
// Calculate ultimate mask early (if assigned)
float ultimateMask = 1.0;
if (_UltimateMask_TexelSize.z > 1 && _MaskOpacity > 0) // Check if texture is assigned
{
float2 baseSize = float2(1.0 / _MainTex_TexelSize.x, 1.0 / _MainTex_TexelSize.y);
float2 ultimateMaskSize = float2(1.0 / _UltimateMask_TexelSize.x, 1.0 / _UltimateMask_TexelSize.y);
float2 scale = baseSize / ultimateMaskSize;
float2 ultimateMaskUV = (i.uv - 0.5) * scale + 0.5 + _UltimateMask_ST.zw;
ultimateMaskUV *= _UltimateMask_ST.xy;

// Use the grayscale value as mask (white = visible, black/transparent = hidden)
fixed4 maskCol = tex2D(_UltimateMask, ultimateMaskUV);
// Use the maximum of RGB channels or alpha as mask
ultimateMask = max(max(maskCol.r, maskCol.g), max(maskCol.b, maskCol.a));
}

// If ultimate mask is assigned and this area should be hidden, return transparent
if (_UltimateMask_TexelSize.z > 1 && ultimateMask < 0.01)
{
return float4(0, 0, 0, 0); // Completely transparent
}

// Sample base color
fixed4 baseCol = tex2D(_MainTex, i.uv) * i.color;
float baseAlpha = baseCol.a; // Save unmodified alpha for masking

// Apply ultimate mask to base alpha
baseAlpha *= ultimateMask;

// When base opacity is 0, only show overlay (masked by base shape)
if (_BaseOpacity <= 0.001)
{
// Calculate overlay UV scaling
float2 baseSize = float2(1.0 / _MainTex_TexelSize.x, 1.0 / _MainTex_TexelSize.y);
float2 overlaySize = float2(1.0 / _OverlayTex_TexelSize.x, 1.0 / _OverlayTex_TexelSize.y);
float2 scale = baseSize / overlaySize;

float2 overlayUV = (i.uv - 0.5) * scale + 0.5 + _OverlayOffset.xy;
fixed4 overlayCol = tex2D(_OverlayTex, overlayUV);

// Mask overlay with base alpha (which now includes ultimate mask)
overlayCol.a *= baseAlpha;
return overlayCol;
}

// Apply base opacity to base color
fixed4 finalBaseCol = fixed4(baseCol.rgb, baseCol.a * _BaseOpacity * ultimateMask);

// Check if we have valid overlay texture dimensions (not a default white texture)
bool hasOverlay = _OverlayTex_TexelSize.x > 0 && _OverlayTex_TexelSize.y > 0;

// If no overlay or overlay texel size is invalid, just return the base
if (!hasOverlay || _OverlayTex_TexelSize.x == 0 || _OverlayTex_TexelSize.y == 0)
{
return finalBaseCol;
}

// Calculate overlay UV scaling
float2 baseSize = float2(1.0 / _MainTex_TexelSize.x, 1.0 / _MainTex_TexelSize.y);
float2 overlaySize = float2(1.0 / _OverlayTex_TexelSize.x, 1.0 / _OverlayTex_TexelSize.y);
float2 scale = baseSize / overlaySize;

float2 overlayUV = (i.uv - 0.5) * scale + 0.5 + _OverlayOffset.xy;
fixed4 overlayCol = tex2D(_OverlayTex, overlayUV);

// Check if overlay has meaningful content (not just white/default)
// If overlay alpha is very low or if it's pure white, treat as no overlay
if (overlayCol.a < 0.001 || (overlayCol.r > 0.99 && overlayCol.g > 0.99 && overlayCol.b > 0.99))
{
return finalBaseCol;
}

// Mask overlay using base alpha (which now includes ultimate mask)
overlayCol.a *= baseAlpha;

// Blend overlay on top of the opacity-adjusted base
fixed3 finalRGB = lerp(finalBaseCol.rgb, overlayCol.rgb, overlayCol.a);
float finalAlpha = max(finalBaseCol.a, overlayCol.a);

return fixed4(finalRGB, finalAlpha);
}
ENDCG
}
}
}