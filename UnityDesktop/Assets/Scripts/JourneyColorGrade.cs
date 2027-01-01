using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class JourneyColorGrade : MonoBehaviour
{
    private Material material;
    private float droughtStrength;
    private float saltyWaterStrength;
    private float rainStrength;
    private float morningDewStrength;

    public void SetDroughtStrength(float strength)
    {
        droughtStrength = Mathf.Clamp01(strength);
    }

    public void SetWeatherStrengths(float drought, float saltyWater, float rain, float morningDew)
    {
        droughtStrength = Mathf.Clamp01(drought);
        saltyWaterStrength = Mathf.Clamp01(saltyWater);
        rainStrength = Mathf.Clamp01(rain);
        morningDewStrength = Mathf.Clamp01(morningDew);
    }

    private void OnEnable()
    {
        Shader shader = Shader.Find("JourneyOfDust/ColorGrade");
        if (shader != null)
        {
            material = new Material(shader);
        }
    }

    private void OnDisable()
    {
        if (material != null)
        {
            Destroy(material);
            material = null;
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (material == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        material.SetFloat("_DroughtStrength", droughtStrength);
        material.SetFloat("_SaltWaterStrength", saltyWaterStrength);
        material.SetFloat("_RainStrength", rainStrength);
        material.SetFloat("_MorningDewStrength", morningDewStrength);
        Graphics.Blit(source, destination, material);
    }
}
