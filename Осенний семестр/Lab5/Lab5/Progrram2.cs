using System;

namespace TransportHierarchy
{
    
    public partial class Automobile
    {
        
        public override double CalculateOperatingCost()
        {
            return base.CalculateOperatingCost() + (engine.FuelConsumption * 50);
        }

        
        public double CalculateDepreciation()
        {
            int age = DateTime.Now.Year - year;
            double depreciationRate = 0.15; 
            return price * Math.Pow((1 - depreciationRate), age);
        }

        
        public bool NeedsMaintenance()
        {
            int age = DateTime.Now.Year - year;
            return age >= 1; 
        }

        
        public string GetFuelEfficiencyCategory()
        {
            if (engine.FuelConsumption < 5.0)
                return "Экономичный";
            else if (engine.FuelConsumption < 8.0)
                return "Средний";
            else if (engine.FuelConsumption < 12.0)
                return "Высокий";
            else
                return "Очень высокий";
        }

        public override string ToString()
        {
            return base.ToString() + $", Кузов: {bodyType}, Двери: {numberOfDoors}, " +
                   $"{engine}, Цена: {price:F2} руб., Категория расхода: {GetFuelEfficiencyCategory()}";
        }

        
        public override object Clone()
        {
            Automobile cloned = (Automobile)base.Clone();
            
            cloned.engine = new Engine(this.engine.Type, this.engine.Power, this.engine.FuelConsumption);
            return cloned;
        }
    }
}