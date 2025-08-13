namespace Point3D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter P1 X: ");
                int x1 = int.Parse(Console.ReadLine());
                Console.Write("Enter P1 Y: ");
                int y1 = int.Parse(Console.ReadLine());
                Console.Write("Enter P1 Z: ");
                int z1 = int.Parse(Console.ReadLine());

                Console.Write("Enter P2 X: ");
                int x2 = int.Parse(Console.ReadLine());
                Console.Write("Enter P2 Y: ");
                int y2 = int.Parse(Console.ReadLine());
                Console.Write("Enter P2 Z: ");
                int z2 = int.Parse(Console.ReadLine());

                Point3D P1 = new Point3D(x1, y1, z1);
                Point3D P2 = new Point3D(x2, y2, z2);

                Console.WriteLine(P1);
                Console.WriteLine(P2);

                if (P1 == P2)
                    Console.WriteLine("P1 and P2 are equal");
                else
                    Console.WriteLine("P1 and P2 are NOT equal");

                Point3D[] points = {
                    new Point3D(3,2,1),
                    new Point3D(1,2,3),
                    new Point3D(2,1,3)
                };

                Array.Sort(points, (a, b) =>
                {
                    int result = a.X.CompareTo(b.X);
                    if (result == 0) result = a.Y.CompareTo(b.Y);
                    return result;
                });

                Console.WriteLine("Sorted Points:");
                foreach (var p in points) Console.WriteLine(p);

                Point3D clone = (Point3D)P1.Clone();
                Console.WriteLine($"Cloned Point: {clone}");
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }
    }
    
}
