using System.Globalization;

namespace task_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string c = Console.ReadLine()!;
            string[] ca = c.Split();
            float fuel = float.Parse(ca[1], CultureInfo.InvariantCulture);
            float per = float.Parse(ca[2], CultureInfo.InvariantCulture);
            Car car = new Car(fuel, per);
            string t = Console.ReadLine()!;
            string[] tr = t.Split();
            fuel = float.Parse(tr[1], CultureInfo.InvariantCulture);
            per = float.Parse(tr[2], CultureInfo.InvariantCulture);
            Truck truck = new Truck(fuel, per);
            int n = int.Parse(Console.ReadLine()!);
            for(int i = 0; i < n; i++)
            {
                string input = Console.ReadLine()!;
                string[] arr = input.Split();
                if (arr[0] == "Drive")
                {
                    if (arr[1] == "Car")
                    {
                        float d = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        car.Drive(d);
                    }
                    else
                    {
                        float d = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        truck.Drive(d);
                    }
                }
                else
                {
                    if (arr[1] == "Car")
                    {
                        float l = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        car.Reful(l);
                    }
                    else
                    {
                        float l = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        truck.Reful(l);
                    }
                }
                
            }
            Console.WriteLine($"Car: {car.FuelQuantity:F2}");
            Console.WriteLine($"Truck: {truck.FuelQuantity:F2}");
        }
    }
}
