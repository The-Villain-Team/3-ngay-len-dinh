Shader "CongQuaExpress/OutsideWeather"
{
    Properties
    {
        [PerRendererData] _MainTex ("Panorama", 2D) = "white" {}
        _Day ("Day", Float) = 2
        // Investigate uses the same pass through a masked RawImage.
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            sampler2D _MainTex;
            float _Day;
            float4 _ClipRect;

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 localPos : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.localPos = v.vertex.xy;
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }

            // Shear first, then scroll down the slanted columns. Wrap the seed at the tile edge.
            float Rain(float2 uv, float2 footprint, float columns, float speed, float tilt)
            {
                float2 p = float2(uv.x - tilt * uv.y, uv.y + _Time.y * speed);
                p *= float2(columns, columns * 0.085);
                float column = floor(p.x);
                column -= columns * floor(column / columns);
                p.y += frac(column * 0.618034);
                float2 cell = float2(column, floor(p.y));
                float3 h = frac(cell.xyx * float3(0.1031, 0.1030, 0.0973));
                h += dot(h, h.yzx + 33.33);
                float2 seed = frac((h.xx + h.yz) * h.zy);
                float2 d = abs(frac(p) - 0.5 - (seed - 0.5) * float2(0.75, 0.46));
                float w = max(0.04, (footprint.x + tilt * footprint.y) * columns * 0.6);
                return (1 - smoothstep(0, w, d.x)) * (1 - smoothstep(0, 0.24, d.y)) * seed.y;
            }

            float3 GoldenHour(float3 c, float2 uv, float luma)
            {
                // Map the painted blue sky and pale cloud tops separately, preserving the brushwork.
                float dawn = step(3.5, _Day);
                float3 high = lerp(float3(0.38,0.34,0.68), float3(0.35,0.42,0.78), dawn);
                float3 horizon = lerp(float3(1,0.67,0.39), float3(1,0.80,0.82), dawn);
                float3 cloud = lerp(float3(1,0.84,0.62), float3(1,0.94,0.90), dawn);
                float3 sky = lerp(horizon, high, smoothstep(0.49, 1, uv.y));
                sky = lerp(sky, cloud, smoothstep(0.74, 0.98, c.r));
                float3 shade = lerp(float3(0.22,0.16,0.40), float3(0.23,0.26,0.49), dawn);
                float3 city = lerp(shade, horizon, smoothstep(0.35, 0.88, luma));
                city = lerp(city, c, 0.30);
                float skyMask = smoothstep(0.49, 0.61, uv.y) * smoothstep(0.58, 0.75, luma);
                float3 scene = lerp(city, sky + (luma - 0.78) * 0.32, skyMask);
                // Broad periodic bands of light and broken reflections on the water.
                float glow = pow(0.5 + 0.5 * cos(6.283185 * (uv.x - 0.32)), 5);
                float haze = saturate(1 - abs(uv.y - 0.55) * 4.4);
                float ripples = smoothstep(0.56, 0.72, luma + 0.03 * sin(uv.y * 260 + _Time.y * 1.6));
                float water = (1 - smoothstep(0.115, 0.15, uv.y)) * ripples;
                scene += glow * (0.18 * haze + 0.42 * water) * cloud;
                return lerp(scene, cloud * luma, smoothstep(0.82, 0.98, c.r) * (1 - skyMask));
            }

            float3 Weather(float3 c, float2 uv)
            {
                float luma = dot(c, float3(0.28, 0.57, 0.15));
                float2 footprint = fwidth(uv);
                float3 result = c;
                if (_Day < 2.5)
                {
                    float3 mist = lerp(float3(0.15,0.26,0.41), float3(0.80,0.86,0.93), luma);
                    float3 wet = lerp(c * float3(0.66,0.78,0.86), mist, 0.58);
                    wet *= 1 - 0.27 * smoothstep(0.46, 1, uv.y);
                    float streaks = 0.42 * Rain(uv, footprint, 92, 0.84, 0.16)
                                  + 0.24 * Rain(uv, footprint, 147, 0.53, 0.12);
                    result = lerp(wet, float3(0.91,0.96,1), streaks);
                }
                else result = GoldenHour(c, uv, luma);
                return result;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 tex = tex2D(_MainTex, i.uv);
                #ifndef UNITY_COLORSPACE_GAMMA
                    tex.rgb = LinearToGammaSpace(tex.rgb);
                #endif
                tex.rgb = saturate(Weather(tex.rgb, i.uv));
                #ifndef UNITY_COLORSPACE_GAMMA
                    tex.rgb = GammaToLinearSpace(tex.rgb);
                #endif
                tex *= i.color;
                #ifdef UNITY_UI_CLIP_RECT
                    tex.a *= UnityGet2DClipping(i.localPos, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(tex.a - 0.001);
                #endif
                return tex;
            }
            ENDCG
        }
    }
}
