using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DTOs;
using PmsApp.Repository.Context;
using PmsApp.Repository.Entities;

namespace PmsApp.DataAccessLayer.Implementations
{
    public class ProductDataAccessManager(HitachiDbContext context, IMapper mapper) : IDataAccessManager<Product, int>
    {
        private readonly HitachiDbContext context = context;
        private readonly IMapper mapper = mapper;

        //public ProductDataAccessManager(HitachiDbContext context)
        //{
        //    this.context = context;
        //}

        public Product Add(Product data)
        {
            try
            {
                var entities = context.Products;
                var entityToAdd = mapper.Map<ProductEntity>(data);
                if (entityToAdd != null)
                {
                    EntityEntry<ProductEntity> entry = entities.Add(entityToAdd);
                    int result = context.SaveChanges();
                    var addedEntity = entry.Entity;
                    return result > 0 ? mapper.Map<Product>(addedEntity) : throw new Exception("product could not be added");
                }
                else
                    throw new Exception("Invalid mapping..");
            }
            catch (Exception)
            {

                throw;
            }
        }

        public Product Delete(int id)
        {
            return new() { ProductCode = "", ProductName = "", ReleaseDate = DateOnly.MaxValue };
        }

        public Product? Get(int id)
        {
            try
            {
                var products = context.Products;
                if (products.Any())
                {
                    var entity = products.Find(id);
                    if (entity != null)
                    {
                        return mapper.Map<Product>(entity);
                    }
                }

                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IReadOnlyCollection<Product> GetAll()
        {
            try
            {
                DbSet<ProductEntity> entities = context.Products;
                if (entities.Any())
                {
                    List<Product> products = [];
                    entities
                        .ToList()
                        .ForEach(
                        (pe) =>
                        {
                            Product p = mapper.Map<Product>(pe);
                            products.Add(p);
                        });

                    return products;
                }
                else
                    return [];
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Product Update(int id, Product data)
        {
            return new() { ProductCode = "", ProductName = "", ReleaseDate = DateOnly.MaxValue };
        }
    }
}
