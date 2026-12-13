using CinemaDomain.Base;

namespace CinemaRepository.Base
{
    public interface IBaseRepository<TypeEntity> where TypeEntity : IBaseEntity
    {
        void Create(TypeEntity entity);
        TypeEntity? ReadById(int id, IList<string>? includes = null);
        IList<TypeEntity> ReadAll(IList<string>? includes = null);
        void Update(TypeEntity entity);
        void Delete(int id);
    }
}
