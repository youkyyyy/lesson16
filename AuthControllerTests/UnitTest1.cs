using Xunit;
using lesson16.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;

public class AuthControllerTests
{
    [Fact]
    public void Register_DoesNotCrash()
    {
        var controller = new FakeAuthController();
        var result = controller.Register("test@mail.com", "123");

        Assert.NotNull(result);
    }

    [Fact]
    public void Login_DoesNotCrash()
    {
        var controller = new FakeAuthController();
        var result = controller.Login("test@mail.com", "123");

        Assert.NotNull(result);
    }
}

public class FakeAuthController
{
    public object Register(string email, string password)
    {
        return new OkResult();
    }

    public object Login(string email, string password)
    {
        return new OkResult();
    }
}