using Sept2026.NLayerArch.DataAccess.AppDbContextModels;

namespace Sept2026.NLayerArch.Domain.Features.CustomerFeature
{
    public interface ICustomerService
    {
        Task<List<Customer>> CustomerList();
    }
}