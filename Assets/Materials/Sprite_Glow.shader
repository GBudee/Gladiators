Shader "Custom/Sprite_Glow"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Radius ("Radius", Int) = 2
        _AtlasCoords ("Sprite Rect in Atlas", Vector) = (0,0,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" }
        LOD 100
        ZTest Off ZWrite Off
        Blend SrcAlpha One
        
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
                float4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            // Uniforms
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            float4 _AtlasCoords;
            int _Radius;

            // Atlas helpers
            float2 to_local_uv(float2 uv, float4 texelSize, float4 atlasCoords)
            {
                
                return (uv * texelSize.zw - atlasCoords.xy) / atlasCoords.zw;
            }

            float2 to_atlas_uv(float2 uv, float4 texelSize, float4 atlasCoords)
            {
                return (uv * atlasCoords.zw + atlasCoords.xy) * texelSize.xy;
            }

            // Gaussian blur
            float gaussian(float2 i) {
                const float pi = 3.14159265f;
                float sigma = float(_Radius) * 0.5;
                return 1.0 / (2.0 * pi * sigma * sigma) * exp(-(i.x * i.x + i.y * i.y) / (2.0 * sigma * sigma));
            }
            
            float blur(sampler2D tex, float2 uv, float4 texelSize, float4 atlasCoords) {
                float result = 0.0f;
                float accum = 0.0f;
                
                for (int x = -_Radius; x <= _Radius; ++x) {
                    for (int y = -_Radius; y <= _Radius; ++y) {
                        const float2 offset = float2(x, y);
                        const float weight = gaussian(offset);
                        float2 sampleUV = uv + texelSize.xy * offset;
                        float2 localUV = to_local_uv(sampleUV, texelSize, atlasCoords);
                        if (localUV.x >= 0.f && localUV.x <= 1.f && localUV.y >= 0.f && localUV.y <= 1.f)
                            result += tex2D(tex, sampleUV).a * weight;
                        accum += weight;
                    }
                }
                
                return result / accum;
            }

            // Grow uvs (w/ atlas helpers) to give room for blur
            v2f vert (appdata v)
            {
                v2f o;
                float2 uvGrow = (_AtlasCoords.zw + float(_Radius * 2)) / _AtlasCoords.zw;
                v.vertex.xy *= uvGrow;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                float2 localUV = to_local_uv(o.uv, _MainTex_TexelSize, _AtlasCoords);
                localUV *= uvGrow;
                localUV -= _Radius / _AtlasCoords.zw;
                o.uv = to_atlas_uv(localUV, _MainTex_TexelSize, _AtlasCoords);
                o.color = v.color;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = i.color;
                col.a *= blur(_MainTex, i.uv, _MainTex_TexelSize, _AtlasCoords);
                return col;
            }
            ENDCG
        }
    }
}
