using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.IO;


namespace TransportHierarchy
{

    public enum FuelType
    {
        Petrol,
        Diesel,
        Electric,
        Hybrid,
        None
    }


    public struct TechnicalSpecs
    {
        public double Weight;
        public double Length;
        public FuelType FuelType;
        public int ProductionYear;

        public TechnicalSpecs(double weight, double length, FuelType fuelType, int productionYear)
        {
            Weight = weight;
            Length = length;
            FuelType = fuelType;
            ProductionYear = productionYear;
        }

        public override string ToString()
        {
            return $"Вес: {Weight}т, Длина: {Length}м, Топливо: {FuelType}, Год: {ProductionYear}";
        }
    }

    public interface IMovable
    {
        void Move();
        bool DoClone();
    }

    public interface IServiceable
    {
        void PerformMaintenance();
    }

    public abstract class TransportVehicle : IMovable, IComparable<TransportVehicle>, ICloneable
    {
        protected string manufacturer;
        protected int year;
        protected double maxSpeed;
        protected TechnicalSpecs specs;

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

        public TechnicalSpecs Specs
        {
            get => specs;
            set => specs = value;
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


        public int CompareTo(TransportVehicle other)
        {
            if (other == null) return 1;
            return this.maxSpeed.CompareTo(other.maxSpeed);
        }


        public virtual object Clone()
        {
            return this.MemberwiseClone();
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


    public partial class Automobile : TransportVehicle, IServiceable
    {
        private Engine engine;
        private int numberOfDoors;
        private string bodyType;
        private double price;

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

        public double Price
        {
            get => price;
            set => price = value;
        }

        public Automobile(string manufacturer, int year, double maxSpeed,
                         Engine engine, int numberOfDoors, string bodyType, double price)
            : base(manufacturer, year, maxSpeed)
        {
            this.engine = engine;
            this.numberOfDoors = numberOfDoors;
            this.bodyType = bodyType;
            this.price = price;
            this.specs = new TechnicalSpecs(1.5, 4.5, FuelType.Petrol, year);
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
    }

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

    public class Train : TransportVehicle, IServiceable
    {
        private List<Wagon> wagons;
        private string trainNumber;
        private int locomotivePower;
        private double price;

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

        public double Price
        {
            get => price;
            set => price = value;
        }

        public Train(string manufacturer, int year, double maxSpeed,
                    string trainNumber, int locomotivePower, double price)
            : base(manufacturer, year, maxSpeed)
        {
            this.trainNumber = trainNumber;
            this.locomotivePower = locomotivePower;
            this.wagons = new List<Wagon>();
            this.price = price;
            this.specs = new TechnicalSpecs(150, 200, FuelType.Electric, year);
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
            sb.Append($", Цена: {price:F2} руб.");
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
                      string trainNumber, int locomotivePower, double price,
                      bool hasWifi, bool hasRestaurant, string route)
            : base(manufacturer, year, maxSpeed, trainNumber, locomotivePower, price)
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


    public class TransportAgencyContainer
    {
        private List<TransportVehicle> vehicles;

        public TransportAgencyContainer()
        {
            vehicles = new List<TransportVehicle>();
        }


        public void AddVehicle(TransportVehicle vehicle)
        {
            if (vehicle != null)
            {
                vehicles.Add(vehicle);
                Console.WriteLine($" Добавлено: {vehicle.GetType().Name} - {vehicle.Manufacturer}");
            }
        }


        public bool RemoveVehicle(TransportVehicle vehicle)
        {
            if (vehicles.Remove(vehicle))
            {
                Console.WriteLine($" Удалено: {vehicle.GetType().Name} - {vehicle.Manufacturer}");
                return true;
            }
            Console.WriteLine(" Транспортное средство не найдено");
            return false;
        }


        public TransportVehicle GetVehicle(int index)
        {
            if (index >= 0 && index < vehicles.Count)
                return vehicles[index];
            return null;
        }


        public void SetVehicle(int index, TransportVehicle vehicle)
        {
            if (index >= 0 && index < vehicles.Count && vehicle != null)
            {
                vehicles[index] = vehicle;
            }
        }


        public List<TransportVehicle> GetAllVehicles()
        {
            return new List<TransportVehicle>(vehicles);
        }


        public int Count => vehicles.Count;


        public void PrintAll()
        {
            

            if (vehicles.Count == 0)
            {
                Console.WriteLine("  Агентство пусто!");
                return;
            }
            Console.WriteLine("================================================================");
            Console.WriteLine("|        СПИСОК ТРАНСПОРТНЫХ СРЕДСТВ В АГЕНТСТВЕ               |");
            Console.WriteLine("================================================================");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.WriteLine($"\n[{i + 1}] {vehicles[i]}");
            }
        }
    }


    public class TransportAgencyController
    {
        private TransportAgencyContainer container;

        public TransportAgencyController()
        {
            container = new TransportAgencyContainer();
        }

        public TransportAgencyController(TransportAgencyContainer container)
        {
            this.container = container;
        }


        public void AddVehicle(TransportVehicle vehicle)
        {
            container.AddVehicle(vehicle);
        }


        public double CalculateTotalPrice()
        {
            double total = 0;
            foreach (var vehicle in container.GetAllVehicles())
            {
                if (vehicle is Automobile auto)
                    total += auto.Price;
                else if (vehicle is Train train)
                    total += train.Price;
            }
            return total;
        }


        public List<Automobile> SortAutomobilesByFuelConsumption()
        {
            var automobiles = container.GetAllVehicles()
                .OfType<Automobile>()
                .OrderBy(a => a.Engine.FuelConsumption)
                .ToList();

            return automobiles;
        }


        public List<TransportVehicle> FindVehiclesBySpeedRange(double minSpeed, double maxSpeed)
        {
            return container.GetAllVehicles()
                .Where(v => v.MaxSpeed >= minSpeed && v.MaxSpeed <= maxSpeed)
                .ToList();
        }


        public List<TransportVehicle> GetVehiclesAlphabetically()
        {
            return container.GetAllVehicles()
                .OrderBy(v => v.Manufacturer)
                .ToList();
        }


        public void PrintStatistics()
        {
            var vehicles = container.GetAllVehicles();
            int autoCount = vehicles.OfType<Automobile>().Count();
            int trainCount = vehicles.OfType<Train>().Count();
            int expressCount = vehicles.OfType<Express>().Count();

            Console.WriteLine("\n===============================================================");
            Console.WriteLine("|                    СТАТИСТИКА АГЕНТСТВА                      |");
            Console.WriteLine("================================================================");
            Console.WriteLine($"  Всего транспортных средств: {vehicles.Count}");
            Console.WriteLine($"  - Автомобилей: {autoCount}");
            Console.WriteLine($"  - Поездов: {trainCount - expressCount}");
            Console.WriteLine($"  - Экспрессов: {expressCount}");
            Console.WriteLine($"  Общая стоимость: {CalculateTotalPrice():F2} руб.");
        }


        public void PrintContainer()
        {
            container.PrintAll();
        }

        public class Printer
        {
            public void IAmPrinting(TransportVehicle vehicle)
            {
                Console.WriteLine("\n================================================================");
                Console.WriteLine("| PRINTER: Полиморфный вывод информации об объекте              |");
                Console.WriteLine("=================================================================");

                if (vehicle is Express)
                {
                    Console.WriteLine("-> Обнаружен объект типа: Express (экспресс-поезд)");
                }
                else if (vehicle is Train)
                {
                    Console.WriteLine("-> Обнаружен объект типа: Train (поезд)");
                }
                else if (vehicle is Automobile)
                {
                    Console.WriteLine("-> Обнаружен объект типа: Automobile (автомобиль)");
                }

                Console.WriteLine("\n-> Информация об объекте:");
                Console.WriteLine(vehicle.ToString());

                IServiceable serviceable = vehicle as IServiceable;
                if (serviceable != null)
                {
                    Console.WriteLine("\n-> Объект поддерживает техобслуживание:");
                    serviceable.PerformMaintenance();
                }

                Console.WriteLine($"\n-> Стоимость эксплуатации: {vehicle.CalculateOperatingCost():F2} руб.\n");
            }
        }

        class Program
        {
            static void Main(string[] args)
            {


                TransportAgencyContainer container = new TransportAgencyContainer();
                TransportAgencyController controller = new TransportAgencyController(container);


                Console.WriteLine("═══ Создание транспортных средств ═══\n");

                Engine engine1 = new Engine("Бензиновый V6", 250, 9.5);
                Automobile car1 = new Automobile("Toyota", 2023, 180, engine1, 4, "Седан", 25000);

                Engine engine2 = new Engine("Дизельный I4", 150, 6.8);
                Automobile car2 = new Automobile("Volkswagen", 2021, 160, engine2, 4, "Универсал", 10000);

                Engine engine3 = new Engine("Электрический", 300, 0);
                Automobile car3 = new Automobile("Tesla", 2024, 250, engine3, 4, "Седан", 500000);

                Train train1 = new Train("Siemens", 2020, 160, "№123", 5000, 500000);
                train1.AddWagon(new Wagon(80, "Плацкарт", 1));
                train1.AddWagon(new Wagon(60, "Купе", 2));

                Train train2 = new Train("Bombardier", 2019, 140, "№456", 4500, 450000);
                train2.AddWagon(new Wagon(70, "Плацкарт", 1));

                Express express1 = new Express("Alstom", 2022, 250, "№777", 8000, 80000,
                                              true, true, "Минск-Москва");
                express1.AddWagon(new Wagon(70, "Бизнес-класс", 1));
                express1.AddWagon(new Wagon(65, "Эконом-класс", 2));

                
                controller.AddVehicle(car1);
                controller.AddVehicle(car2);
                controller.AddVehicle(car3);
                controller.AddVehicle(train1);
                controller.AddVehicle(train2);
                controller.AddVehicle(express1);

                
                controller.PrintContainer();

                
                controller.PrintStatistics();



                Console.WriteLine("\n═══ 1. Общая стоимость транспортных средств ═══");
                double totalPrice = controller.CalculateTotalPrice();
                Console.WriteLine($" Общая стоимость всех ТС: {totalPrice:N0} руб.");


                Console.WriteLine("\n═══ 2. Автомобили, отсортированные по расходу топлива ═══");
                var sortedAutos = controller.SortAutomobilesByFuelConsumption();
                foreach (var auto in sortedAutos)
                {
                    Console.WriteLine($"   {auto.Manufacturer} - расход: {auto.Engine.FuelConsumption} л/100км");
                }


                Console.WriteLine("\n═══ 3. Транспорт в диапазоне скорости 150-200 км/ч ═══");
                var vehiclesInRange = controller.FindVehiclesBySpeedRange(150, 200);
                foreach (var vehicle in vehiclesInRange)
                {
                    Console.WriteLine($"   {vehicle.Manufacturer} ({vehicle.GetType().Name}) - {vehicle.MaxSpeed} км/ч");
                }

                
                Console.WriteLine("\n\n===============================================================");
                Console.WriteLine("|          ДЕМОНСТРАЦИЯ ПЕРЕЧИСЛЕНИЙ И СТРУКТУР                  |");
                Console.WriteLine("==================================================================");

                Console.WriteLine("\n═══ Технические характеристики транспорта ═══");
                Console.WriteLine($"Tesla: {car3.Specs}");
                Console.WriteLine($"Поезд Siemens: {train1.Specs}");

                Console.WriteLine("\n═══ Типы топлива ═══");
                Console.WriteLine($"Toyota использует: {FuelType.Petrol}");
                Console.WriteLine($"Tesla использует: {FuelType.Electric}");
                Console.WriteLine($"Поезд использует: {FuelType.Electric}");
                Console.WriteLine($"{car1}");
            }
        }
    }
}