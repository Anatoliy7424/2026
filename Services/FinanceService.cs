using PersonalFinanceTracker.Interfaces;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Services;

public class FinanceService
{
    private readonly IStorageService _storage;
    private readonly List<Category> _categories;
    private readonly List<Transaction> _transactions;

    public FinanceService(IStorageService storage)
    {
        _storage = storage;
        (_categories, _transactions) = _storage.LoadData();

        if (_categories.Count == 0)
        {
            SeedDefaultCategories();
        }
    }

    private void SeedDefaultCategories()
    {
        _categories.AddRange(new[]
        {
            new Category { Id = 1, Name = "Зарплата", Type = TransactionType.Income },
            new Category { Id = 2, Name = "Продукты", Type = TransactionType.Expense },
            new Category { Id = 3, Name = "Транспорт", Type = TransactionType.Expense }
        });
        Save();
    }

    public IReadOnlyList<Category> GetCategories() => _categories.AsReadOnly();
    public IReadOnlyList<Transaction> GetTransactions() => _transactions.OrderByDescending(t => t.Date).ToList().AsReadOnly();

    public void AddCategory(string name, TransactionType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название категории не может быть пустым.");

        int nextId = _categories.Count > 0 ? _categories.Max(c => c.Id) + 1 : 1;
        _categories.Add(new Category { Id = nextId, Name = name.Trim(), Type = type });
        Save();
    }

    public bool EditCategory(int id, string newName)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null || string.IsNullOrWhiteSpace(newName))
            return false;

        category.Name = newName.Trim();
        Save();
        return true;
    }

    public void AddTransaction(decimal amount, DateTime date, int categoryId, string note)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма операции должна быть больше нуля.");

        var category = _categories.FirstOrDefault(c => c.Id == categoryId)
            ?? throw new ArgumentException("Указанная категория не найдена.");

        int nextId = _transactions.Count > 0 ? _transactions.Max(t => t.Id) + 1 : 1;
        _transactions.Add(new Transaction
        {
            Id = nextId,
            Amount = amount,
            Date = date,
            CategoryId = categoryId,
            Type = category.Type,
            Note = note?.Trim() ?? string.Empty
        });
        Save();
    }

    public decimal GetCurrentBalance()
    {
        decimal income = _transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        decimal expense = _transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
        return income - expense;
    }

    public List<Transaction> FilterTransactions(int? categoryId = null, DateTime? from = null, DateTime? to = null)
    {
        IEnumerable<Transaction> query = _transactions;

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId.Value);

        if (from.HasValue)
            query = query.Where(t => t.Date.Date >= from.Value.Date);

        if (to.HasValue)
            query = query.Where(t => t.Date.Date <= to.Value.Date);

        return query.OrderByDescending(t => t.Date).ToList();
    }

    public (decimal TotalIncome, decimal TotalExpense, decimal NetResult, Dictionary<string, decimal> ByCategory) GetPeriodReport(DateTime from, DateTime to)
    {
        var filtered = FilterTransactions(null, from, to);

        decimal income = filtered.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        decimal expense = filtered.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        var byCategory = filtered
            .GroupBy(t => GetCategoryName(t.CategoryId))
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Type == TransactionType.Income ? t.Amount : -t.Amount));

        return (income, expense, income - expense, byCategory);
    }

    public string GetCategoryName(int categoryId) =>
        _categories.FirstOrDefault(c => c.Id == categoryId)?.Name ?? "Неизвестно";

    private void Save() => _storage.SaveData(_categories, _transactions);
}
