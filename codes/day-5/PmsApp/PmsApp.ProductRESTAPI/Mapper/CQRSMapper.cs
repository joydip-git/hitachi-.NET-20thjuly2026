using AutoMapper;
using PmsApp.DTOs;
using PmsApp.ProductRESTAPI.Models;

namespace PmsApp.ProductRESTAPI.Mapper
{
    public class CQRSMapper : Profile
    {
        public CQRSMapper()
        {
            this.CreateMap<ProductRequest, Product>();
            this.CreateMap<Product, ProductResponse>();

        }
    }
}
