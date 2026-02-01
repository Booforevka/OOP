using System;
using System.Collections.Generic;
using System.Text;

namespace TransportHierarchy
{

    public interface IMovable
    {
        void Move();
        bool DoClone();
    }

    
    public interface IServiceable
    {
        void PerformMaintenance();
    }

    
    public abstract class TransportVehicle : IMovable
    {
        protected string manufacturer;
        protected int year;
        protected double maxSpeed;

        public string Manufacturer
        {
            get => manufacturer;
            set => manufacturer = value;
        }

        public int Year
        {
            get => year;
            set => year = value;
        }

        public double MaxSpeed
        {
            get => maxSpeed;
            set => maxSpeed = value;
        }

        protected TransportVehicle(string manufacturer, int year, double maxSpeed)
        {
            this.manufacturer = manufacturer;
            this.year = year;
            this.maxSpeed = maxSpeed;
        }

        
        public abstract void Move();
        public abstract bool DoClone();
        bool IMovable.DoClone()
        {
            Console.WriteLine($"[ЯВНАЯ] DoClone() из интерфейса IMovable...");
            return false;
        }

        public virtual double CalculateOperatingCost()
        {
            return maxSpeed * 10.0;
        }

        public override string ToString()
        {
            return $"[{GetType().Name}] Производитель: {manufacturer}, Год: {year}, Макс. скорость: {maxSpeed} км/ч";
        }
    }

    
    public sealed class Engine
    {
        private string type;
        private int power;
        private double fuelConsumption;

        public string Type
        {
            get => type;
            set => type = value;
        }

        public int Power
        {
            get => power;
            set => power = value;
        }

        public double FuelConsumption
        {
            get => fuelConsumption;
            set => fuelConsumption = value;
        }

        public Engine(string type, int power, double fuelConsumption)
        {
            this.type = type;
            this.power = power;
            this.fuelConsumption = fuelConsumption;
        }

        
        public override string ToString()
        {
            return $"Двигатель: {type}, Мощность: {power} л.с., Расход: {fuelConsumption} л/100км";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Engine other = (Engine)obj;
            return type == other.type &&
                   power == other.power &&
                   Math.Abs(fuelConsumption - other.fuelConsumption) < 0.001;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (type?.GetHashCode() ?? 0);
                hash = hash * 23 + power.GetHashCode();
                hash = hash * 23 + fuelConsumption.GetHashCode();
                return hash;
            }
        }
    }

    
    public class Automobile : TransportVehicle, IServiceable
    {
        private Engine engine;
        private int numberOfDoors;
        private string bodyType;

        public Engine Engine
        {
            get => engine;
            set => engine = value;
        }

        public int NumberOfDoors
        {
            get => numberOfDoors;
            set => numberOfDoors = value;
        }

        public string BodyType
        {
            get => bodyType;
            set => bodyType = value;
        }

        public Automobile(string manufacturer, int year, double maxSpeed,
                         Engine engine, int numberOfDoors, string bodyType)
            : base(manufacturer, year, maxSpeed)
        {
            this.engine = engine;
            this.numberOfDoors = numberOfDoors;
            this.bodyType = bodyType;
        }

        public override void Move()
        {
            Console.WriteLine($"Автомобиль {manufacturer} едет по дороге со скоростью {maxSpeed} км/ч");
        }

        public override bool DoClone()
        {
            Console.WriteLine($"  [НЕЯВНАЯ] DoClone() из абстрактного класса TransportVehicle для {manufacturer}");
            return true;
        }

        public void PerformMaintenance()
        {
            Console.WriteLine($"Выполняется техобслуживание автомобиля {manufacturer}");
        }

        public override double CalculateOperatingCost()
        {
            return base.CalculateOperatingCost() + (engine.FuelConsumption * 50);
        }

        public override string ToString()
        {
            return base.ToString() + $", Кузов: {bodyType}, Двери: {numberOfDoors}, {engine}";
        }
    }

    // Композиционный класс - Вагон
    public class Wagon
    {
        private int capacity;
        private string wagonType;
        private int wagonNumber;

        public int Capacity
        {
            get => capacity;
            set => capacity = value;
        }

        public string WagonType
        {
            get => wagonType;
            set => wagonType = value;
        }

        public int WagonNumber
        {
            get => wagonNumber;
            set => wagonNumber = value;
        }

        public Wagon(int capacity, string wagonType, int wagonNumber)
        {
            this.capacity = capacity;
            this.wagonType = wagonType;
            this.wagonNumber = wagonNumber;
        }

        public override string ToString()
        {
            return $"Вагон №{wagonNumber}: {wagonType}, Вместимость: {capacity} пассажиров";
        }
    }

    // Класс Поезд
    public class Train : TransportVehicle, IServiceable
    {
        private List<Wagon> wagons;
        private string trainNumber;
        private int locomotivePower;

        public string TrainNumber
        {
            get => trainNumber;
            set => trainNumber = value;
        }

        public int LocomotivePower
        {
            get => locomotivePower;
            set => locomotivePower = value;
        }

        public Train(string manufacturer, int year, double maxSpeed,
                    string trainNumber, int locomotivePower)
            : base(manufacturer, year, maxSpeed)
        {
            this.trainNumber = trainNumber;
            this.locomotivePower = locomotivePower;
            this.wagons = new List<Wagon>();
        }

        public void AddWagon(Wagon wagon)
        {
            wagons.Add(wagon);
        }

        public int GetTotalCapacity()
        {
            int total = 0;
            foreach (var wagon in wagons)
            {
                total += wagon.Capacity;
            }
            return total;
        }

        public override void Move()
        {
            Console.WriteLine($"Поезд {trainNumber} движется по рельсам со скоростью {maxSpeed} км/ч");
        }

        public override bool DoClone()
        {
            Console.WriteLine($"[НЕЯВНАЯ]DoClone() из TransportVehicle для поезда {trainNumber}");
            return true;
        }
        public void PerformMaintenance()
        {
            Console.WriteLine($"Выполняется техобслуживание поезда {trainNumber}");
        }

        public override double CalculateOperatingCost()
        {
            return base.CalculateOperatingCost() + (locomotivePower * 5) + (wagons.Count * 100);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString());
            sb.Append($", Номер поезда: {trainNumber}, Мощность локомотива: {locomotivePower} кВт");
            sb.Append($", Вагонов: {wagons.Count}, Общая вместимость: {GetTotalCapacity()}");
            return sb.ToString();
        }
    }


    public class Express : Train
    {
        private bool hasWifi;
        private bool hasRestaurant;
        private string route;

        public bool HasWifi
        {
            get => hasWifi;
            set => hasWifi = value;
        }

        public bool HasRestaurant
        {
            get => hasRestaurant;
            set => hasRestaurant = value;
        }

        public string Route
        {
            get => route;
            set => route = value;
        }

        public Express(string manufacturer, int year, double maxSpeed,
                      string trainNumber, int locomotivePower,
                      bool hasWifi, bool hasRestaurant, string route)
            : base(manufacturer, year, maxSpeed, trainNumber, locomotivePower)
        {
            this.hasWifi = hasWifi;
            this.hasRestaurant = hasRestaurant;
            this.route = route;
        }

        public override void Move()
        {
            Console.WriteLine($"Экспресс {TrainNumber} мчится по маршруту {route} со скоростью {maxSpeed} км/ч");
        }

        public override double CalculateOperatingCost()
        {
            double cost = base.CalculateOperatingCost();
            if (hasWifi) cost += 500;
            if (hasRestaurant) cost += 1000;
            return cost;
        }

        public override string ToString()
        {
            return base.ToString() + $", Маршрут: {route}, WiFi: {(hasWifi ? "Да" : "Нет")}, " +
                   $"Ресторан: {(hasRestaurant ? "Да" : "Нет")}";
        }
    }

    // Класс Printer для полиморфного вывода
    public class Printer
    {
        public void IAmPrinting(TransportVehicle vehicle)
        {
            Console.WriteLine("\n================================================================");
            Console.WriteLine("| PRINTER: Полиморфный вывод информации об объекте              |");
            Console.WriteLine("=================================================================");

            // Определение типа с использованием is
            if (vehicle is Express)
            {
                Console.WriteLine("→ Обнаружен объект типа: Express (экспресс-поезд)");
            }
            else if (vehicle is Train)
            {
                Console.WriteLine("→ Обнаружен объект типа: Train (поезд)");
            }
            else if (vehicle is Automobile)
            {
                Console.WriteLine("→ Обнаружен объект типа: Automobile (автомобиль)");
            }

            Console.WriteLine("\n→ Информация об объекте:");
            Console.WriteLine(vehicle.ToString());

            // Использование as для безопасного приведения
            IServiceable serviceable = vehicle as IServiceable;
            if (serviceable != null)
            {
                Console.WriteLine("\n→ Объект поддерживает техобслуживание:");
                serviceable.PerformMaintenance();
            }

            Console.WriteLine($"\n→ Стоимость эксплуатации: {vehicle.CalculateOperatingCost():F2} руб.\n");
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("====================================================================");
            Console.WriteLine("|    ДЕМОНСТРАЦИЯ ИЕРАРХИИ КЛАССОВ ТРАНСПОРТНЫХ СРЕДСТВ             |");
            Console.WriteLine("=====================================================================\n");

            
            Engine engine1 = new Engine("Бензиновый V6", 250, 9.5);
            Automobile car = new Automobile("Toyota", 2023, 180, engine1, 4, "Седан");

            Train train = new Train("Siemens", 2020, 160, "№123", 5000);
            train.AddWagon(new Wagon(80, "Плацкарт", 1));
            train.AddWagon(new Wagon(60, "Купе", 2));
            train.AddWagon(new Wagon(40, "СВ", 3));

            Express express = new Express("Alstom", 2022, 250, "№777", 8000,
                                         true, true, "Минск-Москва");
            express.AddWagon(new Wagon(70, "Бизнес-класс", 1));
            express.AddWagon(new Wagon(65, "Эконом-класс", 2));

            
            Console.WriteLine("═══ 1. Вызов методов через ссылки на объекты ═══\n");
            car.Move();
            train.Move();
            express.Move();

            
            Console.WriteLine("\n═══ 2. Демонстрация разной реализации DoClone() ═══\n");

            Console.WriteLine("--- Автомобиль ---");
            car.DoClone();
            ((IMovable)car).DoClone(); 

            Console.WriteLine("\n--- Поезд ---");
            train.DoClone();
            ((IMovable)train).DoClone();

            // Работа через ссылки на абстрактный класс
            Console.WriteLine("\n═══ 3. Работа через ссылки на абстрактный класс ═══\n");
            TransportVehicle[] vehicles = { car, train, express };

            foreach (var vehicle in vehicles)
            {
                Console.WriteLine($"→ {vehicle.GetType().Name}:");
                vehicle.Move();

                
                if (vehicle is IServiceable)
                {
                    Console.WriteLine("  ✓ Поддерживает техобслуживание");
                }
            }

            
            Console.WriteLine("\n═══ 4. Работа через интерфейс IMovable ═══\n");
            IMovable[] movableObjects = { car, train, express };

            foreach (var movable in movableObjects)
            {
                // Использование оператора as
                TransportVehicle vehicle = movable as TransportVehicle;
                if (vehicle != null)
                {
                    Console.WriteLine($"→ Объект типа {vehicle.GetType().Name} реализует IMovable");
                }
            }

            
            Console.WriteLine("\n═══ 5. Демонстрация ToString() для всех объектов ═══\n");
            Console.WriteLine(car.ToString());
            Console.WriteLine(train.ToString());
            Console.WriteLine(express.ToString());

            
            Console.WriteLine("\n═══ 6. Демонстрация методов Object для Engine ═══\n");
            Engine engine2 = new Engine("Бензиновый V6", 250, 9.5);
            Console.WriteLine($"engine1.ToString(): {engine1.ToString()}");
            Console.WriteLine($"engine1.Equals(engine2): {engine1.Equals(engine2)}");
            Console.WriteLine($"engine1.GetHashCode(): {engine1.GetHashCode()}");
            Console.WriteLine($"engine2.GetHashCode(): {engine2.GetHashCode()}");

            
            Console.WriteLine("\n═══ 7. Использование класса Printer с полиморфизмом ═══");
            Printer printer = new Printer();

            TransportVehicle[] allVehicles = { car, train, express };

            foreach (var vehicle in allVehicles)
            {
                printer.IAmPrinting(vehicle);
            }


            Console.ReadKey();
        }
    }
}