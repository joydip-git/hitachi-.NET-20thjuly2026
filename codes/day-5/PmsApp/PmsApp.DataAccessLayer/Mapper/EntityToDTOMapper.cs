using AutoMapper;
using PmsApp.DTOs;
using PmsApp.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PmsApp.DataAccessLayer.Mapper
{
    public class EntityToDTOMapper : Profile
    {
        public EntityToDTOMapper()
        {
            this.CreateMap<ProductEntity, Product>().ReverseMap();
            this.CreateMap<UserEntity, User>().ReverseMap();

            //this.CreateMap<ProductEntity, Product>()
            //    .ForMember<int>(
            //    p => p.ProductId,
            //    (mapper) => mapper.MapFrom(pe => pe.ProductId))
            //    .ForMember<string>(
            //    p => p.ProductName,
            //    (config) => config.MapFrom(pe => pe.ProductName))
            //    .ReverseMap();
        }
    }
}
