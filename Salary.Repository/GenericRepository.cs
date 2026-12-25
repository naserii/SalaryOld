using Salary.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace Salary.Repository
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        internal Context context;
        internal DbSet<TEntity> dbSet;

        public GenericRepository(Context context)
        {
            this.context = context;
            context.Configuration.LazyLoadingEnabled = false;
            context.Configuration.ProxyCreationEnabled = false;
            this.dbSet = context.Set<TEntity>();
        }
        ///
        /// <summary>
        /// The code Expression<Func<TEntity, bool>> filter means the caller will provide a lambda expression 
        /// based on the TEntity type, and this expression will return a Boolean value. For example, 
        /// if the repository is instantiated for the Student entity type, the code in the calling method 
        /// might specify student => student.LastName == "Smith" for the filter parameter.
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="orderBy">The code Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy 
        /// also means the caller will provide a lambda expression. But in this case, the input 
        /// to the expression is an IQueryable object for the TEntity type. The expression will 
        /// return an ordered version of that IQueryable object. For example, if the repository 
        /// is instantiated for the Student entity type, the code in the calling method might 
        /// specify q => q.OrderBy(s => s.LastName) for the orderBy parameter.</param>
        /// <param name="includeProperties"></param>
        /// <returns></returns>
        /// 

        public virtual IEnumerable<TEntity> Get(Expression<Func<TEntity, bool>> filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, string includeProperties = "")
        {
            try
            {
                IQueryable<TEntity> query = dbSet;
                if (filter != null)
                {
                    query = query.Where(filter);
                }

                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }

                if (orderBy != null)
                {
                    return orderBy(query.AsNoTracking()).ToList();
                }
                else
                {
                    return query.AsNoTracking().ToList();
                }

            }
            catch (Exception ex)
            {
                //Logger.SaveLog(ex.ToString(), LogType.Fatal, ex);
                return null;
            }
        }

        public virtual bool Any(Expression<Func<TEntity, bool>> filter = null)
        {
            try
            {
                IQueryable<TEntity> query = dbSet;
                if (filter != null)
                {
                    return query.Any(filter);
                }
                else
                {
                    return query.Any();
                }

            }
            catch (Exception ex)
            {
                //Logger.SaveLog(ex.ToString(), LogType.Fatal, ex);
                return false;
            }
        }

        public virtual TEntity GetByID(object id)
        {
            return dbSet.Find(id);
        }

        public virtual void Insert(TEntity entity)
        {
            dbSet.Add(entity);

        }

        public virtual void Insert(List<TEntity> entityList)
        {
            dbSet.AddRange(entityList);

        }

        public virtual void Delete(int id)
        {
            TEntity entityToDelete = dbSet.Find(id);
            Delete2(entityToDelete);
        }

        public virtual void Delete2(TEntity entityToDelete)
        {
            if (context.Entry(entityToDelete).State == EntityState.Detached)
            {
                dbSet.Attach(entityToDelete);
            }
            dbSet.Remove(entityToDelete);
        }

        public virtual void Update(TEntity entityToUpdate)
        {
            dbSet.Attach(entityToUpdate);
            context.Entry(entityToUpdate).State = EntityState.Modified;
        }
    }


}
