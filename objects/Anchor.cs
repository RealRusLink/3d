using System;

public class Anchor(Point p, double xr, double yr, double zr)
{

    public static Anchor Zero => new Anchor(new Point(0, 0, 0), 0, 0, 0);

    public double Xr { get; set; } = xr;
    public double Yr { get; set; } = yr;
    public double Zr { get; set; } = zr;
    public Point Center { get; set; } = p;

    public static Point Convert(Anchor from, Anchor to, Point point)
    {
        double cosXf = Math.Cos(from.Xr);
        double sinXf = Math.Sin(from.Xr);
 
        double x1 = point.X;
        double y1 = point.Y * cosXf - point.Z * sinXf;
        double z1 = point.Y * sinXf + point.Z * cosXf;

        double cosYf = Math.Cos(from.Yr);
        double sinYf = Math.Sin(from.Yr);

        double x2 = x1 * cosYf + z1 * sinYf;
        double y2 = y1;
        double z2 = -x1 * sinYf + z1 * cosYf;

        double cosZf = Math.Cos(from.Zr);
        double sinZf = Math.Sin(from.Zr);

        double xWorld = x2 * cosZf - y2 * sinZf;
        double yWorld = x2 * sinZf + y2 * cosZf;
        double zWorld = z2;


        double cosZt = Math.Cos(to.Zr);
        double sinZt = Math.Sin(to.Zr);

        double x3 = xWorld * cosZt + yWorld * sinZt;
        double y3 = -xWorld * sinZt + yWorld * cosZt;
        double z3 = zWorld;

        double cosYt = Math.Cos(to.Yr);
        double sinYt = Math.Sin(to.Yr);

        double x4 = x3 * cosYt - z3 * sinYt;
        double y4 = y3;
        double z4 = x3 * sinYt + z3 * cosYt;

        double cosXt = Math.Cos(to.Xr);
        double sinXt = Math.Sin(to.Xr);

        point.X = x4;
        point.Y = y4 * cosXt + z4 * sinXt;
        point.Z = -y4 * sinXt + z4 * cosXt;

        return point;

    }

    public static Point Shift(Anchor from, Anchor to, Point point)
    {
        point.X += from.Center.X - to.Center.X;
        point.Y += from.Center.Y - to.Center.Y;
        point.Z += from.Center.Z - to.Center.Z;
        return point;
    }
    
}