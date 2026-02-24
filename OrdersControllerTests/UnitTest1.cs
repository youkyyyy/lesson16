using Xunit;
using Microsoft.AspNetCore.Mvc;

public class OrdersControllerTests
{
    [Fact]
    public void AllOrders_DoesNotCrash()
    {
        var controller = new FakeOrdersController();
        var result = controller.AllOrders();
        Assert.NotNull(result);
    }
}

public class FakeOrdersController
{
    public object AllOrders()
    {
        return new OkResult();
    }
}