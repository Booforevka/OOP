using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;

namespace TransportSerialization
{
    #region Transport Classes with Serialization Attributes

    [Serializable]
    [DataContract]
    public class Engine
    {
        [DataMember]
        private string type;

        [DataMember]
        private int power;

        [DataMember]
        private double fuelConsumption;

        [XmlAttribute]
        public string Type { get => type; set => type = value; }

        [XmlAttribute]
        public int Power { get => power; set => power = value; }

        [XmlAttribute]
        public double FuelConsumption { get => fuelConsumption; set => fuelConsumption = value; }

        public Engine() { }

        public Engine(string type, int power, double fuelConsumption)
        {
            this.type = type;
            this.power = power;
            this.fuelConsumption = fuelConsumption;
        }

        public override string ToString()
        {
            return $"Двигатель: {type}, {power} лс, {fuelConsumption} Л/100км";
        }
    }

    [Serializable]
    [DataContract]
    [XmlInclude(typeof(Train))]
    [XmlInclude(typeof(Express))]
    public abstract class TransportVehicle
    {
        [DataMember]
        protected string manufacturer;

        [DataMember]
        protected int year;

        [DataMember]
        protected double maxSpeed;

        
        [NonSerialized]
        [XmlIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        protected string internalCode = "INTERNAL-CODE-SECRET";

        [XmlAttribute]
        public string Manufacturer { get => manufacturer; set => manufacturer = value; }

        [XmlAttribute]
        public int Year { get => year; set => year = value; }

        [XmlAttribute]
        public double MaxSpeed { get => maxSpeed; set => maxSpeed = value; }

        public TransportVehicle() { }

        protected TransportVehicle(string manufacturer, int year, double maxSpeed)
        {
            this.manufacturer = manufacturer;
            this.year = year;
            this.maxSpeed = maxSpeed;
        }

        public override string ToString()
        {
            return $"[{GetType().Name}] {manufacturer}, {year}, Max Speed: {maxSpeed} km/h";
        }

        [OnSerializing]
        internal void OnSerializingMethod(StreamingContext context)
        {
            Console.WriteLine($"  [OnSerializing] {GetType().Name} - {manufacturer}");
        }

        [OnSerialized]
        internal void OnSerializedMethod(StreamingContext context)
        {
            Console.WriteLine($"  [OnSerialized] {GetType().Name} - {manufacturer}");
        }

        [OnDeserializing]
        internal void OnDeserializingMethod(StreamingContext context)
        {
            Console.WriteLine($"  [OnDeserializing] {GetType().Name}");
        }

        [OnDeserialized]
        internal void OnDeserializedMethod(StreamingContext context)
        {
            Console.WriteLine($"  [OnDeserialized] {GetType().Name} - {manufacturer}");
        }
    }

    [Serializable]
    [DataContract]
    public class Wagon
    {
        [DataMember]
        private int capacity;

        [DataMember]
        private string wagonType;

        [DataMember]
        private int wagonNumber;

        public int Capacity { get => capacity; set => capacity = value; }
        public string WagonType { get => wagonType; set => wagonType = value; }
        public int WagonNumber { get => wagonNumber; set => wagonNumber = value; }

        public Wagon() { }

        public Wagon(int capacity, string wagonType, int wagonNumber)
        {
            this.capacity = capacity;
            this.wagonType = wagonType;
            this.wagonNumber = wagonNumber;
        }

        public override string ToString()
        {
            return $"Wagon #{wagonNumber}: {wagonType}, {capacity} пассажиры";
        }
    }

    [Serializable]
    [DataContract]
    public class Train : TransportVehicle
    {
        [DataMember]
        private List<Wagon> wagons;

        [DataMember]
        private string trainNumber;

        [DataMember]
        private int locomotivePower;

        public string TrainNumber { get => trainNumber; set => trainNumber = value; }
        public int LocomotivePower { get => locomotivePower; set => locomotivePower = value; }
        public List<Wagon> Wagons { get => wagons; set => wagons = value; }

        public Train() { }

        public Train(string manufacturer, int year, double maxSpeed, string trainNumber, int locomotivePower)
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

        public override string ToString()
        {
            return base.ToString() + $", Поезд #{trainNumber}, {locomotivePower} Кв, {wagons.Count} вагонов";
        }
    }

    [Serializable]
    [DataContract]
    public class Express : Train
    {
        [DataMember]
        private bool hasWifi;

        [DataMember]
        private bool hasRestaurant;

        [DataMember]
        private string route;

        public bool HasWifi { get => hasWifi; set => hasWifi = value; }
        public bool HasRestaurant { get => hasRestaurant; set => hasRestaurant = value; }
        public string Route { get => route; set => route = value; }

        public Express() { }

        public Express(string manufacturer, int year, double maxSpeed, string trainNumber,
                      int locomotivePower, bool hasWifi, bool hasRestaurant, string route)
            : base(manufacturer, year, maxSpeed, trainNumber, locomotivePower)
        {
            this.hasWifi = hasWifi;
            this.hasRestaurant = hasRestaurant;
            this.route = route;
        }

        public override string ToString()
        {
            return base.ToString() + $", Маршрут: {route}, WiFi: {hasWifi}, Ресторан: {hasRestaurant}";
        }
    }

    #endregion

    #region Serializer Interface and Implementations

    public interface ICustomSerializer
    {
        void Serialize<T>(T obj, string filePath);
        T Deserialize<T>(string filePath);
        string GetFormatName();
    }

    public class BinarySerializer : ICustomSerializer
    {
        public string GetFormatName() => "Binary";

        public void Serialize<T>(T obj, string filePath)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                formatter.Serialize(fs, obj);
            }
        }

        public T Deserialize<T>(string filePath)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                return (T)formatter.Deserialize(fs);
            }
        }
    }

    public class JsonSerializer : ICustomSerializer
    {
        public string GetFormatName() => "JSON";

        public void Serialize<T>(T obj, string filePath)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true
            };
            string jsonString = System.Text.Json.JsonSerializer.Serialize(obj, options);
            File.WriteAllText(filePath, jsonString);
        }

        public T Deserialize<T>(string filePath)
        {
            string jsonString = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions { IncludeFields = true };
            return System.Text.Json.JsonSerializer.Deserialize<T>(jsonString, options);
        }
    }

    public class XmlSerializer : ICustomSerializer
    {
        public string GetFormatName() => "XML";

        public void Serialize<T>(T obj, string filePath)
        {
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(fs, obj);
            }
        }

        public T Deserialize<T>(string filePath)
        {
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                return (T)serializer.Deserialize(fs);
            }
        }
    }

    public class DataContractSerializer : ICustomSerializer
    {
        public string GetFormatName() => "DataContract XML";

        public void Serialize<T>(T obj, string filePath)
        {
            var serializer = new System.Runtime.Serialization.DataContractSerializer(typeof(T));
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                serializer.WriteObject(fs, obj);
            }
        }

        public T Deserialize<T>(string filePath)
        {
            var serializer = new System.Runtime.Serialization.DataContractSerializer(typeof(T));
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                return (T)serializer.ReadObject(fs);
            }
        }
    }

    
    public class CustomSerializer
    {
        private Dictionary<string, ICustomSerializer> serializers;

        public CustomSerializer()
        {
            serializers = new Dictionary<string, ICustomSerializer>
            {
                { "binary", new BinarySerializer() },
                { "json", new JsonSerializer() },
                { "xml", new XmlSerializer() },
                { "datacontract", new DataContractSerializer() }
            };
        }

        public void RegisterSerializer(string name, ICustomSerializer serializer)
        {
            serializers[name.ToLower()] = serializer;
        }

        public void Serialize<T>(T obj, string filePath, string format)
        {
            if (serializers.TryGetValue(format.ToLower(), out var serializer))
            {
                serializer.Serialize(obj, filePath);
                Console.WriteLine($" Серилизова при помощи {serializer.GetFormatName()} в файл: {filePath}");
            }
            else
            {
                throw new ArgumentException($"неизвестный формат: {format}");
            }
        }

        public T Deserialize<T>(string filePath, string format)
        {
            if (serializers.TryGetValue(format.ToLower(), out var serializer))
            {
                T result = serializer.Deserialize<T>(filePath);
                Console.WriteLine($"Десерилизован при помощи {serializer.GetFormatName()} из: {filePath}");
                return result;
            }
            else
            {
                throw new ArgumentException($"неизвестный формат: {format}");
            }
        }
    }

    #endregion

    class Program
    {
        static void Main(string[] args)
        {


            
            Express express = new Express("Alstom", 2022, 250, "777", 8000, true, true, "Минск-Москва");
            express.AddWagon(new Wagon(70, "Бизнес", 1));
            express.AddWagon(new Wagon(65, "Эконом", 2));

            Console.WriteLine("Объекты поездов:");
            Console.WriteLine(express);
            Console.WriteLine($"InternalCode не будет серилизовано: {express.GetType().GetField("internalCode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(express)}\n");

            
            Console.WriteLine("\nЗадача 1:серилизация разных форматов");

            CustomSerializer customSerializer = new CustomSerializer();

            // Binary
            Console.WriteLine("Binary серилизация");
            customSerializer.Serialize(express, "express.bin", "binary");
            var expressBin = customSerializer.Deserialize<Express>("express.bin", "binary");
            Console.WriteLine($"Deserialized: {expressBin}\n");

            // JSON
            Console.WriteLine("JSON серилизация");
            customSerializer.Serialize(express, "express.json", "json");
            var expressJson = customSerializer.Deserialize<Express>("express.json", "json");
            Console.WriteLine($"Deserialized: {expressJson}\n");

            // XML
            Console.WriteLine("XML серилизация");
            customSerializer.Serialize(express, "express.xml", "xml");
            var expressXml = customSerializer.Deserialize<Express>("express.xml", "xml");
            Console.WriteLine($"Deserialized: {expressXml}\n");

            // DataContract XML
            Console.WriteLine("DataContract XML серилизация");
            customSerializer.Serialize(express, "express_dc.xml", "datacontract");
            var expressDc = customSerializer.Deserialize<Express>("express_dc.xml", "datacontract");
            Console.WriteLine($"Deserialized: {expressDc}\n");


            // Задание 2: Сериализация коллекции
            Console.WriteLine("\nЗадание 2: серилизация коллекций \n");

            List<Train> trainCollection = new List<Train>
            {
                new Train("Siemens", 2020, 160, "123", 5000),
                new Express("Alstom", 2022, 250, "777", 8000, true, true, "Minsk-Moscow"),
                new Express("Bombardier", 2021, 220, "555", 7500, true, false, "Berlin-Paris")
            };

            trainCollection[0].AddWagon(new Wagon(80, "Platzkart", 1));
            ((Express)trainCollection[1]).AddWagon(new Wagon(70, "Business", 1));
            ((Express)trainCollection[2]).AddWagon(new Wagon(60, "Economy", 1));

            Console.WriteLine("Сохранение коллекции в файл...");
            customSerializer.Serialize(trainCollection, "train_collection.xml", "xml");

            Console.WriteLine("Загрузка коллекции из файла...");
            var loadedCollection = customSerializer.Deserialize<List<Train>>("train_collection.xml", "xml");

            Console.WriteLine("\nЗагруженные поезда:");
            foreach (var train in loadedCollection)
            {
                Console.WriteLine($"  • {train}");
            }

            
            Console.WriteLine("\n\nЗадача 3: Xpath\n");

            XPathDemo("express.xml");

            
            Console.WriteLine("\n\nЗадача 4:LINQ to XML\n");

            LinqToXmlDemo();

        }

        static void XPathDemo(string xmlFile)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlFile);

            Console.WriteLine("XPath Query 1: Все элементы вагона");
            XmlNodeList wagons = doc.SelectNodes("//Wagon");
            Console.WriteLine($"Найдено {wagons.Count} вагонов:");
            foreach (XmlNode wagon in wagons)
            {
                Console.WriteLine($"  Вагон #{wagon.SelectSingleNode("WagonNumber")?.InnerText}, " +
                                $"Тип: {wagon.SelectSingleNode("WagonType")?.InnerText}");
            }

            Console.WriteLine("\nXPath Query 2: Экспрессы быстрее > 200 км/ч");
            XmlNode expressNode = doc.SelectSingleNode("//Express[@MaxSpeed > 200]");
            if (expressNode != null)
            {
                Console.WriteLine($"  Найден: {expressNode.Attributes["Manufacturer"]?.Value}, " +
                                $"Скорость: {expressNode.Attributes["MaxSpeed"]?.Value} км/ч");
            }
        }

        static void LinqToXmlDemo()
        {
            
            XDocument newDoc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("TransportFleet",
                    new XElement("Train",
                        new XAttribute("Id", "T001"),
                        new XAttribute("Type", "Express"),
                        new XElement("Manufacturer", "Siemens"),
                        new XElement("Year", 2023),
                        new XElement("MaxSpeed", 300),
                        new XElement("Route", "Moscow-StPetersburg"),
                        new XElement("Wagons",
                            new XElement("Wagon",
                                new XAttribute("Number", 1),
                                new XElement("Type", "Business"),
                                new XElement("Capacity", 50)
                            ),
                            new XElement("Wagon",
                                new XAttribute("Number", 2),
                                new XElement("Type", "Economy"),
                                new XElement("Capacity", 80)
                            )
                        )
                    ),
                    new XElement("Train",
                        new XAttribute("Id", "T002"),
                        new XAttribute("Type", "Regional"),
                        new XElement("Manufacturer", "Alstom"),
                        new XElement("Year", 2020),
                        new XElement("MaxSpeed", 160),
                        new XElement("Route", "Minsk-Brest")
                    )
                )
            );

            newDoc.Save("fleet_linq.xml");
            Console.WriteLine("Создан новый XML файл: fleet_linq.xml\n");

            
            Console.WriteLine("LINQ Query 1: Все поезда выпущенные после 2021");
            var modernTrains = from train in newDoc.Descendants("Train")
                               where (int)train.Element("Year") > 2021
                               select new
                               {
                                   Id = train.Attribute("Id").Value,
                                   Manufacturer = train.Element("Manufacturer").Value,
                                   Speed = train.Element("MaxSpeed").Value
                               };

            foreach (var train in modernTrains)
            {
                Console.WriteLine($"  {train.Id}: {train.Manufacturer}, {train.Speed} km/h");
            }

            Console.WriteLine("\nLINQ Query 2: Посчитать кол-во вагонов в сумме");
            var totalCapacity = newDoc.Descendants("Wagon")
                                      .Sum(w => (int?)w.Element("Capacity") ?? 0);
            Console.WriteLine($"  Общее количество: {totalCapacity} пассажиров");

            Console.WriteLine("\nLINQ Query 3: Группировка поездов по типу");
            var groupedTrains = from train in newDoc.Descendants("Train")
                                group train by train.Attribute("Type").Value into g
                                select new { Type = g.Key, Count = g.Count() };

            foreach (var group in groupedTrains)
            {
                Console.WriteLine($"  {group.Type}: {group.Count} train(s)");
            }
        }
    }
}