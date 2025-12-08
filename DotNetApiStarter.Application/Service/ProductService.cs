using DotNetApiStarter.Domain.Entities;
using DotNetApiStarter.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetApiStarter.Application.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            return await _repository.AddAsync(product);
        }

        public async Task<Product> UpdateAsync(int id, Product products)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;

            product.Name = products.Name;
            product.Price = products.Price;

            return await _repository.UpdateAsync(id, product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
