Shader "Custom/Pit"
{
    Properties
    {
        _CenterColor ("Center Color", Color) = (0, 0, 0, 1)
        _EdgeColor ("Edge Color", Color) = (0.2, 0.15, 0.1, 1)
        _Depth ("Depth", Range(0, 1)) = 0.8
        _PitRadius ("Pit Radius", Range(0, 1)) = 0.45
        _EdgeSoftness ("Edge Softness", Range(0, 0.3)) = 0.1
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float4 _CenterColor;
            float4 _EdgeColor;
            float _Depth;
            float _PitRadius;
            float _EdgeSoftness;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // UVを中心を原点にした座標に変換
                float2 centered = i.uv * 2.0 - 1.0;
                
                // 中心からの距離を計算
                float distance = length(centered);
                
                // 円形のマスク（穴の外側は透明に近い）
                float circleMask = smoothstep(_PitRadius + _EdgeSoftness, _PitRadius, distance);
                
                // 穴の深さのグラデーション（中心が最も暗い）
                float depthGradient = smoothstep(0.0, _PitRadius, distance);
                
                // 色の補間（中心は真っ黒、端は土色）
                fixed4 color = lerp(_CenterColor, _EdgeColor, depthGradient);
                
                // 深さによる暗さの調整（より立体的に）
                float darkening = 1.0 - (_Depth * (1.0 - depthGradient * depthGradient));
                color.rgb *= darkening;
                
                // 円の外側は地面の色に溶け込ませる
                if (distance > _PitRadius + _EdgeSoftness)
                {
                    // 完全に地面の色（薄茶色）
                    color = fixed4(0.4, 0.35, 0.3, 1.0);
                }
                else if (distance > _PitRadius)
                {
                    // 穴の縁のグラデーション
                    float edgeFade = (distance - _PitRadius) / _EdgeSoftness;
                    fixed4 groundColor = fixed4(0.4, 0.35, 0.3, 1.0);
                    color = lerp(color, groundColor, edgeFade);
                }
                
                return color;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
