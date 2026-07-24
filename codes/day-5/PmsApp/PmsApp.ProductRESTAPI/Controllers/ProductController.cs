using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DTOs;
using PmsApp.ProductRESTAPI.Models;

namespace PmsApp.ProductRESTAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("mypolicy")]
    [Authorize]
    public class ProductController(IProductBusinessService productBo, IMapper mapper) : ControllerBase
    {
        private readonly IProductBusinessService productBo = productBo;
        private readonly IMapper mapper = mapper;

        [Route("all/{choice}")]
        [HttpGet]
        //[Produces("application/json")]
        public ActionResult<IReadOnlyCollection<ProductResponse>?> GetProducts([FromRoute] int choice)
        {
            try
            {
                var dtos = productBo.FetchProducts();
                if (dtos != null && dtos.Count != 0)
                {
                    IList<ProductResponse> responses = [];
                    dtos.ToList().ForEach(dto =>
                    {
                        var response = mapper.Map<ProductResponse>(dto);
                        responses.Add(response);
                    });
                    return this.Ok(responses);
                }
                return this.NoContent();
            }
            catch (Exception e)
            {
                return this.Problem(detail: e.Message);
            }
        }


        [Route("add")]
        [HttpPost]
        public ActionResult<ProductResponse> AddProduct([FromBody] ProductRequest p)
        {
            try
            {
                var addedProduct = productBo.InsertProduct(mapper.Map<Product>(p));
                if (addedProduct != null)
                {
                    var addedResponse = mapper.Map<ProductResponse>(addedProduct);
                    return this.CreatedAtAction(nameof(AddProduct), addedResponse);
                }
                else
                    return this.NoContent();
            }
            catch (Exception e)
            {
                return this.Problem(detail: e.Message);
            }
        }

        [Route("filter")]
        [HttpGet]
        public ActionResult<IReadOnlyCollection<ProductResponse>?> SearchByProductName([FromQuery(Name = "x")] string name)
        {
            try
            {
                var dtos = productBo.FetchProductsByName(name);
                if (dtos.Count != 0)
                {
                    IList<ProductResponse> responses = [];
                    dtos.ToList().ForEach(dto =>
                    {
                        var response = mapper.Map<ProductResponse>(dto);
                        responses.Add(response);
                    });
                    return this.Ok(responses);
                }
                return this.NoContent();
            }
            catch (Exception e)
            {
                return this.Problem(detail: e.Message);
            }
        }
    }
}
