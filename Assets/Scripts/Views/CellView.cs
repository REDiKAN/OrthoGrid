using TMPro;
using UnityEngine;

public class CellView : MonoBehaviour
{
    [field: SerializeField] public TextMeshPro ValueText { get; private set; }
    [field: SerializeField] public MeshRenderer BackgroundRenderer { get; private set; }

    public void Setup(CellData data)
    {
        ValueText.text = data.Value > 0 ? data.Value.ToString() : string.Empty;
    }

    public void SetColor(Color color) => BackgroundRenderer.material.color = color;
}