using Npgsql;
using TradingCompany.DAL;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Repositories;
namespace TradingCompany.Tests;

// Кожен тест отримує власне з'єднання і транзакцію.
// xUnit викликає Dispose навіть після невдалої перевірки.
public abstract class DatabaseTest : IDisposable
{
    protected NpgsqlConnection Connection { get; }
    protected NpgsqlTransaction Transaction { get; }
    protected DatabaseTest()
    {
        // Окрема змінна дозволяє спрямувати тести до окремої БД.
        Connection = DatabaseSettings.OpenConnection(DatabaseSettings.GetConnectionString("TRADINGCOMPANY_TEST_DB"));
        try { Transaction = Connection.BeginTransaction(); }
        catch { Connection.Dispose(); throw; }
    }
    protected SupplierRepository Suppliers => new(Connection, Transaction);
    protected ProductRepository Products => new(Connection, Transaction);
    protected PurchaseOrderRepository Orders => new(Connection, Transaction);
    protected PurchaseOrderItemRepository Items => new(Connection, Transaction);

    // Створюємо незалежні тестові дані, а не використовуємо випадковий ID із бази.
    protected Supplier NewSupplier()
    {
        var x = new Supplier { Name = "Test supplier", Phone = "000", Email = $"{Guid.NewGuid():N}@example.com" };
        Suppliers.Create(x);
        return x;
    }
    protected Product NewProduct()
    {
        var x = new Product { Name = "Test product", Sku = Guid.NewGuid().ToString("N"), UnitPrice = 10.50m, StockQuantity = 5 };
        Products.Create(x);
        return x;
    }
    protected PurchaseOrder NewOrder()
    {
        var x = new PurchaseOrder { SupplierId = NewSupplier().Id, OrderDate = new DateOnly(2026, 11, 29), Status = "Draft" };
        Orders.Create(x);
        return x;
    }
    protected PurchaseOrderItem NewItem()
    {
        var x = new PurchaseOrderItem { OrderId = NewOrder().Id, ProductId = NewProduct().Id, Quantity = 2, UnitPrice = 10.50m };
        Items.Create(x);
        return x;
    }
    public void Dispose()
    {
        try { Transaction.Rollback(); }
        finally { Transaction.Dispose(); Connection.Dispose(); }
    }
}
