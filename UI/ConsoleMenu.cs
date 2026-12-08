using PersonalFinanceTracker.Models;
using PersonalFinanceTracker.Services;

namespace PersonalFinanceTracker.UI;

public class ConsoleMenu
{
    private readonly FinanceService _financeService;

    public ConsoleMenu(FinanceService financeService)
    {
        _financeService = financeService;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("       СИСТЕМА УЧЁТА ЛИЧНЫХ ФИНАНСОВ      ");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Текущий баланс: {_financeService.GetCurrentBalance():N2} руб.");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("1. Добавить доход или расход");
            Console.WriteLine("2. Управление категориями");
            Console.WriteLine("3. История всех операций");
            Console.WriteLine("4. Фильтрация операций");
            Console.WriteLine("5. Отчёт за выбранный период");
            Console.WriteLine("0. Выход");
            Console.WriteLine("------------------------------------------");
            Console.Write("Выберите действие: ");

            switch (Console.ReadLine())
            {
                case "1": AddTransactionMenu(); break;
                case "2": ManageCategoriesMenu(); break;
                case "3": ShowTransactions(_financeService.GetTransactions()); break;
                case "4": FilterMenu(); break;
                case "5": ReportMenu(); break;
                case "0": return;
                default:
                    ShowMessage("Некорректный пункт меню. Повторите ввод.");
                    break;
            }
        }
    }

    private void AddTransactionMenu()
    {
        Console.Clear();
        Console.WriteLine("--- ДОБАВЛЕНИЕ ОПЕРАЦИИ ---");
        var categories = _financeService.GetCategories();
        foreach (var cat in categories)
        {
            string typeStr = cat.Type == TransactionType.Income ? "Доход" : "Расход";
            Console.WriteLine($"{cat.Id}. {cat.Name} ({typeStr})");
        }

        int catId = ReadInt("\nВведите ID категории: ");
        if (!categories.Any(c => c.Id == catId))
        {
            ShowMessage("Категория с таким ID не найдена.");
            return;
        }

        decimal amount = ReadPositiveDecimal("Введите сумму (руб.): ");
        DateTime date = ReadDate("Введите дату (ДД.ММ.ГГГГ) или Enter для текущей даты: ", allowEmptyToday: true);
        Console.Write("Введите комментарий (необязательно): ");
        string note = Console.ReadLine() ?? string.Empty;

        try
        {
            _financeService.AddTransaction(amount, date, catId, note);
            ShowMessage("Операция успешно добавлена!");
        }
        catch (Exception ex)
        {
            ShowMessage($"Ошибка: {ex.Message}");
        }
    }

    private void ManageCategoriesMenu()
    {
        Console.Clear();
        Console.WriteLine("--- КАТЕГОРИИ ОПЕРАЦИЙ ---");
        foreach (var cat in _financeService.GetCategories())
        {
            string typeStr = cat.Type == TransactionType.Income ? "Доход" : "Расход";
            Console.WriteLine($"{cat.Id}. {cat.Name} [{typeStr}]");
        }

        Console.WriteLine("\n1. Создать новую категорию");
        Console.WriteLine("2. Переименовать существующую");
        Console.WriteLine("0. Назад");
        Console.Write("Выбор: ");

        string? choice = Console.ReadLine();
        if (choice == "1")
        {
            Console.Write("Название категории: ");
            string name = Console.ReadLine() ?? "";
            int typeNum = ReadInt("Тип (1 - Доход, 2 - Расход): ");
            if (typeNum != 1 && typeNum != 2)
            {
                ShowMessage("Неверный тип категории.");
                return;
            }
            try
            {
                _financeService.AddCategory(name, (TransactionType)typeNum);
                ShowMessage("Категория создана!");
            }
            catch (Exception ex) { ShowMessage(ex.Message); }
        }
        else if (choice == "2")
        {
            int id = ReadInt("Введите ID категории для редактирования: ");
            Console.Write("Новое название: ");
            string newName = Console.ReadLine() ?? "";
            if (_financeService.EditCategory(id, newName))
                ShowMessage("Категория обновлена!");
            else
                ShowMessage("Ошибка редактирования (неверный ID или пустое имя).");
        }
    }

    private void ShowTransactions(IEnumerable<Transaction> transactions)
    {
        Console.Clear();
        Console.WriteLine("--- СПИСОК ОПЕРАЦИЙ ---");
        var list = transactions.ToList();
        if (list.Count == 0)
        {
            ShowMessage("Операции не найдены.");
            return;
        }

        Console.WriteLine($"{"ID",-4} | {"Дата",-10} | {"Тип",-7} | {"Категория",-15} | {"Сумма",12} | Комментарий");
        Console.WriteLine(new string('-', 75));
        foreach (var t in list)
        {
            string typeStr = t.Type == TransactionType.Income ? "Доход" : "Расход";
            string sign = t.Type == TransactionType.Income ? "+" : "-";
            string catName = _financeService.GetCategoryName(t.CategoryId);
            Console.WriteLine($"{t.Id,-4} | {t.Date:dd.MM.yyyy} | {typeStr,-7} | {catName,-15} | {sign}{t.Amount,11:N2} | {t.Note}");
        }
        Console.WriteLine("\nНажмите любую клавишу для возврата...");
        Console.ReadKey();
    }

    private void FilterMenu()
    {
        Console.Clear();
        Console.WriteLine("--- ФИЛЬТРАЦИЯ ОПЕРАЦИЙ ---");
        Console.WriteLine("1. По категории");
        Console.WriteLine("2. По диапазону дат");
        Console.Write("Выбор: ");

        string? choice = Console.ReadLine();
        if (choice == "1")
        {
            foreach (var cat in _financeService.GetCategories())
                Console.WriteLine($"{cat.Id}. {cat.Name}");
            int catId = ReadInt("Введите ID категории: ");
            ShowTransactions(_financeService.FilterTransactions(categoryId: catId));
        }
        else if (choice == "2")
        {
            DateTime from = ReadDate("Начальная дата (ДД.ММ.ГГГГ): ");
            DateTime to = ReadDate("Конечная дата (ДД.ММ.ГГГГ): ");
            ShowTransactions(_financeService.FilterTransactions(from: from, to: to));
        }
    }

    private void ReportMenu()
    {
        Console.Clear();
        Console.WriteLine("--- ФИНАНСОВЫЙ ОТЧЁТ ЗА ПЕРИОД ---");
        DateTime from = ReadDate("Начальная дата (ДД.ММ.ГГГГ): ");
        DateTime to = ReadDate("Конечная дата (ДД.ММ.ГГГГ): ");

        var report = _financeService.GetPeriodReport(from, to);

        Console.WriteLine($"\nОтчёт за период с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}:");
        Console.WriteLine($"Всего доходов:  +{report.TotalIncome:N2} руб.");
        Console.WriteLine($"Всего расходов: -{report.TotalExpense:N2} руб.");
        Console.WriteLine($"Итоговый баланс за период: {report.NetResult:N2} руб.");
        Console.WriteLine("\nДетализация по категориям:");
        foreach (var item in report.ByCategory)
        {
            Console.WriteLine($"  - {item.Key}: {item.Value:N2} руб.");
        }
        Console.WriteLine("\nНажмите любую клавишу для возврата...");
        Console.ReadKey();
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result))
                return result;
            Console.WriteLine("Ошибка: введите целое число.");
        }
    }

    private static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result > 0)
                return result;
            Console.WriteLine("Ошибка: введите положительное число.");
        }
    }

    private static DateTime ReadDate(string prompt, bool allowEmptyToday = false)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (allowEmptyToday && string.IsNullOrWhiteSpace(input))
                return DateTime.Today;
            if (DateTime.TryParse(input, out DateTime date))
                return date;
            Console.WriteLine("Ошибка: неверный формат даты. Используйте ДД.ММ.ГГГГ.");
        }
    }

    private static void ShowMessage(string message)
    {
        Console.WriteLine($"\n{message}");
        Console.WriteLine("Нажмите любую клавишу...");
        Console.ReadKey();
    }
}
