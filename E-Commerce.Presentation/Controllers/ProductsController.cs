using E_Commerce.Presentation.Attributes;
using E_Commerce.ServicesAbstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        //GetAllProducts
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [RedisCache]
        //Get : BaseUrl/api/Products
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProducts([FromQuery] ProductQueryParams queryParams)
        {
            var Products = await _productService.GetAllProductsAsync(queryParams);
            return Ok(Products);
        }

        //GetProductById
        [HttpGet("{id}")]
        //Get : BaseUrl/api/Products/1

        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            var Result = await _productService.GetProductByIdAsync(id);
            //if (Product is null) return NotFound(new ProblemDetails()
            //{
            //    Title = "Product Not Found",
            //    Detail =$"Product with id = {id} Not Found",
            //    Status = StatusCodes.Status404NotFound
            //});
            return HandleResult<ProductDTO>(Result);
        }

        //GetAllTypes
        [HttpGet("types")]
        //Get : BaseUrl/api/Products/types

        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
        {
            var Types = await _productService.GetAllTypesAsync();
            return Ok(Types);
        }

        //GetAllBrands
        [HttpGet("brands")]
        //Get : BaseUrl/api/Products/brands

        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
        {
            var Brands = await _productService.GetAllBrandsAsync();
            return Ok(Brands);
        }
    }
}
