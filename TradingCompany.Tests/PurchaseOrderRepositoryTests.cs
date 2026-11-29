using Xunit;
namespace TradingCompany.Tests;

// Окремий клас інтеграційних тестів для сутності PurchaseOrder.
public class PurchaseOrderRepositoryTests : DatabaseTest
{
    [Fact]
    public void Create_And_GetById_ReturnSavedEntity()
    {
        // Arrange + Act: допоміжний метод створює рядок через справжній DAL.
        var x = NewOrder();
        Assert.True(x.Id > 0);
        var actual = Orders.GetById(x.Id);
        // Assert: перевіряємо, що всі дані записані та прочитані правильно.
        Assert.NotNull(actual);
        Assert.Equal(x.SupplierId, actual.SupplierId);
        Assert.Equal(x.OrderDate, actual.OrderDate);
        Assert.Equal(x.Status, actual.Status);
    }

    [Fact]
    public void GetAll_ContainsCreatedEntity()
    {
        var x = NewOrder();
        Assert.Contains(Orders.GetAll(), row => row.Id == x.Id);
    }

    [Fact]
    public void Update_ChangesSavedValues()
    {
        var x = NewOrder();
        x.Status = "Ordered";
        x.OrderDate = new DateOnly(2026, 12, 1);
        Assert.True(Orders.Update(x));
        var actual = Orders.GetById(x.Id);
        Assert.NotNull(actual);
        Assert.Equal("Ordered", actual.Status);
        Assert.Equal(new DateOnly(2026, 12, 1), actual.OrderDate);
    }

    [Fact]
    public void Delete_RemovesEntity()
    {
        var x = NewOrder();
        Assert.True(Orders.Delete(x.Id));
        Assert.Null(Orders.GetById(x.Id));
        Assert.False(Orders.Delete(x.Id));
    }

    [Fact]
    public void GetById_ReturnsNullForMissingId()
    {
        Assert.Null(Orders.GetById(-1));
        Assert.False(Orders.Delete(-1));
    }

}
