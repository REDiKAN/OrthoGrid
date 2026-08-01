using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfig", menuName = "Game/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    [field: SerializeField] public Vector2Int GridSize { get; private set; }
    [field: SerializeField] public List<CellData> Cells { get; private set; } = new();
}