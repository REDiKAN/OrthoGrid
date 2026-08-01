using System;
using UniRx;
using UnityEngine;
using Zenject;

public class PlacementService : IPlacementService, IInitializable, IDisposable
{
    public IObservable<PlacementResult> OnBlockPlaced => _onBlockPlaced;
    public IObservable<PlacementPreview> OnPreviewUpdated => _onPreviewUpdated;
    public IObservable<Unit> OnPreviewCleared => _onPreviewCleared;

    private readonly Subject<PlacementResult> _onBlockPlaced = new();
    private readonly Subject<PlacementPreview> _onPreviewUpdated = new();
    private readonly Subject<Unit> _onPreviewCleared = new();
    private readonly CompositeDisposable _disposables = new();
    private readonly ILevelService _levelService;

    private Vector2Int _currentGridSize;

    public PlacementService(ILevelService levelService)
    {
        _levelService = levelService;
    }

    public void Initialize()
    {
        _levelService.OnGridSpawned
            .Subscribe(size => _currentGridSize = size)
            .AddTo(_disposables);
    }

    public void UpdatePreview(Vector2Int start, Vector2Int current)
    {
        var min = new Vector2Int(Mathf.Min(start.x, current.x), Mathf.Min(start.y, current.y));
        var max = new Vector2Int(Mathf.Max(start.x, current.x), Mathf.Max(start.y, current.y));

        var isValid = min.x >= 0 && min.y >= 0 && max.x < _currentGridSize.x && max.y < _currentGridSize.y;

        _onPreviewUpdated.OnNext(new PlacementPreview
        {
            Min = min,
            Max = max,
            IsValid = isValid
        });
    }

    public void ProcessPlacement(Vector2Int start, Vector2Int end)
    {
        var min = new Vector2Int(Mathf.Min(start.x, end.x), Mathf.Min(start.y, end.y));
        var max = new Vector2Int(Mathf.Max(start.x, end.x), Mathf.Max(start.y, end.y));

        var isValid = min.x >= 0 && min.y >= 0 && max.x < _currentGridSize.x && max.y < _currentGridSize.y;

        _onBlockPlaced.OnNext(new PlacementResult
        {
            Min = min,
            Max = max,
            IsValid = isValid
        });
    }

    public void ClearPreview() => _onPreviewCleared.OnNext(Unit.Default);

    public void Dispose() => _disposables?.Dispose();
}