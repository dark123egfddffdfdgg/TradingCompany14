using System.Globalization;
using System.Text;
using Npgsql;
using TradingCompany.DAL;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Repositories;

// Консоль відповідає за введення та виведення, а не за виконання SQL.
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
try
{
    using var connection = DatabaseSettings.OpenConnection(DatabaseSettings.GetConnectionString());
    var suppliers = new SupplierRepository(connection);
    var products = new ProductRepository(connection);
    var orders = new PurchaseOrderRepository(connection);
    var items = new PurchaseOrderItemRepository(connection);
    while (true)
    {
        Console.WriteLine("\n=== TradingCompany | Менеджер складу (демонстрація DAL) ===");
        Console.WriteLine("1. Постачальники\n2. Товари та залишки\n3. Замовлення\n4. Позиції замовлень\n5. Пошук і сортування товарів\n0. Вихід");
        switch (Text("Вибір"))
        {
            case "1": CrudMenu<Supplier>("Постачальники", suppliers.Create, suppliers.GetById, suppliers.GetAll, suppliers.Update, suppliers.Delete, ReadSupplier, ShowSupplier); break;
            case "2": CrudMenu<Product>("Товари", products.Create, products.GetById, products.GetAll, products.Update, products.Delete, ReadProduct, ShowProduct); break;
            case "3": CrudMenu<PurchaseOrder>("Замовлення", orders.Create, orders.GetById, orders.GetAll, orders.Update, orders.Delete, ReadOrder, ShowOrder); break;
            case "4": CrudMenu<PurchaseOrderItem>("Позиції", items.Create, items.GetById, items.GetAll, items.Update, items.Delete, ReadItem, ShowItem); break;
            case "5":
                try
                {
                    string query = Text("Назва або SKU (порожньо — усі)", true);
                    string sort = Text("Сортування: name / price / stock / id");
                    bool desc = Text("За спаданням? y/n") == "y";
                    foreach (var product in products.Search(query, sort, desc)) ShowProduct(product);
                }
                catch (NpgsqlException ex) { Console.WriteLine("Помилка БД: " + ex.Message); }
                break;
            case "0": return;
            default: Console.WriteLine("Невідома команда."); break;
        }
    }
}
catch (EndOfStreamException) { Console.WriteLine("Введення завершено."); }
catch (Exception ex) { Console.WriteLine("Не вдалося запустити програму: " + ex.Message); Environment.ExitCode = 1; }

// Спільне меню працює з будь-якою сутністю. Делегати передають конкретні DAL-методи.
static void CrudMenu<T>(string title, Func<T,int> create, Func<int,T?> get,
    Func<List<T>> getAll, Func<T,bool> update, Func<int,bool> delete,
    Func<int,T> input, Action<T> show) where T : class
{
    while (true)
    {
        Console.WriteLine($"\n=== {title} ===\n1. Додати\n2. Показати всі\n3. Знайти за ID\n4. Редагувати\n5. Видалити\n0. Назад");
        try
        {
            switch (Text("Вибір"))
            {
                case "1": Console.WriteLine($"Створено ID = {create(input(0))}"); break;
                case "2":
                    var rows = getAll();
                    if (rows.Count == 0) Console.WriteLine("Записів немає.");
                    foreach (T row in rows) show(row);
                    break;
                case "3":
                    T? found = get(Int("ID", 1));
                    if (found is null) Console.WriteLine("Не знайдено."); else show(found);
                    break;
                case "4":
                    int id = Int("ID для редагування", 1);
                    T? old = get(id);
                    if (old is null) { Console.WriteLine("Не знайдено."); break; }
                    show(old);
                    Console.WriteLine("Введіть усі нові значення.");
                    Console.WriteLine(update(input(id)) ? "Змінено." : "Не знайдено.");
                    break;
                case "5":
                    int deleteId = Int("ID для видалення", 1);
                    if (Text("Підтвердити видалення? y/n") == "y")
                        Console.WriteLine(delete(deleteId) ? "Видалено." : "Не знайдено.");
                    break;
                case "0": return;
                default: Console.WriteLine("Невідома команда."); break;
            }
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        { Console.WriteLine("Порушення зовнішнього ключа: перевірте ID або спочатку видаліть залежні записи."); }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        { Console.WriteLine("Такий унікальний запис вже існує."); }
        catch (NpgsqlException ex) { Console.WriteLine("Помилка БД: " + ex.Message); }
    }
}

// Методи ручного створення моделей з даних, введених користувачем.
static Supplier ReadSupplier(int id) => new() { Id=id, Name=Text("Назва"), Phone=Text("Телефон"), Email=Text("Email") };
static Product ReadProduct(int id) => new() { Id=id, Name=Text("Назва"), Sku=Text("Артикул"), UnitPrice=Money("Ціна"), StockQuantity=Int("Залишок", 0) };
static PurchaseOrder ReadOrder(int id) => new() { Id=id, SupplierId=Int("ID постачальника",1), OrderDate=Date(), Status=Status() };
static PurchaseOrderItem ReadItem(int id) => new() { Id=id, OrderId=Int("ID замовлення",1), ProductId=Int("ID товару",1), Quantity=Int("Кількість",1), UnitPrice=Money("Ціна за одиницю") };
static void ShowSupplier(Supplier x) => Console.WriteLine($"ID={x.Id} | {x.Name} | {x.Phone} | {x.Email}");
static void ShowProduct(Product x) => Console.WriteLine($"ID={x.Id} | {x.Name} | {x.Sku} | {x.UnitPrice:F2} грн | залишок: {x.StockQuantity}");
static void ShowOrder(PurchaseOrder x) => Console.WriteLine($"ID={x.Id} | постачальник={x.SupplierId} | {x.OrderDate:yyyy-MM-dd} | {x.Status}");
static void ShowItem(PurchaseOrderItem x) => Console.WriteLine($"ID={x.Id} | замовлення={x.OrderId} | товар={x.ProductId} | кількість={x.Quantity} | ціна={x.UnitPrice:F2} | сума={x.UnitPrice*x.Quantity:F2}");

// Валідація введення, щоб неправильне число не завершувало програму.
static string Text(string label, bool allowEmpty = false)
{
    while (true)
    {
        Console.Write(label + ": ");
        string value = (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
        if (allowEmpty || value.Length > 0) return value;
        Console.WriteLine("Поле не може бути порожнім.");
    }
}
static int Int(string label, int min)
{
    while (true)
    {
        if (int.TryParse(Text(label), out int value) && value >= min) return value;
        Console.WriteLine($"Введіть ціле число від {min}.");
    }
}
static decimal Money(string label)
{
    while (true)
    {
        if (decimal.TryParse(Text(label).Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out decimal value)
            && value >= 0 && value <= 9999999999.99m && decimal.Round(value, 2) == value) return value;
        Console.WriteLine("Введіть невід'ємну ціну з максимум двома знаками після крапки.");
    }
}
static DateOnly Date()
{
    while (true)
    {
        if (DateOnly.TryParseExact(Text("Дата (yyyy-MM-dd)"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) return date;
        Console.WriteLine("Некоректна дата.");
    }
}
static string Status()
{
    while (true)
    {
        string status = Text("Статус (Draft / Ordered / Delivered / Cancelled)");
        if (status is "Draft" or "Ordered" or "Delivered" or "Cancelled") return status;
        Console.WriteLine("Некоректний статус.");
    }
}
