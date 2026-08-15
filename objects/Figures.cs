using System.Collections.Generic;

public class Cube : MeshObject
{
    public Cube(Anchor? center = null, double scale = 1.0) 
        : base(center, scale, GenerateVertices(scale), GenerateTriangles())
    {
    }

    private static List<Point> GenerateVertices(double scale)
    {
        double h = scale / 2.0;

        return new List<Point>
        {
            new Point(-h, -h, -h), 
            new Point( h, -h, -h), 
            new Point( h,  h, -h), 
            new Point(-h,  h, -h),
            new Point(-h, -h,  h), 
            new Point( h, -h,  h), 
            new Point( h,  h,  h), 
            new Point(-h,  h,  h)  
        };
    }

    private static List<int> GenerateTriangles()
    {
        return new List<int>
        {
            0, 2, 1,   0, 3, 2,
            5, 6, 4,   4, 6, 7,
            4, 3, 0,   4, 7, 3,
            1, 6, 5,   1, 2, 6,
            3, 6, 2,   3, 7, 6,
            4, 1, 5,   4, 0, 1
        };
    }
}

public class Pyramid : MeshObject
{
    public Pyramid(Anchor? center = null, double scale = 1.0) 
        : base(center, scale, GenerateVertices(scale), GenerateTriangles())
    {
    }

    private static List<Point> GenerateVertices(double scale)
    {
        double h = scale / 2.0;

        return new List<Point>
        {
            new Point(-h, -h, -h), 
            new Point( h, -h, -h),
            new Point( h,  h, -h), 
            new Point(-h,  h, -h),

          
            new Point( 0,  0,  h)  
        };
    }

    private static List<int> GenerateTriangles()
    {
        return new List<int>
        {
            0, 1, 2,   0, 2, 3,

            0, 4, 1, 
            1, 4, 2, 
            2, 4, 3, 
            3, 4, 0  
        };
    }
}