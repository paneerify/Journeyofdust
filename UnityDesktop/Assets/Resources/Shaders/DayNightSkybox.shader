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
        _Stars ("Night Stars", Range(0, 1)) = 0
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
            float _Stars;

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

                float3 sunDir = normalize(_SunDir.xyz);
                float sunDot = max(dot(dir, sunDir), 0.0);
                float glow = pow(sunDot, 24.0) * 0.14 + pow(sunDot, 180.0) * 0.2;
                float disc = smoothstep(0.9993, 0.9997, sunDot);
                col += _SunColor.rgb * glow * _SunVisibility;
                col = lerp(col, _SunColor.rgb * 1.08 + fixed3(0.08, 0.06, 0.02), disc * _SunVisibility);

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
