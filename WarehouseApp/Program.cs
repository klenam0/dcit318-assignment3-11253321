using System;

namespace WarehouseApp
{
    public class Program
    {
        public static void Main()
        {
            var manager = new WarehouseManager();
            manager.SeedData();

            Console.WriteLine("--- Grocery Items ---");
            manager.PrintAllItems(manager.GroceriesRepo);

            Console.WriteLine("\n--- Electronic Items ---");
            manager.PrintAllItems(manager.ElectronicsRepo);

            Console.WriteLine("\n--- Testing Errors ---");

            // 1. Add duplicate item
            try
            {
                manager.ElectronicsRepo.AddItem(new ElectronicItem(1, "Tablet", 5, "Apple", 12));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Duplicate Error: {ex.Message}");
            }

            // 2. Remove non-existent item
            manager.RemoveItemById(manager.GroceriesRepo, 99);

            // 3. Update with invalid quantity
            try
            {
                manager.ElectronicsRepo.UpdateQuantity(2, -5);
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Invalid Quantity Error: {ex.Message}");
            }
        }
    }
}
