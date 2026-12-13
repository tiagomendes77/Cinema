using CinemaDomain.Base;
using CinemaRepository.Context;
using Microsoft.EntityFrameworkCore;

namespace CinemaRepository.Base
{
    public class BaseRepository<TypeEntity> : IBaseRepository<TypeEntity> where TypeEntity : BaseEntity
    {
        protected readonly MyDBContext _myDBContext;

        public BaseRepository(MyDBContext myDBContext)
        {
            _myDBContext = myDBContext;
        }

        public void Create(TypeEntity entity)
        {
            try
            {
                _myDBContext.Set<TypeEntity>().Add(entity);
                _myDBContext.SaveChanges();
            }
            catch
            {
                _myDBContext.ChangeTracker.Clear();
                throw;
            }
        }

        public TypeEntity? ReadById(int id, IList<string>? includes = null)
        {
            IQueryable<TypeEntity> query = _myDBContext.Set<TypeEntity>();

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query.FirstOrDefault(x => x.Id == id);
        }

        public IList<TypeEntity> ReadAll(IList<string>? includes = null)
        {
            IQueryable<TypeEntity> query = _myDBContext.Set<TypeEntity>();

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query.ToList();
        }

        public void Update(TypeEntity entity)
        {
            try
            {
                var localEntity = _myDBContext.Set<TypeEntity>()
                    .Local
                    .FirstOrDefault(existingEntity => existingEntity.Id == entity.Id);

                if (localEntity is not null)
                {
                    if (!ReferenceEquals(localEntity, entity))
                    {
                        _myDBContext.Entry(localEntity).CurrentValues.SetValues(entity);
                    }

                    if (_myDBContext.Entry(localEntity).State == EntityState.Unchanged)
                    {
                        _myDBContext.Entry(localEntity).State = EntityState.Modified;
                    }
                }
                else
                {
                    _myDBContext.Set<TypeEntity>().Update(entity);
                }

                _myDBContext.SaveChanges();
            }
            catch
            {
                _myDBContext.ChangeTracker.Clear();
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                var entity = ReadById(id);
                if (entity is null)
                    return;

                _myDBContext.Set<TypeEntity>().Remove(entity);
                _myDBContext.SaveChanges();
            }
            catch
            {
                _myDBContext.ChangeTracker.Clear();
                throw;
            }
        }
    }
}
