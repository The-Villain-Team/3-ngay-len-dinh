// UI shader for the live blurred backdrop behind the Investigate portrait panel (InvestigateVideoView, user 2026-12-11): each layer of
// the panel is drawn again, larger, with a soft 2-ring blur whose radius is in screen pixels. With _Key = 1 the flat green (#00FF00) of the character video is keyed out
// per sample first, so the blurred character keeps soft transparent edges. Same UI plumbing as SH_ChromaKeyUI (RectMask2D clipping,
// stencil, canvas group alpha).
Shader "CongQuaExpress/UI/Blur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _BlurRadius ("Blur radius (screen pixels)", Range(0, 64)) = 8
        _Key ("Key out flat green (0/1)", Float) = 0
        _KeyThreshold ("Key threshold", Range(0, 1)) = 0.18
        _KeySoftness ("Key softness", Range(0.001, 1)) = 0.22

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;
            float _BlurRadius;
            float _Key;
            float _KeyThreshold;
            float _KeySoftness;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            // One sample, keyed if asked, premultiplied so transparent texels do not darken the average.
            half4 Tap(float2 uv)
            {
                half4 c = tex2D(_MainTex, uv) + _TextureSampleAdd;
                if (_Key > 0.5)
                {
                    half other = max(c.r, c.b);
                    half dominance = c.g - other;
                    c.a *= 1.0 - smoothstep(_KeyThreshold, _KeyThreshold + _KeySoftness, dominance);
                    c.g = lerp(c.g, min(c.g, other), saturate(dominance * 4.0));
                }

                return half4(c.rgb * c.a, c.a);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Radius in SCREEN pixels whatever the texture size or the layer scale: uv change per pixel from the derivatives.
                float2 r = float2(length(ddx(i.texcoord)), length(ddy(i.texcoord))) * _BlurRadius;
                half4 sum = Tap(i.texcoord) * 2.0;
                // Inner ring (6 taps at half radius) + outer ring (8 taps at full radius), weighted toward the centre.
                [unroll] for (int k = 0; k < 6; k++)
                {
                    float a = k * 1.0471976;
                    sum += Tap(i.texcoord + float2(cos(a), sin(a)) * r * 0.5) * 1.5;
                }

                [unroll] for (int k2 = 0; k2 < 8; k2++)
                {
                    float a2 = k2 * 0.7853982 + 0.3926991;
                    sum += Tap(i.texcoord + float2(cos(a2), sin(a2)) * r);
                }

                sum /= (2.0 + 6.0 * 1.5 + 8.0);
                half4 c = half4(sum.rgb / max(sum.a, 1e-4), sum.a);
                c *= i.color;

                #ifdef UNITY_UI_CLIP_RECT
                c.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(c.a - 0.001);
                #endif

                return c;
            }
            ENDCG
        }
    }
}
