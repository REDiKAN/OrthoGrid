using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class PlacedBlocksView : MonoBehaviour
{
    [field: SerializeField] public MeshRenderer BlockPrefab { get; private set; }
    [field: SerializeField] public Transform Container { get; private set; }
    [field: SerializeField] public int InitialPoolSize { get; private set; } = 50;
    [field: SerializeField] public Color BlockColor { get; private set; } = new(0.2f, 0.6f, 1f, 0.4f);

    [Inject] private readonly IPlacementService _placementService;

    private readonly Queue<MeshRenderer> _pool = new();

    private void Start()
    {
        WarmUpPool();

        _placementService.OnBlockPlaced
            .Where(result => result.IsValid)
            .Subscribe(DrawBlock)
            .AddTo(this);
    }

    private void WarmUpPool()
    {
        var material = new Material(BlockPrefab.sharedMaterial) { color = BlockColor };

        for (int i = 0; i < InitialPoolSize; i++)
        {
            var block = Instantiate(BlockPrefab, Container);
            block.sharedMaterial = material;
            block.gameObject.SetActive(false);
            _pool.Enqueue(block);
        }
    }

    private void DrawBlock(PlacementResult result)
    {
        if (_pool.Count == 0) return;

        var block = _pool.Dequeue();
        block.gameObject.SetActive(true);

        var width = result.Max.x - result.Min.x + 1;
        var height = result.Max.y - result.Min.y + 1;

        var centerX = result.Min.x + (width - 1) * 0.5f;
        var centerY = result.Min.y + (height - 1) * 0.5f;

        block.transform.localPosition = new Vector3(centerX, centerY, -0.1f);
        block.transform.localScale = new Vector3(width, height, 1f);
    }
}