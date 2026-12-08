using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Interfaces;

public interface IStorageService
{
    (List<Category> Categories, List<Transaction> Transactions) LoadData();
    void SaveData(List<Category> categories, List<Transaction> transactions);
}
