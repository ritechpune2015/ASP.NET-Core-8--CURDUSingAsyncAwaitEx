using CURDUSingAsyncAwaitEx.Models;
using Microsoft.EntityFrameworkCore;

namespace CURDUSingAsyncAwaitEx.Respositories
{
    public class ProductRepo : IProduct
    {
        CompanyContext cc;
        public ProductRepo(CompanyContext cc)
        {
            this.cc = cc;
        }
        public async Task Delete(long id)
        {
            var rec = await this.cc.Products.FindAsync(id);
            this.cc.Products.Remove(rec);
            await this.cc.SaveChangesAsync();
        }

        public async Task<List<Product>> GetAll()
        {
            return await this.cc.Products.ToListAsync();
        }

        public async Task<Product> GetById(long id)
        {
            return await this.cc.Products.FindAsync(id);
        }

        public async Task Insert(Product product)
        {
            await this.cc.Products.AddAsync(product);
            await this.cc.SaveChangesAsync();   
        }

        public async Task Update(Product product)
        {
            this.cc.Products.Update(product);
            await this.cc.SaveChangesAsync();
        }
    }
}
