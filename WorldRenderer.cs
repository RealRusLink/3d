using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public class WorldRenderer
{
    public Anchor Camera { get; set; }
    public Anchor WorldAnchor { get; init; }
    public MeshObject[] Objects { get; init; } 

    public WorldRenderer(List<MeshObject> objects, Anchor camera)
    {
        WorldAnchor = Anchor.Zero;

        Objects = [.. objects];

        Camera = camera;
    }

    private static Point ObjectToWorld(Anchor from, Anchor to, Point point)
    {
        var rotated = Anchor.Convert(from, to, point);
        return Anchor.Shift(from, to, rotated);
    }

    private static Point WorldToCamera(Anchor world, Anchor camera, Point point)
    {
        Point shifted = Anchor.Shift(world, camera, point);
        return Anchor.Convert(world, camera, shifted);
    }

    private delegate Point PointTransformer(Anchor from, Anchor to, Point point);

    private static Point[] _transformPoints(Anchor from, Anchor to, ReadOnlySpan<Point> points, PointTransformer transformer)
    {
        var transformedPoints = new Point[points.Length];

        for (int i = 0; i < points.Length; i++)
        {
            transformedPoints[i] = transformer(from, to, points[i]);
        }

        return transformedPoints;
    }

    public (Point[][] points, int[][] triangles) DefaultView
    {
        get
        {
            int count = Objects.Length;
            var transformedPoints = new Point[count][];
            var triangles = new int[count][];

            for (var i = 0; i < count; i++)
            {
                var meshObject = Objects[i];
                transformedPoints[i] = _transformPoints(meshObject.Center, WorldAnchor, meshObject.Points, ObjectToWorld);
                triangles[i] = meshObject.Triangles.ToArray(); 
            }

            return (transformedPoints, triangles);
        }
    }
    
    public (Point[][] points, int[][] triangles) CameraView
    {
        get
        {
            var (points, triangles) = DefaultView;
            var transformedPoints = new Point[points.Length][];

            Parallel.For(0, points.Length, i =>
            {
                var objectPoints = points[i];
                transformedPoints[i] = _transformPoints(WorldAnchor, Camera, objectPoints, WorldToCamera);
            });
            
            // for (var i = 0; i < points.Length; i++)
            // {
            //     var objectPoints = points[i];
            //     transformedPoints[i] = _transformPoints(WorldAnchor, Camera, objectPoints, WorldToCamera);
            // }

            return (transformedPoints, triangles);
        }
    }

    public int MapWidth { get; set; } = 2000;
    public int MapHeight { get; set; } = 1000;

    public double[][] DepthMap
    {
        get
        {
            int w = MapWidth;
            int h = MapHeight;

            double[][] depthBuffer = new double[h][];
            for (int y = 0; y < h; y++)
            {
                depthBuffer[y] = new double[w];
                Array.Fill(depthBuffer[y], double.NaN);
            }

            var (objectsPoints, objectsTriangles) = CameraView;

            for (int objIdx = 0; objIdx < objectsPoints.Length; objIdx++)
            {
                var points = objectsPoints[objIdx];
                var triangles = objectsTriangles[objIdx];

                for (int i = 0; i < triangles.Length; i += 3)
                {
                    Point p0 = points[triangles[i]];
                    Point p1 = points[triangles[i + 1]];
                    Point p2 = points[triangles[i + 2]];

                    ProjectToGrid(p0, w, h, out int x0, out int y0);
                    ProjectToGrid(p1, w, h, out int x1, out int y1);
                    ProjectToGrid(p2, w, h, out int x2, out int y2);

                    int minX = Math.Clamp(Math.Min(x0, Math.Min(x1, x2)), 0, w - 1);
                    int maxX = Math.Clamp(Math.Max(x0, Math.Max(x1, x2)), 0, w - 1);
                    int minY = Math.Clamp(Math.Min(y0, Math.Min(y1, y2)), 0, h - 1);
                    int maxY = Math.Clamp(Math.Max(y0, Math.Max(y1, y2)), 0, h - 1);

                    double denom = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2);
                    if (Math.Abs(denom) < 1e-6) continue;

                    for (int y = minY; y <= maxY; y++)
                    {
                        for (int x = minX; x <= maxX; x++)
                        {
                            double w0 = ((y1 - y2) * (x - x2) + (x2 - x1) * (y - y2)) / denom;
                            double w1 = ((y2 - y0) * (x - x2) + (x0 - x2) * (y - y2)) / denom;
                            double w2 = 1.0 - w0 - w1;

                            if (w0 >= 0 && w1 >= 0 && w2 >= 0)
                            {
                                double depth = w0 * p0.Z + w1 * p1.Z + w2 * p2.Z;

                                double currentDepth = depthBuffer[y][x];
                                if (double.IsNaN(currentDepth) || depth < currentDepth)
                                {
                                    depthBuffer[y][x] = depth;
                                }
                            }
                        }
                    }
                }
            }

            return depthBuffer;
        }
    }

    private static void ProjectToGrid(Point p, int width, int height, out int gx, out int gy)
    {
        double z = p.Z <= 0 ? 0.001 : p.Z;

        double fov = 500.0; 
        gx = (int)(width / 2.0 + (p.X / z) * fov);
        gy = (int)(height / 2.0 - (p.Y / z) * fov);
    }
}