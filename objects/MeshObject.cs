
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;


public class MeshObject
{

    public MeshObject(Anchor? center = null, double scale = 0, List<Point>? vert = null, List<int>? inds = null)
    {
        _points = vert ?? new List<Point>();
        _tryangles = inds ?? new List<int>();
        Scale = scale;
        Center = center ?? Anchor.Zero;
    }
    
    public Anchor Center { get; init; }
    
    private List<Point> _points;

    private List<int> _tryangles;

    public double Scale;


    public void ToScale()
    {
        for (int i = 0; i < _points.Count; i++)
        {
            _points[i] *= Scale;
        }
    }
    
    public int AddPoint(Point p)
    {
        _points.Add(p);
        return _points.Count - 1;
    }

    public int AddPointCollection(params Point[] points)
    {
        _points.AddRange(points);
        return _points.Count - 1;
    }
    
    public int AddPointCollection(IEnumerable<Point> points)
    {
        _points.AddRange(points);
        return _points.Count - 1;
    }

    public ReadOnlySpan<Point> Points => CollectionsMarshal.AsSpan(_points);
    public ReadOnlySpan<int> Triangles => CollectionsMarshal.AsSpan(_tryangles);

    public void AddTriangle(int a, int b, int c)
    {
        if (a != b && a != c && b != c && Math.Max(a, Math.Max(b, c)) < _points.Count && Math.Min(a, Math.Min(b, c)) >= 0)
        {
            _tryangles.Add(a);
            _tryangles.Add(b);
            _tryangles.Add(c);
        }
    }
    
}