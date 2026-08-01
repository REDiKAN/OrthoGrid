using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class GridView : MonoBehaviour
{
    [field: SerializeField] public CellView CellPrefab { get; private set; }
    [field: SerializeField] public Transform Container { get; private set; }

    private readonly Queue<CellView> _pool = new();
    private readonly Dictionary<Vector2Int, CellView> _activeCells = new();

    [Inject] private readonly ILevelService _levelService;

    private void Start()
    {
        _levelService.OnGridSpawned
            .Subscribe(SpawnGrid)
            .AddTo(this);

        _levelService.OnCellSpawned
            .Subscribe(SetupCell)
            .AddTo(this);
    }

    private CellView GetCell()
    {
        if (_pool.Count > 0)
            return _pool.Dequeue();

        return Instantiate(CellPrefab, Container);
    }

    private void ReturnCell(CellView cell)
    {
        cell.gameObject.SetActive(false);
        _pool.Enqueue(cell);
    }

    private void SpawnGrid(Vector2Int size)
    {
        foreach (var kvp in _activeCells)
            ReturnCell(kvp.Value);

        _activeCells.Clear();

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                var cell = GetCell();
                cell.gameObject.SetActive(true);
                cell.transform.localPosition = new Vector3(x, y, 0);
                _activeCells[new Vector2Int(x, y)] = cell;
            }
        }
    }

    private void SetupCell(CellData data)
    {
        if (_activeCells.TryGetValue(data.Position, out var cell))
            cell.Setup(data);
    }
}