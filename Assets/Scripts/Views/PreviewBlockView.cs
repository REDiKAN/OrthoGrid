using UniRx;
using UnityEngine;
using Zenject;

public class PreviewBlockView : MonoBehaviour
{
    [field: SerializeField] public MeshRenderer BlockPrefab { get; private set; }
    [field: SerializeField] public Transform Container { get; private set; }
    [field: SerializeField] public Color PreviewColor { get; private set; } = new(0.2f, 0.8f, 1f, 0.4f);
    [field: SerializeField] public Color InvalidColor { get; private set; } = new(1f, 0.2f, 0.2f, 0.4f);

    [Inject] private readonly IPlacementService _placementService;

    private MeshRenderer _previewBlock;
    private Material _previewMaterial;
    private Material _invalidMaterial;

    private void Start()
    {
        InitializeMaterials();
        InitializeBlock();

        _placementService.OnPreviewUpdated
            .Subscribe(DrawPreview)
            .AddTo(this);

        _placementService.OnPreviewCleared
            .Subscribe(_ => HidePreview())
            .AddTo(this);
    }

    private void InitializeMaterials()
    {
        _previewMaterial = new Material(BlockPrefab.sharedMaterial) { color = PreviewColor };
        _invalidMaterial = new Material(BlockPrefab.sharedMaterial) { color = InvalidColor };
    }

    private void InitializeBlock()
    {
        _previewBlock = Instantiate(BlockPrefab, Container);
        _previewBlock.gameObject.SetActive(false);
    }

    private void DrawPreview(PlacementPreview preview)
    {
        _previewBlock.gameObject.SetActive(true);
        _previewBlock.sharedMaterial = preview.IsValid ? _previewMaterial : _invalidMaterial;

        var width = preview.Max.x - preview.Min.x + 1;
        var height = preview.Max.y - preview.Min.y + 1;

        var centerX = preview.Min.x + (width - 1) * 0.5f;
        var centerY = preview.Min.y + (height - 1) * 0.5f;

        _previewBlock.transform.localPosition = new Vector3(centerX, centerY, -0.05f);
        _previewBlock.transform.localScale = new Vector3(width, height, 1f);
    }

    private void HidePreview() => _previewBlock.gameObject.SetActive(false);

    private void OnDestroy()
    {
        if (_previewMaterial is not null) Destroy(_previewMaterial);
        if (_invalidMaterial is not null) Destroy(_invalidMaterial);
    }
}