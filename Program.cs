using System.Text;
using PersonalFinanceTracker.Interfaces;
using PersonalFinanceTracker.Services;
using PersonalFinanceTracker.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

IStorageService storage = new JsonStorageService("finance_data.json");
FinanceService financeService = new FinanceService(storage);
ConsoleMenu menu = new ConsoleMenu(financeService);

menu.Run();
