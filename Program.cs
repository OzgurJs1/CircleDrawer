using System;

namespace ConsoleCircleApp
{
    // Kullanıcıdan giriş almakla sorumlu sınıf
    public class InputHandler
    {
        public int GetRadius()
        {
            int radius;
            while (true)
            {
                Console.Write("Enter the radius of the circle: ");
                var input = Console.ReadLine();

                if (int.TryParse(input, out radius) && radius > 0)
                    return radius;
                
                Console.WriteLine("Please enter a valid positive number!");
            }
        }
    }

    // Daire çizimi ile ilgilenen sınıf
    public class CircleDrawer
    {
        public void DrawCircle(int radius)
        {
            double rIn = radius - 0.4; // Daha yuvarlak görünmesi için
            double rOut = radius + 0.4;

            for (int y = radius; y >= -radius; y--)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }

    // Programın ana kontrol sınıfı
    class Program
    {
        static void Main(string[] args)
        {
            InputHandler inputHandler = new InputHandler();
            CircleDrawer circleDrawer = new CircleDrawer();

            int radius = inputHandler.GetRadius();
            circleDrawer.DrawCircle(radius);

            Console.WriteLine("\nCircle drawing completed!");
        }
    }
}
