using Sept2026.NLayerArch.DataAccess.AppDbContextModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sept2026.NLayerArch.Domain.Features.CustomerFeature;

public class FakeCustomerService : ICustomerService
{
    public async Task<List<Customer>> CustomerList()
    {
        List<Customer> lst = new List<Customer>();
        lst.Add(new Customer
        {
            CustomerId = 1,
            CustomerName = "Customer 1",
            ContactName = "Contact 1",
            Address = "Address 1",
            City = "City 1",
            PostalCode = "PostalCode 1",
            Country = "Country 1"
        });
        lst.Add(new Customer
        {
            CustomerId = 2,
            CustomerName = "Customer 2",
            ContactName = "Contact 2",
            Address = "Address 2",
            City = "City 2",
            PostalCode = "PostalCode 2",
            Country = "Country 2"
        });
        return lst;
    }
}
