using GymSystemDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity:BaseEntity,new()
    {
        #region    Add -Update -Delete -GetAll -GetById Abstraction
        TEntity? GetById(int id);

        IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null);

        void Add(TEntity entity);

        void Update(TEntity entity);

        void Delete(TEntity entity); 
        #endregion

    }
}
