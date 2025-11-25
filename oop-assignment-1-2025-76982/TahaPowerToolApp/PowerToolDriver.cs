using System;
using TahaPowerToolApp.Models;

public class PowerToolDriver
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== EQUIPMENT RENTAL SYSTEM DEMO ===\n");

        PowerTool unitA = new PowerTool("Hilti", "HX300", "Hammer Drill", "HLT-77821", 34.50, false);
        PowerTool unitB = new PowerTool("Milwaukee", "MXF45", "Cutting Saw", "MLW-99214", 42.75, false);
        PowerTool unitC = new PowerTool("Ridgid", "R500X", "Pipe Sander");
        PowerTool unitD = new PowerTool("KobaltPro");

        PowerTool[] inventory = { unitA, unitB, unitC, unitD };

        Console.WriteLine("--- Displaying All Equipment ---");
        foreach (var item in inventory)
        {
            item.ShowDetails();
        }

        Console.WriteLine("=== RENTING OPERATIONS ===\n");

        Console.WriteLine("Attempting to rent Unit A...");
        unitA.Rent();
        Console.WriteLine($"Is Unit A rented? {unitA.IsRented()}");

        Console.WriteLine("\nReturning Unit A...");
        unitA.ReturnItem();
        Console.WriteLine($"Is Unit A rented? {unitA.IsRented()}");

        Console.WriteLine("\nUpdating cost for Unit B...");
        unitB.AdjustCost(57.90);
        Console.WriteLine($"New Unit B cost: ${unitB.GetCost()}");

        Console.WriteLine("\nTrying to rent Unit A twice...");
        unitA.Rent();
        unitA.Rent(); 

        Console.WriteLine("\n=== END OF DRIVER DEMO ===");
    }
}
