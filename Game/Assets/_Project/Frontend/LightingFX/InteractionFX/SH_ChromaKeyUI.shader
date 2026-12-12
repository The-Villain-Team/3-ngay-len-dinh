// UI shader for the Investigate overview video (InvestigateVideoView): makes the flat green window glass (#00FF00) transparent so the
// game's outside view shows through, with a soft edge and green spill removal on the edges of the character and the window frames,
// plus a thin grey band where the video's compression tinted the outline next to the green (green fringe on dark hair).
// Based on the structure of Unity's UI/Default (RectMask2D clipping, stencil masking, canvas group alpha).
Shader "CongQuaExpress/UI/ChromaKey"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _KeyThreshold ("Key threshold (green dominance where keying starts)", Range(0, 1)) = 0.18
        _KeySoftness ("Key softness", Range(0.001, 1)) = 0.22
        _Despill ("Green spill removal", Range(0, 1)) = 1
        _EdgeNeutralize ("Edge band: grey out pixels next to the green (0 = off)", Range(0, 1)) = 1
        _EdgeThreshold ("Edge band: green dominance of a neighbour that counts as green", Range(0, 1)) = 0.08
        _EdgeSoftness ("Edge band softness", Range(0.001, 1)) = 0.17
        _EdgeNear ("Edge band inner radius (texels)", Range(0, 8)) = 1.5
        _EdgeFar ("Edge band outer radius (texels)", Range(0, 8)) = 3.5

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
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;
            float _KeyThreshold;
            float _KeySoftness;
            float _Despill;
            float _EdgeNeutralize;
            float _EdgeThreshold;
            float _EdgeSoftness;
            float _EdgeNear;
            float _EdgeFar;
            float4 _MainTex_TexelSize;

            half GreenAt(float2 uv)
            {
                half3 s = tex2D(_MainTex, uv).rgb;
                return smoothstep(_EdgeThreshold, _EdgeThreshold + _EdgeSoftness, s.g - max(s.r, s.b));
            }

            // 1 when green (keyed background or a green-blended gap between hair strands) lies within _EdgeNear..._EdgeFar texels.
            half EdgeBand(float2 uv)
            {
                float2 n = _MainTex_TexelSize.xy * _EdgeNear;
                float2 f = _MainTex_TexelSize.xy * _EdgeFar;
                const float d = 0.7071;
                half nearG = max(max(max(GreenAt(uv + float2(n.x, 0)), GreenAt(uv - float2(n.x, 0))),
                                     max(GreenAt(uv + float2(0, n.y)), GreenAt(uv - float2(0, n.y)))),
                                 max(max(GreenAt(uv + n * d), GreenAt(uv - n * d)),
                                     max(GreenAt(uv + float2(n.x, -n.y) * d), GreenAt(uv + float2(-n.x, n.y) * d))));
                half farG = max(max(max(GreenAt(uv + float2(f.x, 0)), GreenAt(uv - float2(f.x, 0))),
                                    max(GreenAt(uv + float2(0, f.y)), GreenAt(uv - float2(0, f.y)))),
                                max(max(GreenAt(uv + f * d), GreenAt(uv - f * d)),
                                    max(GreenAt(uv + float2(f.x, -f.y) * d), GreenAt(uv + float2(-f.x, f.y) * d))));
                return max(nearG, farG * 0.75);
            }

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
                half4 c = tex2D(_MainTex, i.texcoord) + _TextureSampleAdd;
                half other = max(c.r, c.b);
                half dominance = c.g - other;
                // 0 where the pixel is clearly green (window glass), 1 where it is not.
                half keep = 1.0 - smoothstep(_KeyThreshold, _KeyThreshold + _KeySoftness, dominance);
                // Remove the green cast left on edges (video compression blurs the green into neighbouring pixels).
                c.g = lerp(c.g, min(c.g, other), _Despill * saturate(dominance * 4.0));
                // Video compression also shifts the hue of the outline pixels next to the green (red drops, green rises), which the
                // despill above cannot fix on dark hair: grey that thin band out so it reads as the ink outline.
                if (_EdgeNeutralize > 0)
                {
                    half luma = dot(c.rgb, half3(0.299, 0.587, 0.114));
                    c.rgb = lerp(c.rgb, luma.xxx, _EdgeNeutralize * EdgeBand(i.texcoord));
                }
                c.a *= keep;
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
