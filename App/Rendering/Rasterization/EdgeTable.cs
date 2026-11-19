using System;
using System.Collections.Generic;
using System.Linq;
using App.Rendering.Geometry;

namespace App.Rendering.Rasterization;

public class EdgeTable
{
    private readonly List<ActiveEdge> _activeEdges = [];
    public IReadOnlyList<ActiveEdge> ActiveEdges => _activeEdges;
    
    private ScreenVertex[] _vertices = [];
    private int[] _sortedIndices = [];
    private int[] _vertexScanY = [];

    public void Initialize(ScreenVertex a, ScreenVertex b, ScreenVertex c)
    {
        _vertices = [a, b, c];
        
        _sortedIndices =
        [
            .. Enumerable.Range(0, 3).OrderBy(i => _vertices[i].Y)
        ];

        _vertexScanY = 
        [
            .. _vertices.Select(v => (int)MathF.Ceiling(v.Y - 0.5f))
        ];
        
        _activeEdges.Clear();
    }
    
    public int MinY => _vertexScanY[_sortedIndices[0]];
    public int MaxY => _vertexScanY[_sortedIndices[2]];

    public void PrepareScanLine(int y)
    {
        foreach (int idx in _sortedIndices)
        {
            if (_vertexScanY[idx] != y) continue;

            int prev = (idx + 2) % 3;
            int next = (idx + 1) % 3;

            UpdateIncidentEdge(idx, prev, y);
            UpdateIncidentEdge(idx, next, y);
        }
        
        _activeEdges.Sort((a, b) =>
        {
            int comparison = a.CurrentX.CompareTo(b.CurrentX);
            
            return comparison != 0
                ? comparison
                : a.StepX.CompareTo(b.StepX);
        });
    }

    public void AdvanceToNextScanline()
    {
        foreach (var edge in _activeEdges)
            edge.CurrentX += edge.StepX;
    }
    
    // ---

    private void UpdateIncidentEdge(int vertexIdx, int neighborIdx, int y)
    {
        if (_vertexScanY[neighborIdx] > y) 
            AddEdge(vertexIdx, neighborIdx, y);
        else 
            RemoveEdge(vertexIdx, neighborIdx);
    }

    private void AddEdge(int indexA, int indexB, int currentY)
    {
        if (_activeEdges.Any(e => e.Connects(indexA, indexB)))
            return;

        var a = _vertices[indexA];
        var b = _vertices[indexB];

        if (a.Y > b.Y)
            (a, b) = (b, a);

        float deltaY = b.Y - a.Y;

        if (MathF.Abs(deltaY) < 1e-6f)
            return;
        
        var startY = (int)MathF.Ceiling(a.Y - 0.5f);
        var endY = (int)MathF.Ceiling(b.Y - 0.5f);

        if (currentY < startY || currentY >= endY)
            return;

        float scanY = currentY + 0.5f;
        float t = (scanY - a.Y) / deltaY;

        float currentX = a.X + (b.X - a.X) * t;
        float stepX = (b.X - a.X) / deltaY;

        _activeEdges.Add(new ActiveEdge(indexA, indexB, currentX, stepX));
    }

    private void RemoveEdge(int indexA, int indexB)
    {
        _activeEdges.RemoveAll(e => e.Connects(indexA, indexB));
    }
}