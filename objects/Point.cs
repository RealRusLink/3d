using System;

public struct Point(double X, double Y, double Z)
{

    public static readonly double Epsilon = 0.0001;

    private static bool NearlyEqual(double a, double b) => Math.Abs(a - b) < Epsilon;
    
    public double X = X;

    public double Y = Y;

    public double Z = Z;

    public static Point operator +(Point p1, Point p2)
    {
        return new Point(p1.X + p2.X, p1.Y + p2.Y, p1.Z + p2.Z);
    }
    
    public static Point operator -(Point p1, Point p2)
    {
        return new Point(p1.X - p2.X, p1.Y - p2.Y, p1.Z - p2.Z);
    }
    
    public static Point operator *(Point p1, double k)
    {
        return new Point(p1.X * k, p1.Y * k, p1.Z * k);
    }
    
    public static Point operator /(Point p1, double k)
    {
        return new Point(p1.X / k, p1.Y / k, p1.Z / k);
    }
    
    public static bool operator >(Point p1, Point p2)
    {
        return p1.Length > p2.Length;
    }    
    
    public static bool operator <(Point p1, Point p2)
    {
        return p1.Length < p2.Length;
    }
    
    public static bool operator ==(Point p1, Point p2)
    {
        return NearlyEqual(p1.X, p2.X) && NearlyEqual(p1.Y, p2.Y) && NearlyEqual(p1.Z, p2.Z);
    }
    
    
    public static bool operator !=(Point p1, Point p2)
    {
        return !(p1 == p2);
    }

    public static double Distance(Point p1, Point p2)
    {
        return (p1 - p2).Length;
    }

    public double DistanceTo(Point p)
    {
        return Distance(this, p);
    }
    
    public Point Normalized => Length > 0 ? this / Length : new Point(0, 0, 0);
    
    public override bool Equals(object? obj)
    {
        return obj is Point other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z);
    }

    public override string ToString() => $"({X}, {Y}, {Z})";


    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
    
    
}