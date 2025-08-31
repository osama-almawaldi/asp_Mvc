using Bootcamp2_AspMVC.Models;
using Bootcamp2_AspMVC.Repository.@base;

namespace Bootcamp2_AspMVC.Repository.Base
{
    public interface IRepoProduct : IRepository<Product>
    {

        IEnumerable<Product> FindAllproducts();

    }
}