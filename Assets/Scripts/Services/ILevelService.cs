using System;
using UniRx;
using UnityEngine;

public interface ILevelService
{
    IObservable<Vector2Int> OnGridSpawned { get; }
    IObservable<CellData> OnCellSpawned { get; }
    void LoadLevel(LevelConfig config);
}