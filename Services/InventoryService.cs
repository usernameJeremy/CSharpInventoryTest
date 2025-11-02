using System;
using System.Collections.Generic;
using System.Linq;

public class InventoryService
{
    private List<Product> inventory = new List<Product>();
    private int nextId = 1;

    public Result<Product> AddProduct(string name, int quantity, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name) || quantity < 0 || price < 0)
        {
            return Result<Product>.Failure(2, "Ongeldige invoer: naam, voorraad en prijs moeten geldig zijn.");
        }
        var product = new Product(nextId++, name, quantity, price);
        inventory.Add(product);
        return Result<Product>.Success(product, "Product succesvol toegevoegd.");
    }

    public Result<List<Product>> ViewProducts()
    {
        if (!inventory.Any())
        {
            return Result<List<Product>>.Failure(1, "Geen producten in de inventaris.");
        }
        var sorted = inventory.OrderBy(p => p.Name).ToList();
        return Result<List<Product>>.Success(sorted, "Producten succesvol opgehaald.");
    }

    public Result<Product> UpdateProduct(int id, int newQuantity)
    {
        var product = inventory.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return Result<Product>.Failure(1, "Product niet gevonden.");
        }
        if (newQuantity < 0)
        {
            return Result<Product>.Failure(2, "Ongeldige voorraad: moet niet-negatief zijn.");
        }
        product.Quantity = newQuantity;
        return Result<Product>.Success(product, "Product succesvol geüpdatet.");
    }

    public Result<Product> DeleteProduct(int id)
    {
        var product = inventory.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return Result<Product>.Failure(1, "Product niet gevonden.");
        }
        inventory.Remove(product);
        return Result<Product>.Success(product, "Product succesvol verwijderd.");
    }
}