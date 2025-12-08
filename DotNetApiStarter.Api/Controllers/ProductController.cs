using AutoMapper;
using DotNetApiStarter.Api.Models.Common;
using DotNetApiStarter.Api.Models.DTOs;
using DotNetApiStarter.Api.Models.Product;
using DotNetApiStarter.Application.Service;
using DotNetApiStarter.Domain.Entities;
using DotNetApiStarter.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DotNetApiStarter.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(IProductService service, IMapper mapper)
        {
            _productService = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<ProductResponseDto>>(products));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            return Ok(_mapper.Map<ProductResponseDto>(product));
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            var created = await _productService.CreateAsync(product);
            return Ok(_mapper.Map<ProductResponseDto>(created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            var updated = await _productService.UpdateAsync(id, product);

            if (updated == null) return NotFound();

            return Ok(_mapper.Map<ProductResponseDto>(updated));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _productService.DeleteAsync(id);
            if (!success)
                return NotFound("Product not found".ToFail<string>());

            return Ok("Deleted successfully".ToSuccess());
        }
    }
}
