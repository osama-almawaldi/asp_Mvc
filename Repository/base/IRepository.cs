
namespace Bootcamp2_AspMVC.Repository.@base
{
	
        public interface IRepository<T> where T : class
        {
            IEnumerable<T> FindAll();
            T FindById(int id);
            void Add(T entity);
            void Update(T entity);
            void Delete(T entity);



        }
    }



