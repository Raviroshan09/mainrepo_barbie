Shader "PB/SimplePatternOverlay"
{

Properties
{
[NoScaleOffset] _MainTex("Base Sprite (PSB)", 2D) = "white" {}
[NoScaleOffset] _OverlayTex("Overlay Sprite (PNG)", 2D) = "white" {}
_OverlayOffset("Overlay Offset (X, Y)", Vector) = (0, 0, 0, 0)
_BaseOpacity("Base Opacity", Range(0, 1)) = 1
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
float4 _MainTex_TexelSize;
float4 _OverlayTex_TexelSize;
float4 _OverlayOffset;
float _BaseOpacity;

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
// Sample base color
fixed4 baseCol = tex2D(_MainTex, i.uv) * i.color;
float baseAlpha = baseCol.a; // Save unmodified alpha for masking


// When base opacity is 0, only show overlay (masked by base shape)
if (_BaseOpacity <= 0.001)
{
// Calculate overlay UV scaling
float2 baseSize = float2(1.0 / _MainTex_TexelSize.x, 1.0 / _MainTex_TexelSize.y);
float2 overlaySize = float2(1.0 / _OverlayTex_TexelSize.x, 1.0 / _OverlayTex_TexelSize.y);
float2 scale = baseSize / overlaySize;

float2 overlayUV = (i.uv - 0.5) * scale + 0.5 + _OverlayOffset.xy;
fixed4 overlayCol = tex2D(_OverlayTex, overlayUV);

// Mask overlay with base alpha but don't blend with base color
overlayCol.a *= baseAlpha;
return overlayCol;
}

// Apply base opacity to base color
fixed4 finalBaseCol = fixed4(baseCol.rgb, baseCol.a * _BaseOpacity);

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

// Mask overlay using original base alpha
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
