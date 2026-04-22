using Xunit;
using Microsoft.EntityFrameworkCore;
using PROGPOE.Data;
using PROGPOE.Models;
using System.Linq;

public class ServiceRequestTests
{
    private AppDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("TestDB_Service")
            .Options;

        return new AppDbContext(options);
    }

    [Fact] // ✅ now it's valid
    public void Can_Add_ServiceRequest()
    {
        var context = GetDbContext();

        var request = new ServiceRequest
        {
            ContractId = 1,
            Description = "Test service",
            CostUSD = 100,
            CostZAR = 1800,
            Status = "Pending"
        };

        context.ServiceRequests.Add(request);
        context.SaveChanges();

        Assert.Equal(1, context.ServiceRequests.Count());
    }
}