using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class JourneyColorGrade : MonoBehaviour
{
    private Material material;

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

        Graphics.Blit(source, destination, material);
    }
}
