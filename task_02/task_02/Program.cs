using System.Globalization;

namespace task_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string c = Console.ReadLine()!;
            string[] ca = c.Split();
            float fuel = float.Parse(ca[1], CultureInfo.InvariantCulture);
            float per = float.Parse(ca[2], CultureInfo.InvariantCulture);
            float tank = float.Parse(ca[3], CultureInfo.InvariantCulture);
            if(fuel > tank)
            {
                fuel = 0;
            }
            Car car = new Car(fuel, per, tank);
            string t = Console.ReadLine()!;
            string[] tr = t.Split();
            fuel = float.Parse(tr[1], CultureInfo.InvariantCulture);
            per = float.Parse(tr[2], CultureInfo.InvariantCulture);
            tank = float.Parse(tr[3], CultureInfo.InvariantCulture);
            if (fuel > tank)
            {
                fuel = 0;
            }
            Truck truck = new Truck(fuel, per, tank);
           
            string b = Console.ReadLine()!;
            string[] bs = b.Split();
            fuel = float.Parse(bs[1], CultureInfo.InvariantCulture);
            per = float.Parse(bs[2], CultureInfo.InvariantCulture);
            tank = float.Parse(bs[3], CultureInfo.InvariantCulture);
            if (fuel > tank)
            {
                fuel = 0;
            }
            Bus bus = new Bus(fuel, per, tank);
            
            int n = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < n; i++)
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
                    else if (arr[1] == "Bus")
                    {
                        float d = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        bus.Drive(d, true);
                    }
                    else
                    {
                        float d = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        truck.Drive(d);
                    }
                }else if (arr[0] == "DriveEmpty")
                {
                    float d = float.Parse(arr[2], CultureInfo.InvariantCulture);
                    bus.Drive(d, false);
                }
                else if (arr[0] == "Refuel")
                {
                    if (arr[1] == "Car")
                    {
                        float l = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        car.Reful(l);
                    }
                    else if (arr[1] == "Bus")
                    {
                        float l = float.Parse(arr[2], CultureInfo.InvariantCulture);
                        bus.Reful(l);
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
            Console.WriteLine($"Bus: {bus.FuelQuantity:F2}");
        }
    }
}

