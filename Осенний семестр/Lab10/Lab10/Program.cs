using System;
using System.Collections.Generic;
using System.Linq;
using TrainSystem;

namespace TrainSystem
{
    public partial class Train : IComparable<Train>
    {
        private const int MAX_SEATS = 1000;
        private static int objectCount = 0;
        private readonly int id;

        private string destination;
        private string trainNumber;
        private TimeSpan departureTime;
        private int generalSeats;
        private int coupeSeats;
        private int platzkartSeats;
        private int luxSeats;

        static Train()
        {
            Console.WriteLine("Статический конструктор: Класс Train инициализирован");
            Console.WriteLine($"Максимальное количество мест в поезде: {MAX_SEATS}");
        }

        public Train()
        {
            destination = "Не указан";
            trainNumber = "000";
            departureTime = new TimeSpan(0, 0, 0);
            generalSeats = 0;
            coupeSeats = 0;
            platzkartSeats = 0;
            luxSeats = 0;
            id = GenerateId();
            objectCount++;
        }

        public Train(string destination, string trainNumber, TimeSpan departureTime,
                     int generalSeats, int coupeSeats, int platzkartSeats, int luxSeats)
        {
            this.destination = ValidateDestination(destination);
            this.trainNumber = ValidateTrainNumber(trainNumber);
            this.departureTime = departureTime;
            this.generalSeats = ValidateSeats(generalSeats);
            this.coupeSeats = ValidateSeats(coupeSeats);
            this.platzkartSeats = ValidateSeats(platzkartSeats);
            this.luxSeats = ValidateSeats(luxSeats);
            ValidateTotalSeats();
            id = GenerateId();
            objectCount++;
        }

        public Train(string destination = "Минск", string trainNumber = "512",
                     int hour = 2, int minute = 30)
        {
            this.destination = ValidateDestination(destination);
            this.trainNumber = ValidateTrainNumber(trainNumber);
            this.departureTime = new TimeSpan(hour, minute, 0);
            this.generalSeats = 50;
            this.coupeSeats = 30;
            this.platzkartSeats = 40;
            this.luxSeats = 10;
            id = GenerateId();
            objectCount++;
        }

        private Train(int id, string destination, string trainNumber)
        {
            this.id = id;
            this.destination = destination;
            this.trainNumber = trainNumber;
            this.departureTime = new TimeSpan(0, 0, 0);
            this.generalSeats = 0;
            this.coupeSeats = 0;
            this.platzkartSeats = 0;
            this.luxSeats = 0;
            objectCount++;
        }

        public static Train CreateSpecialTrain(int customId, string destination, string trainNumber)
        {
            return new Train(customId, destination, trainNumber);
        }

        
        public string Destination
        {
            get { return destination; }
            set { destination = ValidateDestination(value); }
        }

        public string TrainNumber
        {
            get { return trainNumber; }
            set { trainNumber = ValidateTrainNumber(value); }
        }

        public TimeSpan DepartureTime
        {
            get { return departureTime; }
            set { departureTime = value; }
        }

        public int GeneralSeats
        {
            get { return generalSeats; }
            set { generalSeats = ValidateSeats(value); ValidateTotalSeats(); }
        }

        public int CoupeSeats
        {
            get { return coupeSeats; }
            set { coupeSeats = ValidateSeats(value); ValidateTotalSeats(); }
        }

        public int PlatzkartSeats
        {
            get { return platzkartSeats; }
            set { platzkartSeats = ValidateSeats(value); ValidateTotalSeats(); }
        }

        public int LuxSeats
        {
            get { return luxSeats; }
            set { luxSeats = ValidateSeats(value); ValidateTotalSeats(); }
        }

        public int Id
        {
            get { return id; }
        }

        public int TotalSeats
        {
            get { return generalSeats + coupeSeats + platzkartSeats + luxSeats; }
        }

        private string ValidateDestination(string dest)
        {
            if (string.IsNullOrWhiteSpace(dest))
                throw new ArgumentException("Пункт назначения не может быть пустым");
            return dest.Trim();
        }

        private string ValidateTrainNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Номер поезда не может быть пустым");
            return number.Trim();
        }

        private int ValidateSeats(int seats)
        {
            if (seats < 0)
                throw new ArgumentException("Количество мест не может быть отрицательным");
            return seats;
        }

        private void ValidateTotalSeats()
        {
            if (TotalSeats > MAX_SEATS)
                throw new ArgumentException($"Общее количество мест превышает максимум ({MAX_SEATS})");
        }

        private int GenerateId()
        {
            int timeBasedId = (int)(DateTime.Now.Ticks & 0x7FFFFFFF);
            int dataHash = (trainNumber + destination).GetHashCode();
            return Math.Abs(timeBasedId ^ dataHash);
        }

        public void GetSeatsInfo(ref int totalSeats, out int economySeats, out int premiumSeats)
        {
            totalSeats = TotalSeats;
            economySeats = generalSeats + platzkartSeats;
            premiumSeats = coupeSeats + luxSeats;
        }

        public static void PrintClassInfo()
        {
            Console.WriteLine("\nИнформация о классе Train");
            Console.WriteLine($"Количество созданных объектов: {objectCount}");
            Console.WriteLine($"Максимальное количество мест: {MAX_SEATS}");
            
        }

        
        public int CompareTo(Train other)
        {
            if (other == null) return 1;
            return this.DepartureTime.CompareTo(other.DepartureTime);
        }

        public override string ToString()
        {
            return $"Поезд №{trainNumber} | {destination} | " +
                   $"Отправление: {departureTime:hh\\:mm} | " +
                   $"Места: О-{generalSeats}, К-{coupeSeats}, П-{platzkartSeats}, Л-{luxSeats} | " +
                   $"Всего: {TotalSeats}";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Train other = (Train)obj;
            return trainNumber == other.trainNumber &&
                   destination == other.destination &&
                   departureTime == other.departureTime;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (trainNumber?.GetHashCode() ?? 0);
                hash = hash * 23 + (destination?.GetHashCode() ?? 0);
                hash = hash * 23 + departureTime.GetHashCode();
                return hash;
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        

        
        
        Console.WriteLine("ЗАДАНИЕ 1");
        

        string[] months = { "June", "July", "May", "December", "January",
                           "February", "March", "April", "August",
                           "September", "October", "November" };

        
        int count = 5;
        var monthsWithLengthN = months.Where(m => m.Length == count);
        Console.WriteLine($"Месяцы с длиной {count}:");
        foreach (var month in monthsWithLengthN)
            Console.WriteLine($"{month}");

        
        string[] summerMonths = { "June", "July", "August" };
        string[] winterMonths = { "December", "January", "February" };
        var sumwinmonths = months.Where(m => summerMonths.Contains(m) || winterMonths.Contains(m));
        Console.WriteLine("\nЛетние и зимние месяцы:");
        foreach (var month in sumwinmonths)
            Console.WriteLine($"{month}");

        
        var monthsOrdered = months.OrderBy(m => m);
        Console.WriteLine("\nМесяцы в алфавитном порядке:");
        foreach (var month in monthsOrdered)
            Console.WriteLine($"{month}");

        
        var monthsWithU = months.Where(m => m.Contains('u') && m.Length >= 4);
        Console.WriteLine($"\nМесяцы с буквой 'u' и длиной >= 4:");
        Console.WriteLine($"Количество: {monthsWithU.Count()}");
        foreach (var month in monthsWithU)
            Console.WriteLine($"{month}");

        Console.WriteLine("\nЗадание 2 и 3");

        List<Train> trains = new List<Train>
        {
            new Train("Минск", "001А", new TimeSpan(6, 30, 0), 80, 40, 60, 20),
            new Train("Витебск", "002Б", new TimeSpan(8, 15, 0), 70, 35, 50, 15),
            new Train("Могилёв", "003В", new TimeSpan(14, 20, 0), 90, 45, 70, 25),
            new Train("Минск", "004Г", new TimeSpan(10, 45, 0), 60, 30, 40, 10),
            new Train("Лида", "005Д", new TimeSpan(18, 30, 0), 100, 50, 80, 30),
            new Train("Брест", "006Е", new TimeSpan(20, 10, 0), 85, 42, 65, 18),
            new Train("Минск", "007Ж", new TimeSpan(7, 00, 0), 75, 38, 55, 12),
            new Train("Гродно", "008З", new TimeSpan(22, 45, 0), 110, 55, 90, 35),
            new Train("Гродно", "009И", new TimeSpan(16, 30, 0), 65, 32, 48, 15),
            new Train("Гомель", "010К", new TimeSpan(12, 00, 0), 70, 35, 50, 20),
            new Train("Витебск", "011Л", new TimeSpan(9, 20, 0), 80, 40, 60, 20),
            new Train("Белосток", "012М", new TimeSpan(5, 45, 0), 68, 34, 52, 16)
        };

        Console.WriteLine("Всего создано поездов: " + trains.Count);
        Console.WriteLine("\nПервые 3 поезда из коллекции:");
        trains.Take(3).ToList().ForEach(t => Console.WriteLine($"  {t}"));
        
        string targetDestination = "Гродно";
        Console.WriteLine($"Список поездов до '{targetDestination}':");

        var trainsToDestinationQuery = from t in trains
                                       where t.Destination.ToLower() == targetDestination.ToLower()
                                       select t;

        foreach (var train in trainsToDestinationQuery)
            Console.WriteLine($"{train}");

        TimeSpan afterTime = new TimeSpan(8, 0, 0);
        Console.WriteLine($"\nПоезда до '{targetDestination}' после {afterTime:hh\\:mm}:");


        var trainsAfterTime = from t in trains where t.Destination.ToLower() == targetDestination.ToLower() && t.DepartureTime >= afterTime select t;

        foreach (var train in trainsAfterTime)
            Console.WriteLine($"{train}");

        
        Console.WriteLine("\nМаксимальный поезд по количеству мест:");
        var maxSeatsTrain = trains.OrderByDescending(t => t.TotalSeats).First();
        Console.WriteLine($"{maxSeatsTrain}");
        Console.WriteLine($"     (Всего мест: {maxSeatsTrain.TotalSeats})");

        
        Console.WriteLine("\nПоследние 5 поездов по времени отправления:");
        var lastFiveTrains = trains.OrderByDescending(t => t.DepartureTime).Take(5);
        foreach (var train in lastFiveTrains)
            Console.WriteLine($"{train}");

        
        Console.WriteLine("\nПоезда, упорядоченные по пункту назначения:");
        var trainsByDestination = trains.OrderBy(t => t.Destination).ThenBy(t => t.DepartureTime);
        foreach (var train in trainsByDestination)
            Console.WriteLine($"{train}");

        Console.WriteLine("Запрос: группировка поездов по назначению, фильтрация,");
        Console.WriteLine("        агрегирование, проекция, упорядочивание, разбиение\n");

        var complexQuery = trains
            .Where(t => t.TotalSeats > 150)                        
            .GroupBy(t => t.Destination)                           
            .Where(g => g.Count() > 0)                             
            .Select(g => new                                       
            {
                Destination = g.Key,
                TrainCount = g.Count(),                           
                TotalSeats = g.Sum(t => t.TotalSeats),            
                AvgSeats = g.Average(t => t.TotalSeats),          
                FirstDeparture = g.Min(t => t.DepartureTime),     
                Trains = g.OrderBy(t => t.DepartureTime).ToList() 
            })
            .OrderByDescending(x => x.TotalSeats)                  
            .Take(3);                                              

        foreach (var group in complexQuery)
        {
            Console.WriteLine($"{group.Destination} ");
            Console.WriteLine($"Кол-во поездов: {group.TrainCount}");
            Console.WriteLine($"Общее кол-во мест: {group.TotalSeats}");
            Console.WriteLine($"Среднее кол-во мест: {group.AvgSeats:F1}");
            Console.WriteLine($"Первое отправление: {group.FirstDeparture:hh\\:mm}");
            Console.WriteLine($" Поезда:");
            foreach (var train in group.Trains)
                Console.WriteLine($"{train}");
            Console.WriteLine("\n");
        }

    
    
        var platforms = new List<(string Destination, int Platform, string Status)>
        {
            ("Минск", 1, "Активна"),
            ("Витебск", 2, "Активна"),
            ("Казань", 3, "Активна"),
            ("Лида", 4, "Ремонт"),
            ("Гродно", 5, "Активна"),
            ("Гомель", 6, "Активна"),
            ("Могилёв", 7, "Активна"),
            ("Брест", 8, "Активна")
        };

        Console.WriteLine("Поезда с информацией о платформах (JOIN):\n");

        var trainsWithPlatforms = trains.Join(
            platforms,
            train => train.Destination,
            platform => platform.Destination,
            (train, platform) => new
            {
                train.TrainNumber,
                train.Destination,
                train.DepartureTime,
                train.TotalSeats,
                Platform = platform.Platform,
                Status = platform.Status
            }
        ).OrderBy(x => x.Platform);

        foreach (var item in trainsWithPlatforms)
        {
            Console.WriteLine($"  Поезд {item.TrainNumber} -> {item.Destination,-18} | " +
                            $"Платформа {item.Platform} ({item.Status,-7}) | " +
                            $"Отправление {item.DepartureTime:hh\\:mm} | " +
                            $"Мест: {item.TotalSeats}");
        }

        
        Console.WriteLine("\nСтатистика по платформам:\n");
        var platformStats = trainsWithPlatforms
            .GroupBy(x => new { x.Platform, x.Status })
            .Select(g => new
            {
                g.Key.Platform,
                g.Key.Status,
                TrainsCount = g.Count(),
                TotalSeats = g.Sum(x => x.TotalSeats)
            })
            .OrderBy(x => x.Platform);

        foreach (var stat in platformStats)
        {
            Console.WriteLine($"  Платформа {stat.Platform} ({stat.Status}): " +
                            $"{stat.TrainsCount} поезд(ов), {stat.TotalSeats} мест");
        }

        Console.WriteLine("Уникальные пункты назначения:");
        var uniqueDestinations = trains.Select(t => t.Destination).Distinct().OrderBy(d => d);
        Console.WriteLine($"  {string.Join(", ", uniqueDestinations)}");

        
        bool hasLargeTrains = trains.Any(t => t.TotalSeats > 200);
        Console.WriteLine($"{hasLargeTrains}");


        bool allHaveMinSeats = trains.All(t => t.TotalSeats >= 100);
        Console.WriteLine($"{allHaveMinSeats}");

        var firstMoscowTrain = trains.FirstOrDefault(t => t.Destination == "Минск");
        Console.WriteLine($"\nПервый поезд до Минск: {firstMoscowTrain?.TrainNumber ?? "не найден"}");


        Console.WriteLine("Нажмите любую клавишу");
        Console.ReadKey();
    }
}