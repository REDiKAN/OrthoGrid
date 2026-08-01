using System;
using UniRx;
using UnityEngine;

public interface IPlacementService
{
    IObservable<PlacementResult> OnBlockPlaced { get; }
    IObservable<PlacementPreview> OnPreviewUpdated { get; }
    IObservable<Unit> OnPreviewCleared { get; }
    void UpdatePreview(Vector2Int start, Vector2Int current);
    void ProcessPlacement(Vector2Int start, Vector2Int end);
    void ClearPreview();
}