using Xunit;
namespace TradingCompany.Tests;

// Окремий клас інтеграційних тестів для сутності Supplier.
public class SupplierRepositoryTests : DatabaseTest
{
    [Fact]
    public void Create_And_GetById_ReturnSavedEntity()
    {
        // Arrange + Act: допоміжний метод створює рядок через справжній DAL.
        var x = NewSupplier();
        Assert.True(x.Id > 0);
        var actual = Suppliers.GetById(x.Id);
        // Assert: перевіряємо, що всі дані записані та прочитані правильно.
        Assert.NotNull(actual);
        Assert.Equal(x.Name, actual.Name);
        Assert.Equal(x.Phone, actual.Phone);
        Assert.Equal(x.Email, actual.Email);
    }

    [Fact]
    public void GetAll_ContainsCreatedEntity()
    {
        var x = NewSupplier();
        Assert.Contains(Suppliers.GetAll(), row => row.Id == x.Id);
    }

    [Fact]
    public void Update_ChangesSavedValues()
    {
        var x = NewSupplier();
        x.Name = "Updated supplier";
        Assert.True(Suppliers.Update(x));
        var actual = Suppliers.GetById(x.Id);
        Assert.NotNull(actual);
        Assert.Equal("Updated supplier", actual.Name);
    }

    [Fact]
    public void Delete_RemovesEntity()
    {
        var x = NewSupplier();
        Assert.True(Suppliers.Delete(x.Id));
        Assert.Null(Suppliers.GetById(x.Id));
        Assert.False(Suppliers.Delete(x.Id));
    }

    [Fact]
    public void GetById_ReturnsNullForMissingId()
    {
        Assert.Null(Suppliers.GetById(-1));
        Assert.False(Suppliers.Delete(-1));
    }

}
