using Xunit;
namespace TradingCompany.Tests;

// Окремий клас інтеграційних тестів для сутності Product.
public class ProductRepositoryTests : DatabaseTest
{
    [Fact]
    public void Create_And_GetById_ReturnSavedEntity()
    {
        // Arrange + Act: допоміжний метод створює рядок через справжній DAL.
        var x = NewProduct();
        Assert.True(x.Id > 0);
        var actual = Products.GetById(x.Id);
        // Assert: перевіряємо, що всі дані записані та прочитані правильно.
        Assert.NotNull(actual);
        Assert.Equal(x.Name, actual.Name);
        Assert.Equal(x.Sku, actual.Sku);
        Assert.Equal(x.UnitPrice, actual.UnitPrice);
        Assert.Equal(x.StockQuantity, actual.StockQuantity);
    }

    [Fact]
    public void GetAll_ContainsCreatedEntity()
    {
        var x = NewProduct();
        Assert.Contains(Products.GetAll(), row => row.Id == x.Id);
    }

    [Fact]
    public void Update_ChangesSavedValues()
    {
        var x = NewProduct();
        x.StockQuantity = 77;
        x.UnitPrice = 25.75m;
        Assert.True(Products.Update(x));
        var actual = Products.GetById(x.Id);
        Assert.NotNull(actual);
        Assert.Equal(77, actual.StockQuantity);
        Assert.Equal(25.75m, actual.UnitPrice);
    }

    [Fact]
    public void Delete_RemovesEntity()
    {
        var x = NewProduct();
        Assert.True(Products.Delete(x.Id));
        Assert.Null(Products.GetById(x.Id));
        Assert.False(Products.Delete(x.Id));
    }

    [Fact]
    public void GetById_ReturnsNullForMissingId()
    {
        Assert.Null(Products.GetById(-1));
        Assert.False(Products.Delete(-1));
    }

    [Fact]
    public void Search_FindsSku()
    {
        var x = NewProduct();
        var rows = Products.Search(x.Sku, "price", false);
        Assert.Single(rows);
        Assert.Equal(x.Id, rows[0].Id);
    }

    [Fact]
    public void Search_SortsByPriceDescending()
    {
        string prefix = Guid.NewGuid().ToString("N");
        var first = NewProduct(); first.Sku = prefix + "A"; first.UnitPrice = 1m; Products.Update(first);
        var second = NewProduct(); second.Sku = prefix + "B"; second.UnitPrice = 2m; Products.Update(second);
        var rows = Products.Search(prefix, "price", true);
        Assert.Equal(2, rows.Count);
        Assert.Equal(second.Id, rows[0].Id);
        Assert.Equal(first.Id, rows[1].Id);
    }

}
