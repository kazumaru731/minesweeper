Shader "Custom/CircularFog"
{
    Properties
    {
        _PlayerPos ("Player Position", Vector) = (0, 0, 0, 0)
        _VisionRadius ("Vision Radius", Float) = 2.5
        _FadeWidth ("Fade Width", Float) = 1.2
        _FogColor ("Fog Color", Color) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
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
                float3 worldPos : TEXCOORD1;
            };

            float2 _PlayerPos;
            float _VisionRadius;
            float _FadeWidth;
            float4 _FogColor;
            
            // たいまつの位置を配列で保持（最大20個）
            int _TorchCount;
            float4 _TorchPositions[20];

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float CalculateAlphaForPosition(float2 pixelPos, float2 lightPos)
            {
                float distance = length(pixelPos - lightPos);
                float innerRadius = _VisionRadius - _FadeWidth;
                
                if (distance <= innerRadius)
                {
                    return 0.0;  // 完全に見える
                }
                else if (distance <= _VisionRadius)
                {
                    float fadeRatio = (distance - innerRadius) / _FadeWidth;
                    fadeRatio = fadeRatio * fadeRatio;  // スムーズな曲線
                    return fadeRatio;
                }
                else
                {
                    return 1.0;  // 完全な暗闇
                }
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 pixelPos = i.worldPos.xz;
                
                // プレイヤーからのアルファ値を計算
                float alpha = CalculateAlphaForPosition(pixelPos, _PlayerPos);
                
                // 各たいまつからのアルファ値を計算し、最小値を採用（最も明るい光源を使用）
                for (int j = 0; j < _TorchCount && j < 20; j++)
                {
                    float2 torchPos = _TorchPositions[j].xy;
                    float torchAlpha = CalculateAlphaForPosition(pixelPos, torchPos);
                    alpha = min(alpha, torchAlpha);  // より明るい方を採用
                }
                
                return float4(_FogColor.rgb, alpha);
            }
            ENDCG
        }
    }
    FallBack "Unlit/Transparent"
}
