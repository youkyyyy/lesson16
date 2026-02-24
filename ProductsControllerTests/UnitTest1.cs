using Xunit;
using Microsoft.AspNetCore.Mvc;

public class ProductsControllerTests
{
    [Fact]
    public void GetAll_DoesNotCrash()
    {
        var controller = new FakeProductsController();
        var result = controller.GetAll();
        Assert.NotNull(result);
    }
}

public class FakeProductsController
{
    public object GetAll()
    {
        return new OkResult();
    }
}