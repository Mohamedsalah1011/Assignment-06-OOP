using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point3D
{
    internal class Point3D : ICloneable
    {
        public int X, Y, Z;


        public Point3D() : this(0, 0, 0) { }
        public Point3D(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

    
        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, null) && ReferenceEquals(p2, null)) return true;
            if (ReferenceEquals(p1, null) || ReferenceEquals(p2, null)) return false;
            return p1.X == p2.X && p1.Y == p2.Y && p1.Z == p2.Z;
        }
        public static bool operator !=(Point3D p1, Point3D p2) => !(p1 == p2);

        public override bool Equals(object obj)
        {
            if (obj is Point3D other)
                return this == other;
            return false;
        }
        public override int GetHashCode() => (X, Y, Z).GetHashCode();

        // Clone
        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }
    }
}
