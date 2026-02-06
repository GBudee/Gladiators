Shader "Custom/Sprite"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        [Toggle(_USE_MSAA)] _USE_MSAA ("Use MSAA", Float) = 0.0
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
            #pragma shader_feature _USE_MSAA
            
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
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            float4 sample_msaa(sampler2D tex, float2 uv)
            {
                // Try msaa sampling, supersampling inside the active pixel
                float2 dx = ddx(uv);
                float2 dy = ddy(uv);
                float2 uvOffsets = float2(0.125, 0.375);
                float2 uv0 = uv + uvOffsets.x * dx + uvOffsets.y * dy;
                float2 uv1 = uv - uvOffsets.x * dx - uvOffsets.y * dy;
                float2 uv2 = uv + uvOffsets.x * dx - uvOffsets.y * dy;
                float2 uv3 = uv - uvOffsets.x * dx + uvOffsets.y * dy;
                
                float4 sum = 0;
                sum += tex2D(tex, uv0);
                sum += tex2D(tex, uv1);
                sum += tex2D(tex, uv2);
                sum += tex2D(tex, uv3);
                sum *= 0.25;
                return sum;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = i.color;
#if _USE_MSAA
                col.a *= sample_msaa(_MainTex, i.uv).a;
#else
                col.a *= tex2D(_MainTex, i.uv).a;
#endif
                return col;
            }
            ENDCG
        }
    }
}
