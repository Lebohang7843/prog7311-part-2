using Xunit;
using Microsoft.EntityFrameworkCore;
using PROGPOE.Data;
using PROGPOE.Models;
using System;
using System.Linq;

public class ContractTests
{
    private AppDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("TestDB")
            .Options;

        return new AppDbContext(options);
    }

    [Fact] // ✅ CORRECT PLACE
    public void Can_Add_Contract()
    {
        var context = GetDbContext();

        var contract = new Contract
        {
            ClientId = 1,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddMonths(6),
            Status = ContractStatus.Active
        };

        context.Contracts.Add(contract);
        context.SaveChanges();

        Assert.Equal(1, context.Contracts.Count());
    }
}