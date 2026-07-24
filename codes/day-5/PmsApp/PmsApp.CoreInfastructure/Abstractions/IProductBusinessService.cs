using PmsApp.DTOs;

namespace PmsApp.CoreInfastructure.Abstractions
{
    public interface IProductBusinessService : IBusinessService<Product, int, ProductSortChoice>
    {
        IReadOnlyCollection<Product> FetchProductsByName(string name);
    }
}
