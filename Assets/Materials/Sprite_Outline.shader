Shader "Custom/Sprite_Outline"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Radius ("Radius", Int) = 2
    }
    SubShader
    {
        Tags { "Queue"="Transparent" }
        LOD 100
        ZTest Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        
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
            half4 _OutlineColor;
            int _Radius;
            
            float outline(sampler2D tex, float2 uv, float4 texelSize) {
                float result = 0.0f;
                
                for (int x = -_Radius; x <= _Radius; ++x) {
                    for (int y = -_Radius; y <= _Radius; ++y) {
                        const float2 offset = float2(x, y);
                        const float2 sample_uv = uv + texelSize.xy * offset;
                        result += tex2D(tex, sample_uv).a;
                    }
                }
                
                return clamp(result, 0., 1.);
            }
            
            // Grow uvs (w/ atlas helpers)
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);
                if (col.a < 0.5f && outline(_MainTex, i.uv, _MainTex_TexelSize) > 0.5f)
                {
                    col = i.color;
                }
                else
                {
                    col = 0.0f;
                }
                return col;
            }
            ENDCG
        }
    }
}
