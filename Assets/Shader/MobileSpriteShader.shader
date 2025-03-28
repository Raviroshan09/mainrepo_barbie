Shader "Custom/MobileSpriteShader"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {} // Base sprite
        _OverlayTex ("Overlay Texture", 2D) = "black" {} // Pattern texture
        _OverlayColor ("Overlay Color", Color) = (1,1,1,1) // Tint for overlay
        _OverlayTiling ("Overlay Tiling", Range(0.1, 5)) = 1 // Control tiling scale
        _MaskTex ("Edge Mask (Optional)", 2D) = "white" {} // Edge fade mask
        _MaskStrength ("Mask Strength", Range(0,1)) = 1 // Control mask strength
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _OverlayTex;
            sampler2D _MaskTex;

            float4 _OverlayColor;
            float _OverlayTiling;
            float _MaskStrength;

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1; // Get world position
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float2 overlayUV : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                // Convert object-space vertex to world-space
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;

                // Use world-space XY for the overlay texture mapping
                o.overlayUV = worldPos.xy * _OverlayTiling;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Sample main texture
                fixed4 mainColor = tex2D(_MainTex, i.uv);

                // Sample overlay texture using world-space UVs
                fixed4 overlayColor = tex2D(_OverlayTex, i.overlayUV) * _OverlayColor;

                // Sample edge mask
                fixed4 maskColor = tex2D(_MaskTex, i.uv);
                float maskFactor = lerp(1, maskColor.r, _MaskStrength);

                // Blend overlay with main texture
                fixed4 finalColor = mainColor;
                finalColor.rgb = lerp(mainColor.rgb, overlayColor.rgb, overlayColor.a);
                finalColor.a *= maskFactor; // Apply mask fade

                return finalColor;
            }
            ENDCG
        }
    }
}
