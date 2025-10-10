//Интерфейс по которому работают все транспорты
public interface IVehicle
{
    void Drive();
    void Refuel();
}

//Теперь же сами транспортные средства. Есть конструкторы для инициализации свойств.
public class Car : IVehicle
{
    public string Brand { get; }
    public string Model { get; }
    public string FuelType { get; }

    public Car(string brand, string model, string fuelType)
    {
        Brand = brand;
        Model = model;
        FuelType = fuelType;
    }

    public void Drive()
    {
        Console.WriteLine($"Автомобиль {Brand} {Model} едет на {FuelType}.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Автомобиль {Brand} {Model} заправляется {FuelType}.");
    }
}

public class Motorcycle : IVehicle
{
    public string Type { get; }
    public double EngineVolume { get; }

    public Motorcycle(string type, double engineVolume)
    {
        Type = type;
        EngineVolume = engineVolume;
    }

    public void Drive()
    {
        Console.WriteLine($"Мотоцикл типа {Type} с объемом двигателя {EngineVolume} л едет.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Мотоцикл типа {Type} заправляется бензином.");
    }
}

public class Truck : IVehicle
{
    public double LoadCapacity { get; }
    public int Axles { get; }

    public Truck(double loadCapacity, int axles)
    {
        LoadCapacity = loadCapacity;
        Axles = axles;
    }

    public void Drive()
    {
        Console.WriteLine($"Грузовик с грузоподъемностью {LoadCapacity} т и {Axles} осями едет.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Грузовик заправляется дизельным топливом.");
    }
}
// До этого 3 класса по стандарту, теперь же новое транспортное средство, тут автобус :')
public class Bus : IVehicle
{
    public int Capacity { get; }
    public string Type { get; }

    public Bus(int capacity, string type)
    {
        Capacity = capacity;
        Type = type;
    }

    public void Drive()
    {
        Console.WriteLine($"Автобус типа {Type} с вместимостью {Capacity} пассажиров едет.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Автобус заправляется дизельным топливом.");
    }
}

// Абстрактный класс фабрики по изготовлению врум врумов
public abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}

// Конкретные фабрики ну и те параметры, которые мы задавали при создания определенного транспорта
public class CarFactory : VehicleFactory
{
    private string _brand;
    private string _model;
    private string _fuelType;

    public CarFactory(string brand, string model, string fuelType)
    {
        _brand = brand;
        _model = model;
        _fuelType = fuelType;
    }

    public override IVehicle CreateVehicle()
    {
        return new Car(_brand, _model, _fuelType);
    }
}

public class MotorcycleFactory : VehicleFactory
{
    private string _type;
    private double _engineVolume;

    public MotorcycleFactory(string type, double engineVolume)
    {
        _type = type;
        _engineVolume = engineVolume;
    }

    public override IVehicle CreateVehicle()
    {
        return new Motorcycle(_type, _engineVolume);
    }
}

public class TruckFactory : VehicleFactory
{
    private double _loadCapacity;
    private int _axles;

    public TruckFactory(double loadCapacity, int axles)
    {
        _loadCapacity = loadCapacity;
        _axles = axles;
    }

    public override IVehicle CreateVehicle()
    {
        return new Truck(_loadCapacity, _axles);
    }
}

public class BusFactory : VehicleFactory
{
    private int _capacity;
    private string _type;

    public BusFactory(int capacity, string type)
    {
        _capacity = capacity;
        _type = type;
    }

    public override IVehicle CreateVehicle()
    {
        return new Bus(_capacity, _type);
    }
}

// Теперь же сам принцип работы программы 
public class Program
{
    public static void Main()
    {
        Console.WriteLine("Выберите тип транспорта: 1 - Автомобиль, 2 - Мотоцикл, 3 - Грузовик, 4 - Автобус");
        string choice = Console.ReadLine()!;

        VehicleFactory factory = null!;

        switch (choice)
        {
            case "1":
                Console.Write("Марка: ");
                string brand = Console.ReadLine()!;
                Console.Write("Модель: ");
                string model = Console.ReadLine()!;
                Console.Write("Тип топлива: ");
                string fuelType = Console.ReadLine()!;
                factory = new CarFactory(brand, model, fuelType);
                break;
            case "2":
                Console.Write("Тип мотоцикла (спортивный/туристический): ");
                string motoType = Console.ReadLine()!;
                Console.Write("Объем двигателя (л): ");
                double engineVolume = double.Parse(Console.ReadLine()!);
                factory = new MotorcycleFactory(motoType, engineVolume);
                break;
            case "3":
                Console.Write("Грузоподъемность (т): ");
                double loadCapacity = double.Parse(Console.ReadLine()!);
                Console.Write("Количество осей: ");
                int axles = int.Parse(Console.ReadLine()!);
                factory = new TruckFactory(loadCapacity, axles);
                break;
            case "4":
                Console.Write("Вместимость (пассажиры): ");
                int capacity = int.Parse(Console.ReadLine()!);
                Console.Write("Тип автобуса (городской/междугородний): ");
                string busType = Console.ReadLine()!;
                factory = new BusFactory(capacity, busType);
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                return;
        }

        IVehicle vehicle = factory.CreateVehicle();
        vehicle.Drive();
        vehicle.Refuel();
    }
}
