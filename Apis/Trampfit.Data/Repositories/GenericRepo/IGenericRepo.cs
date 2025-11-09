using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Trampfit.Data.Repositories.GenericRepo
{
    public interface IGenericRepo<T> where T : class
    {
        #region Get Methods
        /// <summary>
        /// Returns all entities of type <typeparamref name="T"/>.
        /// </summary>
        /// <returns>All records from the corresponding table.</returns>
        IEnumerable<T> GetAll();

        /// <summary>
        /// Retrieves a single entity of type <typeparamref name="T"/> that matches the specified filter condition.
        /// </summary>
        /// <param name="filter">An expression used to filter the entity.</param>
        /// <returns>The matching entity if found; otherwise, null.</returns>
        T GetByID(Expression<Func<T,bool>> filter);
        #endregion

        #region Post Methods
        /// <summary>
        /// Adds the specified entity of type <typeparamref name="T"/> to the context for insertion into the database.
        /// </summary>
        /// <param name="entity">The entity to insert.</param>
        void Add(T entity);

        /// <summary>
        /// Adds multiple entities of type <typeparamref name="T"/> to the data source in a single operation.
        /// </summary>
        /// <param name="entities">The collection of entities to be added.</param>
        void AddRange(List<T> entities);
        #endregion

        #region Put Methods
        /// <summary>
        /// Marks the specified entity of type <typeparamref name="T"/> as modified so that its changes are saved to the database.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        void Update(T entity);

        /// <summary>
        /// Updates multiple entities of type <typeparamref name="T"/> in the data source in a single operation.
        /// </summary>
        /// <param name="entities">The collection of entities with updated values.</param>
        void UpdateRange(List<T> entity);
        #endregion

        #region Delete Methods
        /// <summary>
        /// Removes the specified entity of type <typeparamref name="T"/> from the data source.
        /// </summary>
        /// <param name="entity">The entity instance to remove.</param>
        void Remove(T entity);

        /// <summary>
        /// Removes multiple entities of type <typeparamref name="T"/> from the data source in a single operation.
        /// </summary>
        /// <param name="entities">The collection of entities to remove.</param>
        void RemoveRange(List<T> entity);
        #endregion

        void SaveChanges();
    }
}
