using CURDUSingAsyncAwaitEx.Models;

namespace CURDUSingAsyncAwaitEx.Respositories
{
    public interface IProduct
    {
        Task<List<Product>> GetAll();
        Task<Product> GetById(Int64 id);
        Task Insert(Product product);
        Task Update(Product product);   
        Task Delete(Int64 id);

    }
}
