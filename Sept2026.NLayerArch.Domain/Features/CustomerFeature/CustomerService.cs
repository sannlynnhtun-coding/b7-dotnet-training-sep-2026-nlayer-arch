using Microsoft.EntityFrameworkCore;
using Sept2026.NLayerArch.DataAccess.AppDbContextModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sept2026.NLayerArch.Domain.Features.CustomerFeature;

// Ctrl + R, I
public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Customer>> CustomerList()
    {
        List<Customer> lst = await _db.Customers
            .AsNoTracking()
            .ToListAsync();

        return lst;
    }
}
