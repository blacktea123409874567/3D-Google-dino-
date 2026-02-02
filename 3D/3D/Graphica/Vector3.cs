using System;

namespace Simple3DEngine
{
    public class Vector3
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Vector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector3() : this(0, 0, 0) { }

        // Арифметические операции
        public static Vector3 operator +(Vector3 a, Vector3 b) =>
            new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static Vector3 operator -(Vector3 a, Vector3 b) =>
            new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static Vector3 operator *(Vector3 v, double scalar) =>
            new Vector3(v.X * scalar, v.Y * scalar, v.Z * scalar);

        public static Vector3 operator /(Vector3 v, double scalar) =>
            new Vector3(v.X / scalar, v.Y / scalar, v.Z / scalar);

        // Вращение вокруг осей
        public Vector3 RotateX(double angle)
        {
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            return new Vector3(
                X,
                Y * cos - Z * sin,
                Y * sin + Z * cos
            );
        }

        public Vector3 RotateY(double angle)
        {
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            return new Vector3(
                X * cos + Z * sin,
                Y,
                -X * sin + Z * cos
            );
        }

        public Vector3 RotateZ(double angle)
        {
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            return new Vector3(
                X * cos - Y * sin,
                X * sin + Y * cos,
                Z
            );
        }

        public override string ToString() => $"({X:F2}, {Y:F2}, {Z:F2})";
    }
}