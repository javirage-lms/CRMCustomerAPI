using CRMCustomerAPI.Data;
using CRMCustomerAPI.Models;
using CRMCustomerAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Xunit;
using CRMCustomerAPI.DTOs;

namespace CRMCustomerAPI.Tests;

public class CustomersControllerTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Create_ShouldReturnCreated_WhenDataIsValid()
    {
        await using var context = CreateDbContext();
        var controller = new CustomerController(context);

        var dto = new CustomerCreateDto
        (
            "Ana López",
            "ana@ejemplo.com",
            "+34 600 123 456",
            "Acme"
        );

        var result = await controller.CreateCustomer(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        Assert.Equal(1, await context.Customers.CountAsync());
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        await using var context = CreateDbContext();
        var controller = new CustomerController(context);

        var result = await controller.GetCustomer(999);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ShouldRemoveCustomer_WhenCustomerExists()
    {
        await using var context = CreateDbContext();
        context.Customers.Add(new Customer
        {
            Name = "Carlos Ruiz",
            Email = "carlos@ejemplo.com"
        });
        await context.SaveChangesAsync();

        var controller = new CustomerController(context);
        var customerId = await context.Customers.Select(c => c.Id).FirstAsync();

        var result = await controller.DeleteCustomer(customerId);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(await context.Customers.ToListAsync());
    }
}