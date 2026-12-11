// UI shader for the Investigate spot highlight (InvestigateVideoView; DL-568, user 2026-12-11).
// The texture is the overview video itself; the RawImage's uvRect points at the spot's cell in the atlas packed under the picture.
// One grey value v per texel: outside the item v = 0.5 * glow, inside v = 0.5 + 0.5 * item mask, so
//   glow = 1 - |2v - 1| and item mask = saturate(2v - 1).
// _Mode 0 (glow image, screen blend): a warm glow like the window sunlight with a cream core on the line hugging the item; the image
//   colour's alpha is the strength (0 = hidden).
// _Mode 1 (fill image, premultiplied alpha blend): while the spot is held, the item's inside fills with _FillColor from left to right up to
//   _Fill (0..1) across _FillRange (texture u). InvestigateVideoView sets the mode and blend per image.
// Same UI plumbing as SH_ChromaKeyUI (RectMask2D clipping, stencil masking).
Shader "CongQuaExpress/UI/SpotGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "black" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _GlowColor ("Glow colour", Color) = (1, 0.77, 0.43, 1)
        _CoreColor ("Line core colour", Color) = (1, 0.97, 0.9, 1)
        _CoreStart ("Line core starts at", Range(0, 1)) = 0.75
        _CoreStrength ("Line core strength", Range(0, 2)) = 0.55
        _Gain ("Gain (alpha 0.75 = normal hover)", Range(0, 3)) = 1.33
        _Floor ("Black floor of the video", Range(0, 0.3)) = 0.04
        _Mode ("Mode (0 = glow, 1 = hold fill), set by code", Float) = 0
        _Fill ("Hold fill (0..1), set by code", Range(0, 1)) = 0
        _FillColor ("Hold fill colour, set by code", Color) = (1, 0.8, 0.2, 0.35)
        _FillRange ("Hold fill range in texture u (x = left, y = right), set by code", Vector) = (0, 1, 0, 0)
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src blend", Float) = 4 // OneMinusDstColor (screen)
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst blend", Float) = 1 // One

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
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
        Blend [_SrcBlend] [_DstBlend]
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
            fixed4 _Color;
            fixed4 _GlowColor;
            fixed4 _CoreColor;
            float _CoreStart;
            float _CoreStrength;
            float _Gain;
            float _Floor;
            float _Mode;
            float _Fill;
            fixed4 _FillColor;
            float4 _FillRange;
            float4 _ClipRect;
            float4 _MainTex_ST;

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

            fixed4 frag(v2f i) : SV_Target
            {
                float v = tex2D(_MainTex, i.texcoord).g;
                #ifndef UNITY_COLORSPACE_GAMMA
                v = LinearToGammaSpaceExact(v); // the atlas was baked in sRGB values
                #endif
                float clipA = 1.0;
                #ifdef UNITY_UI_CLIP_RECT
                clipA = UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                if (_Mode > 0.5)
                {
                    // Hold fill: the item's inside, from the left edge of the range to the progress (anti-aliased edge).
                    float inside = saturate(2.0 * v - 1.0);
                    float edge = lerp(_FillRange.x, _FillRange.y, _Fill);
                    float aa = max(fwidth(i.texcoord.x), 1e-5);
                    float swept = _Fill > 0.0 ? saturate((edge - i.texcoord.x) / aa + 0.5) : 0.0;
                    float a = inside * swept * _FillColor.a * clipA;
                    return fixed4(_FillColor.rgb * a, a);
                }

                float g = saturate((1.0 - abs(2.0 * v - 1.0) - _Floor) / (1.0 - _Floor));
                float k = i.color.a * _Gain;
                float core = saturate((g - _CoreStart) / max(0.001, 1.0 - _CoreStart));
                float3 c = saturate(_GlowColor.rgb * g * k + _CoreColor.rgb * core * core * _CoreStrength * k);
                #ifndef UNITY_COLORSPACE_GAMMA
                c = GammaToLinearSpace(c);
                #endif
                return fixed4(c * clipA, 1);
            }
            ENDCG
        }
    }
}
