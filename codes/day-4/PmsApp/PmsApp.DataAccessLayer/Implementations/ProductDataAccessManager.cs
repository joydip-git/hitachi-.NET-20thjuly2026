using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DTOs;

namespace PmsApp.DataAccessLayer.Implementations
{
    public class ProductDataAccessManager : IDataAccessManager<Product, int>
    {
        public Product Add(Product data)
        {
            throw new NotImplementedException();
        }

        public Product Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Product? Get(int id)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyCollection<Product> GetAll()
        {
            throw new NotImplementedException();
        }

        public Product Update(int id, Product data)
        {
            throw new NotImplementedException();
        }
    }
}
