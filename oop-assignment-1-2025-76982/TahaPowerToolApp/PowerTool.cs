using System;

namespace TahaPowerToolApp.Models
{
    public class PowerTool : EquipmentBlueprint, ICostHandler, IRentalActions
    {
        public string SerialNumber { get; private set; }
        public double Price { get; private set; }
        public bool Rented { get; private set; }

        public PowerTool(string manufacturer, string model, string category,
                         string serialNumber, double price, bool rented)
        {
            Validate(manufacturer, "Manufacturer");
            Validate(model, "Model");
            Validate(category, "Category");
            Validate(serialNumber, "Serial Number");
            ValidatePrice(price);

            Manufacturer = manufacturer;
            Model = model;
            Category = category;
            SerialNumber = serialNumber;
            Price = price;
            Rented = rented;
        }

        public PowerTool(string manufacturer, string model, string category)
        {
            Validate(manufacturer, "Manufacturer");
            Validate(model, "Model");
            Validate(category, "Category");

            Manufacturer = manufacturer;
            Model = model;
            Category = category;
            SerialNumber = "UNKNOWN";
            Price = 0;
            Rented = false;
        }

        public PowerTool(string model)
        {
            Validate(model, "Model");

            Manufacturer = "UNSPECIFIED";
            Model = model;
            Category = "GENERAL";
            SerialNumber = "UNKNOWN";
            Price = 0;
            Rented = false;
        }

        private void Validate(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} cannot be empty.");
        }

        private void ValidatePrice(double value)
        {
            if (value < 0)
                throw new ArgumentException("Cost cannot be negative.");
        }

        // ========== NEW METHOD NAMES ==========

        public void Rent()
        {
            if (!Rented)
                Rented = true;
            else
                Console.WriteLine("Item is already rented out.");
        }

        public void ReturnItem()
        {
            Rented = false;
        }

        public bool IsRented()
        {
            return Rented;
        }

        public void AdjustCost(double newCost)
        {
            ValidatePrice(newCost);
            Price = newCost;
        }

        public double GetCost()
        {
            return Price;
        }

        public override void ShowDetails()
        {
            Console.WriteLine("\n--- Equipment Details ---");
            Console.WriteLine($"Manufacturer : {Manufacturer}");
            Console.WriteLine($"Model        : {Model}");
            Console.WriteLine($"Category     : {Category}");
            Console.WriteLine($"Serial No.   : {SerialNumber}");
            Console.WriteLine($"Cost         : ${Price:F2}");
            Console.WriteLine($"Rented       : {(Rented ? "Yes" : "No")}");
            Console.WriteLine("----------------------------\n");
        }
    }
}