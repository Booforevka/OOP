using System;
using System.Collections.Generic;
using System.Linq;
using TrainSystem;

namespace TrainSystem
{
    public partial class Train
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
            Console.WriteLine("Создание поезда через закрытый конструктор (метод-фабрика)");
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
            set
            {
                generalSeats = ValidateSeats(value);
                ValidateTotalSeats();
            }
        }

        public int CoupeSeats
        {
            get { return coupeSeats; }
            set
            {
                coupeSeats = ValidateSeats(value);
                ValidateTotalSeats();
            }
        }

        public int PlatzkartSeats
        {
            get { return platzkartSeats; }
            set
            {
                platzkartSeats = ValidateSeats(value);
                ValidateTotalSeats();
            }
        }

        public int LuxSeats
        {
            get { return luxSeats; }
            set
            {
                luxSeats = ValidateSeats(value);
                ValidateTotalSeats();
            }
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

        // Генерация уникального ID на основе хэша
        private int GenerateId()
        {
            int timeBasedId = (int)(DateTime.Now.Ticks & 0x7FFFFFFF); // Положительное число
            int dataHash = (trainNumber + destination).GetHashCode();

            return Math.Abs(timeBasedId ^ dataHash); 
        }
        public void GetSeatsInfo(ref int totalSeats, out int economySeats, out int premiumSeats)
        {
            totalSeats = TotalSeats;
            economySeats = generalSeats + platzkartSeats;
            premiumSeats = coupeSeats + luxSeats;
        }

        // Статический метод для вывода информации о классе
        public static void PrintClassInfo()
        {
            Console.WriteLine("\n=== Информация о классе Train ===");
            Console.WriteLine($"Количество созданных объектов: {objectCount}");
            Console.WriteLine($"Максимальное количество мест: {MAX_SEATS}");
            Console.WriteLine("==================================\n");
        }
    }
    public partial class Train
    {
        // Переопределение ToString
        public override string ToString()
        {
            return $"Поезд №{trainNumber} | ID: {id} | {destination} | " +
                   $"Отправление: {departureTime:hh\\:mm} | " +
                   $"Места - Общие: {generalSeats}, Купе: {coupeSeats}, " +
                   $"Плацкарт: {platzkartSeats}, Люкс: {luxSeats} | " +
                   $"Всего мест: {TotalSeats}";
        }

        // Переопределение Equals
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
                hash = hash * 23 + generalSeats.GetHashCode();
                hash = hash * 23 + coupeSeats.GetHashCode();
                hash = hash * 23 + platzkartSeats.GetHashCode();
                hash = hash * 23 + luxSeats.GetHashCode();
                return hash;
            }
        }
    }
}
class Program { 
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("-------------------------------------------------------------");
        Console.WriteLine("|         СИСТЕМА УПРАВЛЕНИЯ ПОЕЗДАМИ (TRAIN SYSTEM)        |");
        Console.WriteLine("-------------------------------------------------------------\n");

        // 1. Создание объектов разными конструкторами
        Console.WriteLine(" 1.СОЗДАНИЕ ОБЪЕКТОВ РАЗНЫМИ КОНСТРУКТОРАМИ\n");

        Train train1 = new Train();
        Console.WriteLine($"Конструктор без параметров: {train1}\n");

        Train train2 = new Train("Санкт-Петербург", "001", new TimeSpan(14, 30, 0),
                                60, 40, 50, 20);
        Console.WriteLine($"Конструктор с параметрами: {train2}\n");

        Train train3 = new Train("Казань", "045Б", 18, 45);
        Console.WriteLine($"Конструктор с параметрами по умолчанию: {train3}\n");

        Train train4 = Train.CreateSpecialTrain(9999, "Владивосток", "099Э");
        Console.WriteLine($"Закрытый конструктор (через фабрику): {train4}\n");

        // 2. Работа со свойствами
        Console.WriteLine(" 2. РАБОТА СО СВОЙСТВАМИ\n");

        train4.GeneralSeats = 80;
        train4.CoupeSeats = 40;
        train4.PlatzkartSeats = 60;
        train4.LuxSeats = 15;
        train4.DepartureTime = new TimeSpan(22, 15, 0);
        Console.WriteLine($"После изменения свойств: {train4}\n");

        // 3. Использование метода с ref и out
        Console.WriteLine(" 3. МЕТОД С REF И OUT ПАРАМЕТРАМИ\n");

        int total = 0;
        train2.GetSeatsInfo(ref total, out int economy, out int premium);
        Console.WriteLine($"Всего мест: {total}");
        Console.WriteLine($"Эконом класс (общие + плацкарт): {economy}");
        Console.WriteLine($"Премиум класс (купе + люкс): {premium}\n");

        // 4. Переопределение Equals и GetHashCode
        Console.WriteLine(" 4. СРАВНЕНИЕ ОБЪЕКТОВ \n");

        Train train5 = new Train("Санкт-Петербург", "001", new TimeSpan(14, 30, 0),
                                60, 40, 50, 20);
        Console.WriteLine($"train2 == train5: {train2.Equals(train5)}");
        Console.WriteLine($"Train number train2: {train2.TrainNumber}");
        Console.WriteLine($"Train number train5: {train5.TrainNumber}\n");

        // 5. Проверка типа объекта
        Console.WriteLine(" 5. ПРОВЕРКА ТИПА ОБЪЕКТА\n");

        Console.WriteLine($"train2 is Train: {train2 is Train}");
        Console.WriteLine($"Тип train2: {train2.GetType()}\n");

        // 6. Статический метод
        Train.PrintClassInfo();

        // 7. Создание массива объектов
        Console.WriteLine(" 6. СОЗДАНИЕ МАССИВА ПОЕЗДОВ\n");

        Train[] trains = new Train[]
        {
                new Train("Минск", "002", new TimeSpan(8, 30, 0), 70, 35, 45, 15),
                new Train("Минск", "015", new TimeSpan(16, 45, 0), 65, 40, 50, 20),
                new Train("Москва", "034", new TimeSpan(10, 15, 0), 80, 30, 60, 10),
                new Train("Гомель", "056", new TimeSpan(20, 0, 0), 90, 45, 70, 25),
                new Train("Брест", "078", new TimeSpan(22, 30, 0), 60, 35, 40, 18),
                new Train("Гродно", "091", new TimeSpan(3, 0, 0), 75, 38, 55, 12),
                new Train("Гродно", "103", new TimeSpan(19, 20, 0), 68, 32, 48, 14)
        };
        trains[1].Destination = "Москва";
        Console.WriteLine("Все поезда в системе:");
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {trains[i]}");
        }

        // 8. Задание А: Список поездов до заданного пункта
        Console.WriteLine("\n 7. ЗАДАНИЕ А: Поезда до заданного пункта назначения\n");

        string targetDestination = "Минск";
        Console.WriteLine($"Поезда, следующие до пункта '{targetDestination}':\n");

        var trainsToDestination = trains.Where(t => t.Destination == targetDestination).ToArray();

        if (trainsToDestination.Length > 0)
        {
            foreach (var train in trainsToDestination)
            {
                Console.WriteLine($"   {train}");
            }
        }
        else
        {
            Console.WriteLine($"  Поездов до {targetDestination} не найдено");
        }

        // 9. Задание Б: Список поездов до пункта после заданного часа
        Console.WriteLine("\n 8. ЗАДАНИЕ Б: Поезда до пункта после заданного часа\n");

        int afterHour = 9;
        Console.WriteLine($"Поезда до '{targetDestination}' после {afterHour}:00:\n");

        var trainsAfterTime = trains
            .Where(t => t.Destination == targetDestination && t.DepartureTime.Hours >= afterHour)
            .OrderBy(t => t.DepartureTime)
            .ToArray();

        if (trainsAfterTime.Length > 0)
        {
            foreach (var train in trainsAfterTime)
            {
                Console.WriteLine($"   {train}");
            }
        }
        else
        {
            Console.WriteLine($"  Поездов до {targetDestination} после {afterHour}:00 не найдено");
        }

        // 10. Анонимный тип
        Console.WriteLine("\n 9. СОЗДАНИЕ АНОНИМНОГО ТИПА\n");

        var anonymousTrain = new { Destination = "Минск", TrainNumber = 421, DepartureTime = new TimeSpan(14, 30, 0),GeneralSeats = 100, CoupeSeats = 20, PlatzkartSeats = 50, LuxSeats = 30,TotalSeats = 200};

        Console.WriteLine("Анонимный объект поезда:");
        Console.WriteLine($"  Пункт назначения: {anonymousTrain.Destination}");
        Console.WriteLine($"  Номер поезда: {anonymousTrain.TrainNumber}");
        Console.WriteLine($"  Время отправления: {anonymousTrain.DepartureTime:hh\\:mm}");
        Console.WriteLine($"  Общие места: {anonymousTrain.GeneralSeats}");
        Console.WriteLine($"  Купе: {anonymousTrain.CoupeSeats}");
        Console.WriteLine($"  Плацкарт: {anonymousTrain.PlatzkartSeats}");
        Console.WriteLine($"  Люкс: {anonymousTrain.LuxSeats}");
        Console.WriteLine($"  Всего мест: {anonymousTrain.TotalSeats}");
        Console.WriteLine($"  Тип: {anonymousTrain.GetType()}");

        // Финальная статистика
        Console.WriteLine("\n" + new string('═', 62));
        Train.PrintClassInfo();

    }
}


