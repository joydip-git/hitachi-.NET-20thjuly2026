using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DTOs;
using System.Collections.Immutable;

namespace PmsApp.Services
{
    public class ProductService(IDataAccessManager<Product, int> dao) : IProductBusinessService
    {
        private readonly IDataAccessManager<Product, int> dao = dao;
        public Product EditProduct(int id, Product data)
        {
            throw new NotImplementedException();
        }

        public Product? FetchProduct(int id)
        {
            try
            {
                if (id > 0)
                {
                    return dao.Get(id);
                }
                else
                    throw new ArgumentException($"{nameof(id)} is invalid");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IReadOnlyCollection<Product>? FetchProducts(ProductSortChoice? choice = null)
        {
            try
            {
                var products = dao.GetAll();
                var res = choice switch
                {
                    ProductSortChoice.SortById => products.OrderBy(p => p.ProductId),
                    ProductSortChoice.SortByName => products.OrderBy(p => p.ProductName),
                    ProductSortChoice.SortByPrice => products.OrderBy(p => p.Price),
                    _ => products.OrderBy(p => p.ProductId)
                };
                return [.. res];


                //IEnumerable<Product> sortedProducts;
                //switch (choice)
                //{
                //    case ProductSortChoice.SortById:
                //        sortedProducts = products.OrderBy(p => p.ProductId);
                //        break;
                //    case ProductSortChoice.SortByName:
                //        sortedProducts = products.OrderBy(p => p.ProductName);
                //        break;
                //    case ProductSortChoice.SortByPrice:
                //        sortedProducts = products.OrderBy(p => p.Price);
                //        break;
                //    default:
                //        sortedProducts = products.OrderBy(p => p.ProductId);
                //        break;
                //}
                //var res = sortedProducts.ToImmutableList();
                //return res;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IReadOnlyCollection<Product> FetchProductsByName(string name)
        {
            try
            {
                var products = dao.GetAll();
                if (products.Count != 0)
                {
                   return products.Where(p => p.ProductName.ToLower().Contains(name)).ToImmutableList();
                }
                return [];
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Product InsertProduct(Product data)
        {
            try
            {
                //validation logic
                return dao.Add(data);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Product RemoveProduct(int id)
        {
            throw new NotImplementedException();
        }
    }
}
