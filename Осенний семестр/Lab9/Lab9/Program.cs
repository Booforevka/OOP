using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace GeometricFiguresLab
{

    public class GeometricFigure : IComparable<GeometricFigure>
    {
        public string Name { get; set; }
        public string Type { get; set; } 
        public double Area { get; set; }
        public double Perimeter { get; set; }
        public string Color { get; set; }

        public GeometricFigure(string name, string type, double area, double perimeter, string color)
        {
            Name = name;
            Type = type;
            Area = area;
            Perimeter = perimeter;
            Color = color;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Фигура: {Name}, Тип: {Type}, Площадь: {Area:F2}, Периметр: {Perimeter:F2}, Цвет: {Color}");
        }

        public double CalculateAreaToPerimeterRatio()
        {
            return Perimeter != 0 ? Area / Perimeter : 0;
        }

        public int CompareTo(GeometricFigure other)
        {
            if (other == null) return 1;
            return this.Area.CompareTo(other.Area);
        }

        public override string ToString()
        {
            return $"{Name} ({Type}) - S={Area:F2}, P={Perimeter:F2}";
        }
    }

    
    public class FigureCollection : IEnumerable<GeometricFigure>
    {
        private Stack figureStack;

        public FigureCollection()
        {
            figureStack = new Stack();
        }

        public void AddFigure(GeometricFigure figure)
        {
            figureStack.Push(figure);
            Console.WriteLine($" Добавлена фигура: {figure.Name}");
        }

        public GeometricFigure RemoveFigure()
        {
            if (figureStack.Count > 0)
            {
                GeometricFigure removed = (GeometricFigure)figureStack.Pop();
                Console.WriteLine($" Удалена фигура: {removed.Name}");
                return removed;
            }
            Console.WriteLine("Коллекция пуста!");
            return null;
        }

        public GeometricFigure FindByName(string name)
        {
            foreach (GeometricFigure figure in figureStack)
            {
                if (figure.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return figure;
                }
            }
            return null;
        }

        public void DisplayAll()
        {
            Console.WriteLine("\nВсе фигуры в коллекции ");
            if (figureStack.Count == 0)
            {
                Console.WriteLine("Коллекция пуста");
                return;
            }

            int index = 1;
            foreach (GeometricFigure figure in figureStack)
            {
                Console.Write($"{index}. ");
                figure.DisplayInfo();
                index++;
            }
        }

        public int Count => figureStack.Count;

        public GeometricFigure Peek()
        {
            return figureStack.Count > 0 ? (GeometricFigure)figureStack.Peek() : null;
        }

        
        public IEnumerator<GeometricFigure> GetEnumerator()
        {
            foreach (GeometricFigure figure in figureStack)
            {
                yield return figure;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("Задание 1");
            


            FigureCollection collection = new FigureCollection();

            
            var circle1 = new GeometricFigure("Круг-1", "Круг", 78.54, 31.42, "Красный");
            var square1 = new GeometricFigure("Квадрат-1", "Квадрат", 100, 40, "Синий");
            var triangle1 = new GeometricFigure("Треугольник-1", "Треугольник", 43.3, 30, "Зеленый");
            var rectangle1 = new GeometricFigure("Прямоугольник-1", "Прямоугольник", 120, 44, "Желтый");
            var pentagon1 = new GeometricFigure("Пятиугольник-1", "Пятиугольник", 150, 50, "Оранжевый");

            
            collection.AddFigure(circle1);
            collection.AddFigure(square1);
            collection.AddFigure(triangle1);
            collection.AddFigure(rectangle1);
            collection.AddFigure(pentagon1);

            
            collection.DisplayAll();

            
            
            collection.RemoveFigure();
            collection.RemoveFigure();

            collection.DisplayAll();

            
            Console.WriteLine("\nПоиск фигуры");
            var found = collection.FindByName("Квадрат-1");
            if (found != null)
            {
                Console.Write("Найдено: ");
                found.DisplayInfo();
            }
            else
            {
                Console.WriteLine("Фигура не найдена");
            }

            
            

            
            Stack<int> numberStack = new Stack<int>();
            Console.WriteLine("Создан Stack<int> с элементами:");
            for (int i = 1; i <= 10; i++)
            {
                numberStack.Push(i * 10);
            }

            Console.WriteLine("Стек (сверху вниз): " + string.Join(", ", numberStack));

            
            Console.WriteLine("\nУдаление 3 элементов");
            int n = 3;
            for (int i = 0; i < n && numberStack.Count > 0; i++)
            {
                int removed = numberStack.Pop();
                Console.WriteLine($"Удален: {removed}");
            }
            Console.WriteLine("Стек после удаления: " + string.Join(", ", numberStack));

            
            Console.WriteLine("\nДобавление элементов");
            numberStack.Push(999);
            Console.WriteLine("Добавлен через Push: 999");

            int[] newElements = { 111, 222, 333 };
            foreach (var elem in newElements)
            {
                numberStack.Push(elem);
            }
            Console.WriteLine("Добавлены через цикл: 111, 222, 333");

            Console.WriteLine("Стек после добавления: " + string.Join(", ", numberStack));

            
            
            List<int> numberList = new List<int>(numberStack);
            Console.WriteLine("Список (List<int>): " + string.Join(", ", numberList));

            
            Console.WriteLine("\nПоиск элемента");
            int searchValue = 70;
            if (numberList.Contains(searchValue))
            {
                int index = numberList.IndexOf(searchValue);
                Console.WriteLine($" Значение {searchValue} найдено на позиции {index}");
            }
            else
            {
                Console.WriteLine($" Значение {searchValue} не найдено");
            }

            
            
            Console.WriteLine("\nЗадание 3");
            
            

            ObservableCollection<GeometricFigure> observableCollection =
                new ObservableCollection<GeometricFigure>();

            
            observableCollection.CollectionChanged += OnCollectionChanged;

            
            observableCollection.Add(new GeometricFigure("Круг-2", "Круг", 50.27, 25.13, "Фиолетовый"));
            observableCollection.Add(new GeometricFigure("Квадрат-2", "Квадрат", 64, 32, "Розовый"));
            observableCollection.Add(new GeometricFigure("Треугольник-2", "Треугольник", 30, 20, "Коричневый"));

            Console.WriteLine("\nУдаление фигур");
            observableCollection.RemoveAt(1);
            observableCollection.Remove(observableCollection[0]);

            Console.WriteLine("\nФинальное состояние ObservableCollection");
            for (int i = 0; i < observableCollection.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                observableCollection[i].DisplayInfo();
            }

            Console.ReadKey();
        }

        
        static void OnCollectionChanged(object sender,
            System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                    Console.WriteLine($"  Событие: Добавлен элемент");
                    foreach (GeometricFigure figure in e.NewItems)
                    {
                        Console.WriteLine($"{figure.Name}");
                    }
                    break;

                case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                    Console.WriteLine($"  Событие: Удален элемент");
                    foreach (GeometricFigure figure in e.OldItems)
                    {
                        Console.WriteLine($"{figure.Name}");
                    }
                    break;

                case System.Collections.Specialized.NotifyCollectionChangedAction.Replace:
                    Console.WriteLine($"  Событие: Элемент заменен");
                    break;

                case System.Collections.Specialized.NotifyCollectionChangedAction.Reset:
                    Console.WriteLine($"  Событие: Коллекция очищена");
                    break;
            }
        }
    }
}