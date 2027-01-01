Shader "JourneyOfDust/DayNightSkybox"
{
    Properties
    {
        _SkyTop ("Zenith", Color) = (0.18, 0.4, 0.78, 1)
        _SkyHorizon ("Horizon", Color) = (0.78, 0.86, 0.95, 1)
        _GroundColor ("Ground", Color) = (0.45, 0.36, 0.28, 1)
        _SunColor ("Sun Color", Color) = (1, 0.95, 0.82, 1)
        _SunDir ("Sun Direction", Vector) = (0, 1, 0, 0)
        _SunVisibility ("Sun Visibility", Range(0, 1)) = 1
        _MoonDir ("Moon Direction", Vector) = (0, -1, 0, 0)
        _MoonColor ("Moon Color", Color) = (0.86, 0.9, 1, 1)
        _MoonVisibility ("Moon Visibility", Range(0, 1)) = 0
        _Stars ("Night Stars", Range(0, 1)) = 0
        _SkyTexture ("Sky Photo", 2D) = "black" {}
        _SkyExposure ("Photo Exposure", Range(0, 4)) = 0.9
        _SkyPhotoBlend ("Photo Blend", Range(0, 1)) = 0
        _OvercastStrength ("Overcast Strength", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _SkyTop;
            fixed4 _SkyHorizon;
            fixed4 _GroundColor;
            fixed4 _SunColor;
            float4 _SunDir;
            float _SunVisibility;
            float4 _MoonDir;
            fixed4 _MoonColor;
            float _MoonVisibility;
            float _Stars;
            sampler2D _SkyTexture;
            float _SkyExposure;
            float _SkyPhotoBlend;
            float _OvercastStrength;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            float hash31(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 dir = normalize(i.dir);
                float h = saturate(dir.y);
                float3 sky = lerp(_SkyHorizon.rgb, _SkyTop.rgb, pow(h, 0.6));
                float haze = exp(-abs(dir.y) * 9.0);
                sky = lerp(sky, _SkyHorizon.rgb * 1.08, haze * 0.35);
                float3 ground = lerp(_SkyHorizon.rgb * 0.72, _GroundColor.rgb, saturate(-dir.y * 6.0));
                float3 col = dir.y >= 0.0 ? sky : ground;

                if (dir.y > 0.0 && _SkyPhotoBlend > 0.001)
                {
                    float2 photoUv = float2(
                        atan2(dir.z, dir.x) * 0.15915494 + 0.5,
                        1.0 - acos(clamp(dir.y, -1.0, 1.0)) * 0.31830989);
                    float3 photo = tex2D(_SkyTexture, photoUv).rgb * _SkyExposure;
                    float day = 1.0 - saturate(_Stars);
                    photo *= lerp(fixed3(1.0, 1.0, 1.0), _SkyHorizon.rgb * 1.25, 0.4);
                    col = lerp(col, photo, _SkyPhotoBlend * day * saturate(dir.y * 3.2 + 0.05));
                }

                if (dir.y > 0.0)
                {
                    // High thin cirrus streaks drifting in the upper sky.
                    float2 cloudUv = dir.xz / max(dir.y + 0.22, 0.16);
                    float n1 = sin(cloudUv.x * 1.35 + cloudUv.y * 0.9) * 0.5 + 0.5;
                    float n2 = sin(cloudUv.x * 3.1 - cloudUv.y * 2.2 + 1.3) * 0.5 + 0.5;
                    float n3 = sin(cloudUv.x * 5.7 + cloudUv.y * 4.1 + 2.7) * 0.5 + 0.5;
                    float cloud = smoothstep(0.58, 0.95, n1 * 0.55 + n2 * 0.3 + n3 * 0.15);
                    float overcastCloud = smoothstep(0.34, 0.78, n1 * 0.42 + n2 * 0.34 + n3 * 0.24);
                    cloud = max(cloud, overcastCloud * _OvercastStrength);
                    float band = saturate(dir.y * 2.6) * saturate(1.15 - dir.y * 1.25);
                    float day = 1.0 - saturate(_Stars);
                    fixed3 cloudColor = lerp(_SkyHorizon.rgb, fixed3(1.0, 1.0, 0.98), 0.45) * 1.02;
                    cloudColor = lerp(cloudColor, fixed3(0.36, 0.43, 0.5), _OvercastStrength * 0.68);
                    col = lerp(col, cloudColor, cloud * band * lerp(0.42, 0.88, _OvercastStrength) * day);
                    col = lerp(col, fixed3(0.43, 0.5, 0.56), _OvercastStrength * 0.22 * day);
                }

                float3 sunDir = normalize(_SunDir.xyz);
                float sunDot = max(dot(dir, sunDir), 0.0);
                float glow = pow(sunDot, 40.0) * 0.12 + pow(sunDot, 220.0) * 0.22;
                float disc = smoothstep(0.9993, 0.9997, sunDot);
                col += _SunColor.rgb * glow * _SunVisibility;
                col = lerp(col, _SunColor.rgb * 1.12 + fixed3(0.1, 0.08, 0.03), disc * _SunVisibility);

                float3 moonDir = normalize(_MoonDir.xyz);
                float moonDot = max(dot(dir, moonDir), 0.0);
                float moonGlow = pow(moonDot, 60.0) * 0.12;
                float moonDisc = smoothstep(0.9990, 0.9995, moonDot);
                col += _MoonColor.rgb * moonGlow * _MoonVisibility;
                col = lerp(col, _MoonColor.rgb * 1.15, moonDisc * _MoonVisibility);

                if (_Stars > 0.01 && dir.y > 0.02)
                {
                    float3 cell = floor(dir * 140.0);
                    float n = hash31(cell);
                    float star = step(0.9965, n) * smoothstep(0.02, 0.25, dir.y);
                    float twinkle = 0.7 + 0.3 * sin(_Time.y * 3.0 + n * 40.0);
                    col += fixed3(0.9, 0.93, 1.0) * star * _Stars * twinkle;
                }

                return fixed4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
