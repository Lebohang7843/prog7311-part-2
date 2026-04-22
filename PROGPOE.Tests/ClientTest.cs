using Xunit;
using Microsoft.EntityFrameworkCore;
using PROGPOE.Data;
using PROGPOE.Models;
using System.Linq;

public class ClientTests
{
    private AppDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("TestDB")
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void Can_Add_Client()
    {
        // Arrange
        var context = GetDbContext();

        var client = new Client
        {
            Name = "Test Client",
            ContactDetails = "123456789",
            Region = "Gauteng"
        };

        // Act
        context.Clients.Add(client);
        context.SaveChanges();

        // Assert
        var result = context.Clients.FirstOrDefault();

        Assert.NotNull(result);
        Assert.Equal("Test Client", result.Name);
    }
}