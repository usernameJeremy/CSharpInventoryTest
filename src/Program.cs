using System;

namespace InventoryManager
{
    class Program
    {
        private static readonly InventoryService inventoryService = new InventoryService();

        static void Main(string[] args)
        {
            Console.WriteLine("Welkom bij de Inventaris Manager!");
            bool running = true;

            while (running)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Product toevoegen");
                Console.WriteLine("2. Alle producten tonen");
                Console.WriteLine("3. Product updaten");
                Console.WriteLine("4. Product verwijderen");
                Console.WriteLine("5. Afsluiten");
                Console.Write("Kies een optie: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Naam: ");
                        string name = Console.ReadLine();
                        Console.Write("Voorraad: ");
                        if (int.TryParse(Console.ReadLine(), out int quantity) && quantity >= 0)
                        {
                            Console.Write("Prijs: ");
                            if (decimal.TryParse(Console.ReadLine(), out decimal price) && price >= 0)
                            {
                                var result = inventoryService.AddProduct(name, quantity, price);
                                Console.WriteLine(result.ResultDescription);
                            }
                            else
                            {
                                Console.WriteLine("Ongeldige prijs!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ongeldige voorraad!");
                        }
                        break;

                    case "2":
                        var viewResult = inventoryService.ViewProducts();
                        Console.WriteLine(viewResult.ResultDescription);
                        if (viewResult.ResultCode == 0)
                        {
                            foreach (var product in viewResult.Data)
                            {
                                Console.WriteLine(product);
                            }
                        }
                        break;

                    case "3":
                        Console.Write("ID om te updaten: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.Write("Nieuwe voorraad: ");
                            if (int.TryParse(Console.ReadLine(), out int newQty) && newQty >= 0)
                            {
                                var updateResult = inventoryService.UpdateProduct(id, newQty);
                                Console.WriteLine(updateResult.ResultDescription);
                            }
                            else
                            {
                                Console.WriteLine("Ongeldige voorraad!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ongeldig ID!");
                        }
                        break;

                    case "4":
                        Console.Write("ID om te verwijderen: ");
                        if (int.TryParse(Console.ReadLine(), out int idToDelete))
                        {
                            var deleteResult = inventoryService.DeleteProduct(idToDelete);
                            Console.WriteLine(deleteResult.ResultDescription);
                        }
                        else
                        {
                            Console.WriteLine("Ongeldig ID!");
                        }
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Afsluiten...");
                        break;

                    default:
                        Console.WriteLine("Ongeldige keuze!");
                        break;
                }
            }
        }
    }
}