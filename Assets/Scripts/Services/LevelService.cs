using System;
using UniRx;
using UnityEngine;
using Zenject;

public class LevelService : ILevelService, IInitializable
{
    public IObservable<Vector2Int> OnGridSpawned => _onGridSpawned;
    public IObservable<CellData> OnCellSpawned => _onCellSpawned;

    private readonly ReplaySubject<Vector2Int> _onGridSpawned = new();
    private readonly ReplaySubject<CellData> _onCellSpawned = new();

    private readonly LevelConfig _levelConfig;

    public LevelService(LevelConfig levelConfig)
    {
        _levelConfig = levelConfig;
    }

    public void Initialize() => LoadLevel(_levelConfig);

    public void LoadLevel(LevelConfig config)
    {
        _onGridSpawned.OnNext(config.GridSize);
        foreach (var cell in config.Cells)
            _onCellSpawned.OnNext(cell);
    }
}