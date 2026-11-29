using Xunit;
namespace TradingCompany.Tests;

// Окремий клас інтеграційних тестів для сутності PurchaseOrderItem.
public class PurchaseOrderItemRepositoryTests : DatabaseTest
{
    [Fact]
    public void Create_And_GetById_ReturnSavedEntity()
    {
        // Arrange + Act: допоміжний метод створює рядок через справжній DAL.
        var x = NewItem();
        Assert.True(x.Id > 0);
        var actual = Items.GetById(x.Id);
        // Assert: перевіряємо, що всі дані записані та прочитані правильно.
        Assert.NotNull(actual);
        Assert.Equal(x.OrderId, actual.OrderId);
        Assert.Equal(x.ProductId, actual.ProductId);
        Assert.Equal(x.Quantity, actual.Quantity);
        Assert.Equal(x.UnitPrice, actual.UnitPrice);
    }

    [Fact]
    public void GetAll_ContainsCreatedEntity()
    {
        var x = NewItem();
        Assert.Contains(Items.GetAll(), row => row.Id == x.Id);
    }

    [Fact]
    public void Update_ChangesSavedValues()
    {
        var x = NewItem();
        x.Quantity = 9;
        x.UnitPrice = 20m;
        Assert.True(Items.Update(x));
        var actual = Items.GetById(x.Id);
        Assert.NotNull(actual);
        Assert.Equal(9, actual.Quantity);
        Assert.Equal(20m, actual.UnitPrice);
    }

    [Fact]
    public void Delete_RemovesEntity()
    {
        var x = NewItem();
        Assert.True(Items.Delete(x.Id));
        Assert.Null(Items.GetById(x.Id));
        Assert.False(Items.Delete(x.Id));
    }

    [Fact]
    public void GetById_ReturnsNullForMissingId()
    {
        Assert.Null(Items.GetById(-1));
        Assert.False(Items.Delete(-1));
    }

}
