using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Trampfit.Data.Context;

namespace Trampfit.Data.Repositories.GenericRepo
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly DbSet<T> Entity;
        private readonly Context.AppContext _Db;
        public GenericRepo(Context.AppContext Db)
        {
            _Db = Db;
            Entity = Db.Set<T>();
        }

        #region Get Methods
        public IEnumerable<T> GetAll()
        {
            return Entity.ToList();
        }

        public T GetByID(Expression<Func<T,bool>> filter)
        {
            return Entity.FirstOrDefault(filter);
        }
        #endregion

        #region Post Methods
        public void Add(T entity)
        {
            Entity.Add(entity);
        }
        public void AddRange(List<T> entities)
        {
            Entity.AddRange(entities);
        }

        #endregion

        #region Put Methods
        public void Update(T entity)
        {
            Entity.Update(entity);
        }
        public void UpdateRange(List<T> entities) 
        {
            Entity.UpdateRange(entities);
        }
        #endregion

        #region Delete Methods
        public void Remove(T entity) 
        {
            Entity.Remove(entity);
        }

        public void RemoveRange(List<T> entities) 
        {
            Entity.RemoveRange(entities);
        }
        #endregion

        public void SaveChanges() 
        {
            _Db.SaveChanges();
        }
    }
}
