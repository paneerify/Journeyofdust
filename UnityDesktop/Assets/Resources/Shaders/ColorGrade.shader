Shader "JourneyOfDust/ColorGrade"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Saturation ("Saturation", Range(0, 2)) = 1.04
        _Contrast ("Contrast", Range(0.5, 2)) = 1.03
        _Vignette ("Vignette", Range(0, 2)) = 0.26
        _Warmth ("Warmth", Range(-1, 1)) = 0.02
        _DroughtStrength ("Drought Strength", Range(0, 1)) = 0
        _SaltWaterStrength ("Salt Water Strength", Range(0, 1)) = 0
        _RainStrength ("Rain Strength", Range(0, 1)) = 0
        _MorningDewStrength ("Morning Dew Strength", Range(0, 1)) = 0
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Saturation;
            float _Contrast;
            float _Vignette;
            float _Warmth;
            float _DroughtStrength;
            float _SaltWaterStrength;
            float _RainStrength;
            float _MorningDewStrength;

            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed3 color = tex2D(_MainTex, i.uv).rgb;
                fixed luma = dot(color, fixed3(0.2126, 0.7152, 0.0722));
                color = lerp(fixed3(luma, luma, luma), color, _Saturation);
                color = (color - 0.5) * _Contrast + 0.5;
                color.r += _Warmth * 0.5;
                color.g += _Warmth * 0.12;
                color.b -= _Warmth * 0.4;
                float droughtLuma = dot(color, fixed3(0.2126, 0.7152, 0.0722));
                fixed3 droughtColor = lerp(fixed3(droughtLuma, droughtLuma, droughtLuma), color, 0.48);
                droughtColor = droughtColor * fixed3(1.12, 1.02, 0.78) + fixed3(0.035, 0.02, 0);
                float bleachedHighlights = saturate((droughtLuma - 0.48) * 1.8) * 0.24;
                droughtColor = lerp(droughtColor, fixed3(0.9, 0.82, 0.64), bleachedHighlights);
                color = lerp(color, droughtColor, _DroughtStrength);
                fixed3 saltColor = lerp(color, fixed3(0.58, 0.66, 0.7), 0.3);
                float saltLuma = dot(saltColor, fixed3(0.2126, 0.7152, 0.0722));
                saltColor = lerp(fixed3(saltLuma, saltLuma, saltLuma), saltColor, 0.62);
                color = lerp(color, saltColor, _SaltWaterStrength);
                fixed3 rainColor = color * fixed3(0.72, 0.78, 0.84) + fixed3(0.025, 0.035, 0.05);
                float rainLuma = dot(rainColor, fixed3(0.2126, 0.7152, 0.0722));
                rainColor = lerp(fixed3(rainLuma, rainLuma, rainLuma), rainColor, 0.72);
                color = lerp(color, rainColor, _RainStrength);
                fixed3 dewColor = color * fixed3(1.02, 0.94, 1.08) + fixed3(0.015, 0.005, 0.018);
                color = lerp(color, dewColor, _MorningDewStrength * 0.42);
                float2 dir = i.uv - 0.5;
                float vignette = saturate(1.0 - dot(dir, dir) * _Vignette * 2.2);
                color *= vignette;
                return fixed4(saturate(color), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
