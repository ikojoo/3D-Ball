using UnityEngine;

public class MaterialRandomizer : MonoBehaviour
{
    [Header("Renderer und Materialien")]
    public Renderer targetRenderer;
    public Material[] materials;

    /// <summary>
    /// Wendet ein zufälliges Material auf den Renderer an
    /// </summary>
    public void ApplyRandomMaterial()
    {
        if (targetRenderer == null || materials == null || materials.Length == 0)
        {
            Debug.LogWarning("Keine Renderer oder Materialien zugewiesen!");
            return;
        }

        int index = Random.Range(0, materials.Length);
        targetRenderer.material = materials[index];
    }
}