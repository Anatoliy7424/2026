using System.Text.Json;
using PersonalFinanceTracker.Interfaces;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Services;

public class JsonStorageService : IStorageService
{
    private readonly string _filePath;

    private class FinanceDataWrapper
    {
        public List<Category> Categories { get; set; } = new();
        public List<Transaction> Transactions { get; set; } = new();
    }

    public JsonStorageService(string filePath = "finance_data.json")
    {
        _filePath = filePath;
    }

    public (List<Category> Categories, List<Transaction> Transactions) LoadData()
    {
        try
        {
            if (!File.Exists(_filePath))
                return (new List<Category>(), new List<Transaction>());

            string json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<FinanceDataWrapper>(json);
            return data != null 
                ? (data.Categories, data.Transactions) 
                : (new List<Category>(), new List<Transaction>());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Ошибка загрузки данных]: {ex.Message}");
            return (new List<Category>(), new List<Transaction>());
        }
    }

    public void SaveData(List<Category> categories, List<Transaction> transactions)
    {
        try
        {
            var data = new FinanceDataWrapper
            {
                Categories = categories,
                Transactions = transactions
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Ошибка сохранения данных]: {ex.Message}");
        }
    }
}
