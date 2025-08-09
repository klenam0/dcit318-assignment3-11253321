using System;

namespace InventoryApp
{
    public class Program
    {
        public static void Main()
        {
            string filePath = "inventory.json";

            // First session: seed and save
            var app = new InventoryApp(filePath);
            app.SeedSampleData();
            app.SaveData();

            Console.WriteLine("Data saved. Simulating a new session...");

            // Simulate clearing memory and starting new session
            var newApp = new InventoryApp(filePath);
            newApp.LoadData();
            newApp.PrintAllItems();
        }
    }
}
