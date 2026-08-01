using UniRx;
using UnityEngine;
using Zenject;

public class PlacementInputView : MonoBehaviour
{
    [field: SerializeField] public Camera MainCamera { get; private set; }
    [field: SerializeField] public float PlaneDistance { get; private set; }

    private Vector2Int? _startPosition;

    [Inject] private readonly IPlacementService _placementService;

    private void Start()
    {
        Observable.EveryUpdate()
            .Where(_ => Input.GetMouseButtonDown(0))
            .Subscribe(_ => OnPointerDown())
            .AddTo(this);

        Observable.EveryUpdate()
            .Where(_ => Input.GetMouseButton(0) && _startPosition.HasValue)
            .Subscribe(_ => OnPointerDrag())
            .AddTo(this);

        Observable.EveryUpdate()
            .Where(_ => Input.GetMouseButtonUp(0))
            .Subscribe(_ => OnPointerUp())
            .AddTo(this);
    }

    private void OnPointerDown() => _startPosition = GetGridPosition();

    private void OnPointerDrag()
    {
        if (_startPosition is not { } start) return;
        var current = GetGridPosition();
        if (current is { } currentPos)
            _placementService.UpdatePreview(start, currentPos);
    }

    private void OnPointerUp()
    {
        if (_startPosition is not { } start) return;

        var end = GetGridPosition();
        if (end is { } endPos)
            _placementService.ProcessPlacement(start, endPos);

        _placementService.ClearPreview();
        _startPosition = null;
    }

    private Vector2Int? GetGridPosition()
    {
        var ray = MainCamera.ScreenPointToRay(Input.mousePosition);
        var plane = new Plane(Vector3.forward, PlaneDistance);

        if (!plane.Raycast(ray, out var enter))
            return null;

        var point = ray.GetPoint(enter);
        return new Vector2Int(Mathf.RoundToInt(point.x), Mathf.RoundToInt(point.y));
    }
}