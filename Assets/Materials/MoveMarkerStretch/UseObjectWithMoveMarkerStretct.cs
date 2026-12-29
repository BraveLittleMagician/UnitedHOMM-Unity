#nullable enable
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(Renderer))]
public class UseObjectWithMoveMarkerStretct : MonoBehaviour
{
    private static readonly int _minYId = Shader.PropertyToID("_MinY");
    private static readonly int _maxYId = Shader.PropertyToID("_MaxY");

    private MeshFilter _meshFilter;
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;

    private void OnEnable()
    {
        UpdateBounds();
    }

    private void OnValidate()
    {
        UpdateBounds();
    }

    public void UpdateBounds()
    {
        if (_meshFilter == null) _meshFilter = GetComponent<MeshFilter>();
        if (_renderer == null) _renderer = GetComponent<Renderer>();
        _propBlock ??= new MaterialPropertyBlock();

        if (_meshFilter.sharedMesh == null) return;

        Bounds localBounds = _meshFilter.sharedMesh.bounds;

        _renderer.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat(_minYId, localBounds.min.y);
        _propBlock.SetFloat(_maxYId, localBounds.max.y);
        _renderer.SetPropertyBlock(_propBlock);
    }
}