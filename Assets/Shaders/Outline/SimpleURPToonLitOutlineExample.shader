Shader "Custom/URP/OutlineOnlyTransparent"
{
    Properties
    {
        _OutlineWidth      ("Outline Width (world units)", Float)               = 0.05
        _OutlineColor      ("Outline Color",                Color)              = (0,0,0,1)

        _EdgeThickness     ("Edge Thickness (0-1)",         Range(0,1))         = 0.30   // how far the rim extends
        _EdgeSoftness      ("Edge Softness  (0-1)",         Range(0,1))         = 0.10   // anti-alias

        _OutlineFadeStart  ("Fade Start Dist.",             Float)              = 5      // optional distance fade
        _OutlineFadeEnd    ("Fade End   Dist.",             Float)              = 10
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline"
               "RenderType"   ="Transparent"
               "Queue"        ="Transparent" }

        Pass
        {
            Name  "OutlineOnly"
            Tags { "LightMode"="SRPDefaultUnlit" }

            Cull   Front                        // draw back-faces
            ZWrite Off                          // keep depth buffer clean
            ColorMask RGB
            Blend  SrcAlpha OneMinusSrcAlpha    // true transparency

            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment Frag

            //------------------------------------------------------------------
            // includes
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NiloZOffset.hlsl"
            #include "NiloOutlineUtil.hlsl"

            //------------------------------------------------------------------
            // uniforms
            float   _OutlineWidth;
            float4  _OutlineColor;

            float   _EdgeThickness;   // rim width  (0 = hairline, 1 = half-sphere)
            float   _EdgeSoftness;    // anti-alias falloff

            float   _OutlineFadeStart;
            float   _OutlineFadeEnd;

            //------------------------------------------------------------------
            // structs
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS  : SV_POSITION;
                float3 worldPos    : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
            };

            //------------------------------------------------------------------
            // vertex: push back-faces outwards
            Varyings Vert (Attributes IN)
            {
                Varyings OUT;

                float3 worldPos    = TransformObjectToWorld(IN.positionOS.xyz);
                float3 worldNormal = TransformObjectToWorldNormal(IN.normalOS);

                worldPos = OffsetVertex(worldPos, worldNormal, _OutlineWidth);

                OUT.positionCS  = TransformWorldToHClip(worldPos);
                OUT.worldPos    = worldPos;
                OUT.worldNormal = worldNormal;
                return OUT;
            }

            //------------------------------------------------------------------
            // fragment: keep only pixels at the silhouette
            half4 Frag (Varyings IN) : SV_Target
            {
                // -- 1) silhouette mask (view-angle test) ----------------------
                float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
                float   ndotv  = abs(dot(IN.worldNormal, viewDir));     // 1 on front/back, 0 on perfect rim
                float   edge   = 1.0 - smoothstep(_EdgeThickness,
                                                  _EdgeThickness + _EdgeSoftness,
                                                  ndotv);               // 1 on rim, 0 in interior

                // -- 2) optional distance fade -------------------------------
                float   fade = ComputeOutlineFade(IN.worldPos,
                                                  IN.worldNormal,
                                                  _OutlineFadeStart,
                                                  _OutlineFadeEnd);

                float alpha = _OutlineColor.a * edge * fade;

                // kill fully transparent fragments so only the outline survives
                clip(alpha - 0.001);

                return half4(_OutlineColor.rgb, alpha);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
