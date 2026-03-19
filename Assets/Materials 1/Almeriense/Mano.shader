Shader "Custom/CapsuleHandShader"
{
    Properties
    {
        _SkinColor ("Color Carne", Color) = (1,0.75,0.6,1)

        _StripeColorA ("Color Raya A", Color) = (0.0,0.3,0.8,1)
        _StripeColorB ("Color Raya B", Color) = (1,1,1,1)

        _TipStart ("Inicio Punta", Range(0,1)) = 0.75
        _StripeWidth ("Ancho Rayas", Float) = 0.1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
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

            float4 _SkinColor;
            float4 _StripeColorA;
            float4 _StripeColorB;

            float _TipStart;
            float _StripeWidth;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // ----- ZONA PUNTA -----
                if(i.uv.y > _TipStart)
                {
                    return _SkinColor;
                }

                // ----- ZONA CUERPO CON RAYAS -----
                float stripes = step(0.5, frac(i.uv.x / _StripeWidth));
                return lerp(_StripeColorA, _StripeColorB, stripes);
            }
            ENDCG
        }
    }
}
