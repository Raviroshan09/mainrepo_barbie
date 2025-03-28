Shader "PB/FashionDesigner"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Texture", 2D) = "white" {}
        [NoScaleOffset] _PatternMask("Pattern Mask", 2D) = "white" {}
        _PatternTex("Pattern Texture", 2D) = "white" {}
        _PatternColor("Pattern Color", Color) = (1,1,1,1)
        _PatternReferenceSize("Pattern Reference Size", Float) = 250.0
    }
    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "Queue"="Transparent"
        }
        LOD 100
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog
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
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };
            sampler2D _MainTex;
            sampler2D _PatternTex;
            sampler2D _PatternMask;
            float _PatternTiling;
            float _PatternReferenceSize;
            float4 _PatternTex_ST;
            float4 _MainTex_TexelSize;
            float4 _PatternColor;
            float4 _MainTex_ST;
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                UNITY_TRANSFER_FOG(o, o.vertex);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= i.color;
                static const float2 uvScale = float2(_MainTex_TexelSize.z / _PatternReferenceSize, _MainTex_TexelSize.w / _PatternReferenceSize);
                float2 patternUV = i.uv * uvScale * _PatternTex_ST.xy + _PatternTex_ST.zw;
                fixed4 patternCol = tex2D(_PatternTex, patternUV);
                patternCol *= _PatternColor;
                float4 patternMaskCol = tex2D(_PatternMask, i.uv);
                if (all(patternMaskCol == float4(1, 1, 1, 1)))
                    patternMaskCol = tex2D(_MainTex, i.uv);
                patternCol *= patternMaskCol;
                col = lerp(col, patternCol, patternCol.a);
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}