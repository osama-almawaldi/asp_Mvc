using Bootcamp2_AspMVC.Models;
using Bootcamp2_AspMVC.Repository.@base;

namespace Bootcamp2_AspMVC.Repository.Base
{
    public interface IUnitOfWork
    {
        IRepoProduct Products { get; }

        IRepository<Category> Categories { get; }

        IRepository<Employee> Employees { get; }

        void Save();
    }
}