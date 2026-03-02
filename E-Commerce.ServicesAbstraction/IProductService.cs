using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServicesAbstraction
{
    public interface IProductService
    {
        // Get All Products Return IEnumerable Of Products Data Which Will be
        // {Id , Name, Description , PictureUrl , Price , ProductBrand, ProductType}  ==>  Product DTO

        Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams);

        // Get Product By Id Return Product Data Which Will be
        // {Id , Name, Description , PictureUrl , Price , ProductBrand, ProductType}  ==>  Product DTO

        Task<Result<ProductDTO>> GetProductByIdAsync(int id);

        // Get All Brands Return IEnumerable Of Brands Data Which Will be
        // {Id , Name} ==> Brand DTO
        Task<IEnumerable<BrandDTO>> GetAllBrandsAsync();

        // Get All Types Return IEnumerable Of Types Data Which Will be
        // {Id , Name} ==> Type DTO

        Task<IEnumerable<TypeDTO>> GetAllTypesAsync();  



    }
}
