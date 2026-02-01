using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.IO;
using System.Diagnostics;


namespace TransportHierarchy
{
    

    
    public class TRexception : Exception
    {
        public DateTime Date { get; }

        public TRexception(string message) : base(message)
        {
            Date = DateTime.Now;
        }

        public TRexception(string message, Exception exception) : base(message, exception)
        {
            Date = DateTime.Now;
        }
    }

    
    public class InvalidVehicleDataException : ArgumentException
    {
        public string PropertyName { get; }
        public object InvalidValue { get; }

        public InvalidVehicleDataException(string propertyName, object invalidValue, string message)
            : base(message)
        {
            PropertyName = propertyName;
            InvalidValue = invalidValue;
        }
    }

    
    public class EngineException : TRexception
    {
        public string EngineType { get; }

        public EngineException(string engineType, string message) : base(message)
        {
            EngineType = engineType;
        }
    }

    
    public class ContainerOperationException : TRexception
    {
        public int AttemptedIndex { get; }
        public int ContainerSize { get; }

        public ContainerOperationException(int index, int size, string message) : base(message)
        {
            AttemptedIndex = index;
            ContainerSize = size;
        }

        public ContainerOperationException(int index, int size, string message, Exception innerException)
            : base(message, innerException)
        {
            AttemptedIndex = index;
            ContainerSize = size;
        }
    }

    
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
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidVehicleDataException("Manufacturer", value,
                        "Производитель не может быть пустым");
                }
                manufacturer = value;
            }
        }

        public int Year
        {
            get => year;
            set
            {
                if (value < 1886 || value > DateTime.Now.Year + 1)
                    throw new InvalidVehicleDataException("Year", value,
                        $"Год выпуска должен быть между 1886 и {DateTime.Now.Year + 1}");
                year = value;
            }
        }

        public double MaxSpeed
        {
            get => maxSpeed;
            set
            {
                if (value <= 0)
                    throw new InvalidVehicleDataException("MaxSpeed", value,
                        "Максимальная скорость должна быть положительной");
                maxSpeed = value;
            }
        }

        public TechnicalSpecs Specs
        {
            get => specs;
            set => specs = value;
        }

        protected TransportVehicle(string manufacturer, int year, double maxSpeed)
        {
            Manufacturer = manufacturer;
            Year = year;
            MaxSpeed = maxSpeed;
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

    // ============ ENGINE ============

    public sealed class Engine
    {
        private string type;
        private int power;
        private double fuelConsumption;

        public string Type
        {
            get => type;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new EngineException(value, "Тип двигателя не может быть пустым");
                type = value;
            }
        }

        public int Power
        {
            get => power;
            set
            {
                if (value <= 0)
                    throw new EngineException(type ?? "Unknown",
                        $"Мощность двигателя должна быть положительной, получено: {value}");
                power = value;
            }
        }

        public double FuelConsumption
        {
            get => fuelConsumption;
            set
            {
                if (value < 0)
                    throw new EngineException(type ?? "Unknown",
                        $"Расход топлива не может быть отрицательным, получено: {value}");
                fuelConsumption = value;
            }
        }

        public Engine(string type, int power, double fuelConsumption)
        {
            
            Debug.Assert(!string.IsNullOrEmpty(type), "Engine type cannot be null or empty");
            Debug.Assert(power > 0, "Engine power must be positive");
            Debug.Assert(fuelConsumption >= 0, "Fuel consumption cannot be negative");

            Type = type;
            Power = power;
            FuelConsumption = fuelConsumption;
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
            set => engine = value ?? throw new ArgumentNullException("Тип двигателя",
                "Двигатель не может быть null");
        }

        public int NumberOfDoors
        {
            get => numberOfDoors;
            set
            {
                if (value < 2 || value > 5)
                {
                    throw new InvalidVehicleDataException("NumberOfDoors", value,
                        "Количество дверей должно быть от 2 до 5");
                }
                numberOfDoors = value;
            }
        }

        public string BodyType
        {
            get => bodyType;
            set => bodyType = value;
        }

        public double Price
        {
            get => price;
            set
            {
                if (value < 0)
                    throw new InvalidVehicleDataException("Price", value,
                        "Цена не может быть отрицательной");
                price = value;
            }
        }

        public Automobile(string manufacturer, int year, double maxSpeed,
                         Engine engine, int numberOfDoors, string bodyType, double price)
            : base(manufacturer, year, maxSpeed)
        {
            Engine = engine;
            NumberOfDoors = numberOfDoors;
            BodyType = bodyType;
            Price = price;
            Specs = new TechnicalSpecs(1.5, 4.5, FuelType.Petrol, year);
        }

        public override void Move()
        {
            Console.WriteLine($"Автомобиль {manufacturer} едет по дороге со скоростью {maxSpeed} км/ч");
        }

        public override bool DoClone()
        {
            Console.WriteLine($"[НЕЯВНАЯ] DoClone() из TransportVehicle для {manufacturer}");
            return true;
        }

        public void PerformMaintenance()
        {
            Console.WriteLine($"Выполняется техобслуживание автомобиля {manufacturer}");
        }

    }

    // ============ WAGON ============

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
            Console.WriteLine($"[НЕЯВНАЯ] DoClone() из TransportVehicle для поезда {trainNumber}");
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
            if (vehicle == null)
            {
                throw new ArgumentNullException(nameof(vehicle),
                    "Попытка добавить null в контейнер");
            }

            vehicles.Add(vehicle);
            Console.WriteLine($"  Добавлено: {vehicle.GetType().Name} - {vehicle.Manufacturer}");
        }

        public bool RemoveVehicle(TransportVehicle vehicle)
        {
            if (vehicles.Remove(vehicle))
            {
                Console.WriteLine($"  Удалено: {vehicle.GetType().Name} - {vehicle.Manufacturer}");
                return true;
            }

            Console.WriteLine("   Транспортное средство не найдено");
            return false;
        }

        public TransportVehicle GetVehicle(int index)
        {
            if (index < 0 || index >= vehicles.Count)
            {
                throw new ContainerOperationException(index, vehicles.Count,
                    $"Индекс {index} выходит за границы контейнера (размер: {vehicles.Count})");
            }
            return vehicles[index];
        }

        public void SetVehicle(int index, TransportVehicle vehicle)
        {
            if (index < 0 || index >= vehicles.Count)
            {
                throw new ContainerOperationException(index, vehicles.Count,
                    $"Индекс {index} выходит за границы контейнера (размер: {vehicles.Count})");
            }

            if (vehicle == null)
            {
                throw new ArgumentNullException(nameof(vehicle),
                    "Попытка установить null в контейнер");
            }

            vehicles[index] = vehicle;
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

            Console.WriteLine("\n================================================================");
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

        public void PrintContainer()
        {
            container.PrintAll();
        }

        public void PrintStatistics()
        {
            var vehicles = container.GetAllVehicles();
            int autoCount = vehicles.OfType<Automobile>().Count();
            int trainCount = vehicles.OfType<Train>().Count();
            int expressCount = vehicles.OfType<Express>().Count();

            Console.WriteLine("\n================================================================");
            Console.WriteLine("|                    СТАТИСТИКА АГЕНТСТВА                       |");
            Console.WriteLine("================================================================");
            Console.WriteLine($"  Всего транспортных средств: {vehicles.Count}");
            Console.WriteLine($"  - Автомобилей: {autoCount}");
            Console.WriteLine($"  - Поездов: {trainCount - expressCount}");
            Console.WriteLine($"  - Экспрессов: {expressCount}");
            Console.WriteLine($"  Общая стоимость: {CalculateTotalPrice():F2} руб.");
        }

        
        public void DangerousOperation(int index)
        {
            try
            {
                var vehicle = container.GetVehicle(index);
                Console.WriteLine($"Получен элемент: {vehicle.Manufacturer}");
            }
            catch (ContainerOperationException ex)
            {
                Console.WriteLine($"   Обработка в DangerousOperation: {ex.Message}");

                throw;
            }
        }
    }

    

    class Program
    {
        static void Main(string[] args)
        {
            
            
            Console.WriteLine("   ЛАБОРАТОРНАЯ РАБОТА №6 - ОБРАБОТКА ИСКЛЮЧЕНИЙ");
            

            TransportAgencyContainer container = new TransportAgencyContainer();
            TransportAgencyController controller = new TransportAgencyController(container);

            
            try
            {
                

                
                Console.WriteLine("\nСоздание автомобиля с неверным годом ");
                try
                {
                    Engine engine1 = new Engine("Бензиновый V6", 250, 9.5);
                    Automobile car1 = new Automobile("Toyota", 1000, 180, engine1, 4, "Седан", 25000);
                }
                catch (InvalidVehicleDataException ex)
                {
                    Console.WriteLine($"  ОШИБКА InvalidVehicleDataException!");
                    Console.WriteLine($"  Свойство: {ex.PropertyName}");
                    Console.WriteLine($"  Неверное значение: {ex.InvalidValue}");
                    Console.WriteLine($"  Сообщение: {ex.Message}");

                }

                
                Console.WriteLine("\nСоздание двигателя с отрицательной мощностью");
                try
                {
                    Engine badEngine = new Engine("Дизельный", -100, 7.5);
                }
                catch (EngineException ex)
                {
                    Console.WriteLine($" ОШИБКА EngineException!");
                    Console.WriteLine($"  Тип двигателя: {ex.EngineType}");
                    Console.WriteLine($"  Сообщение: {ex.Message}");
                    Console.WriteLine($"  Дата: {ex.Date}");
                    
                }

                
                Console.WriteLine("\nУстановка null в качестве двигателя");
                try
                {
                    Engine engine2 = new Engine("Электрический", 300, 0);
                    Automobile car2 = new Automobile("Tesla", 2024, 250, engine2, 4, "Седан", 500000);
                    car2.Engine = null;
                }
                catch (ArgumentNullException ex)
                {
                    Console.WriteLine($" ОШИБКА ArgumentNullException!");
                    Console.WriteLine($"  Параметр: {ex.ParamName}");
                    Console.WriteLine($"  Сообщение: {ex.Message}");
                    
                }

                
                Console.WriteLine("\nСоздание корректных транспортных средств");

                Engine engine3 = new Engine("Бензиновый V6", 250, 9.5);
                Automobile car3 = new Automobile("Toyota", 2023, 180, engine3, 4, "Седан", 25000);
                

                Engine engine4 = new Engine("Дизельный I4", 150, 6.8);
                Automobile car4 = new Automobile("Volkswagen", 2021, 160, engine4, 4, "Универсал", 30000);
                

                Train train1 = new Train("Siemens", 2020, 160, "№123", 5000, 500000);
                
                train1.AddWagon(new Wagon(80, "Плацкарт", 1));

                controller.AddVehicle(car3);
                controller.AddVehicle(car4);
                controller.AddVehicle(train1);

                
                Console.WriteLine("\nДоступ к несуществующему индексу (с пробросом)");
                try
                {
                    controller.DangerousOperation(999);
                }
                catch (ContainerOperationException ex)
                {
                    Console.WriteLine($" ОШИБКА ContainerOperationException (поймана в Main)!");
                    Console.WriteLine($"  Попытка доступа к индексу: {ex.AttemptedIndex}");
                    Console.WriteLine($"  Размер контейнера: {ex.ContainerSize}");
                    Console.WriteLine($"  Сообщение: {ex.Message}");
                    
                    
                }

                
                Console.WriteLine("\nДеление на ноль");
                try
                {
                    int count = container.Count - 3;
                    int result = 100 / count;
                    Console.WriteLine($"Результат: {result}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($" ОШИБКА DivideByZeroException!");
                    Console.WriteLine($"  Сообщение: {ex.Message}");
                    Console.WriteLine($"  Метод: {ex.TargetSite}");
                    
                }

                
                Console.WriteLine("\nДемонстрация Debug.Assert");
                int[] testArray = new int[] {};
                
                Debug.Assert(testArray != null, "Array cannot be null");
                Debug.Assert(testArray.Length > 0, "Array must contain elements");

                if (Debugger.IsAttached)
                {
                    Console.WriteLine("  Отладчик подключен");
                }
                else
                {
                    Console.WriteLine("   Отладчик не подключен");
                }
                
                
                controller.PrintContainer();
                controller.PrintStatistics();


                
                Automobile car5 = new Automobile("AUDI", 1999, 320, null, 4, "Седан", 20000);
            }
            catch (InvalidVehicleDataException ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК InvalidVehicleDataException!");
                Console.WriteLine($"  Свойство: {ex.PropertyName}");
                Console.WriteLine($"  Значение: {ex.InvalidValue}");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                Console.WriteLine($"  StackTrace: {ex.StackTrace}");
                
            }
            catch (EngineException ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК EngineException!");
                Console.WriteLine($"  Тип двигателя: {ex.EngineType}");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                Console.WriteLine($"  Дата: {ex.Date}");
                
            }
            catch (ContainerOperationException ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК ContainerOperationException!");
                Console.WriteLine($"  Индекс: {ex.AttemptedIndex}");
                Console.WriteLine($"  Размер: {ex.ContainerSize}");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                
            }
            catch (TRexception ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК TRexception!");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                Console.WriteLine($"  Дата: {ex.Date}");
                
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК ArgumentNullException!");
                Console.WriteLine($"  Параметр: {ex.ParamName}");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК ArgumentException!");
                Console.WriteLine($"  Параметр: {ex.ParamName}");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК DivideByZeroException!");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                
            }
            catch (IOException ex)
            {
                Console.WriteLine($"\n ГЛОБАЛЬНЫЙ ОБРАБОТЧИК IOException!");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"\n УНИВЕРСАЛЬНЫЙ ОБРАБОТЧИК Exception!");
                Console.WriteLine($"  Тип: {ex.GetType().Name}");
                Console.WriteLine($"  Сообщение: {ex.Message}");
                Console.WriteLine($"  Источник: {ex.Source}");
                Console.WriteLine($"  Метод: {ex.TargetSite}");
                Console.WriteLine($"  StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"  InnerException: {ex.InnerException.Message}");
                }

                
            }
            finally
            {
                
                Console.WriteLine("   БЛОК FINALLY: Завершение работы программы");
                
                
            }


            Console.ReadKey();
        }
    }
}