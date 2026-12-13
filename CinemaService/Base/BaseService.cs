using AutoMapper;
using CinemaDomain.Base;
using CinemaRepository.Base;
using FluentValidation;

namespace CinemaService.Base
{
    public class BaseService<TypeEntity> : IBaseService<TypeEntity> where TypeEntity : IBaseEntity
    {
        private readonly IBaseRepository<TypeEntity> _baseRepository;
        private readonly IMapper _mapper;

        public BaseService(IBaseRepository<TypeEntity> baseRepository, IMapper mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }

        private void Validate(TypeEntity obj, AbstractValidator<TypeEntity> validator)
        {
            validator.ValidateAndThrow(obj);
        }

        private TypeOutputModel MapOutput<TypeOutputModel>(TypeEntity entity) where TypeOutputModel : class
        {
            if (typeof(TypeOutputModel) == typeof(TypeEntity))
                return (TypeOutputModel)(object)entity;

            return _mapper.Map<TypeOutputModel>(entity);
        }

        public TypeOutputModel Create<TypeInputModel, TypeOutputModel, TypeValidator>(TypeEntity entity)
            where TypeInputModel : class
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>
        {
            Validate(entity, Activator.CreateInstance<TypeValidator>());
            _baseRepository.Create(entity);
            return MapOutput<TypeOutputModel>(entity);
        }

        public TypeOutputModel? ReadById<TypeOutputModel>(int id, IList<string>? includes = null)
            where TypeOutputModel : class
        {
            var entity = _baseRepository.ReadById(id, includes);
            if (entity is null)
                return null;

            return MapOutput<TypeOutputModel>(entity);
        }

        public IEnumerable<TypeOutputModel> ReadAll<TypeOutputModel>(IList<string>? includes = null)
            where TypeOutputModel : class
        {
            var entities = _baseRepository.ReadAll(includes);
            return entities.Select(MapOutput<TypeOutputModel>);
        }

        public TypeOutputModel Update<TypeInputModel, TypeOutputModel, TypeValidator>(TypeEntity entity)
            where TypeInputModel : class
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>
        {
            Validate(entity, Activator.CreateInstance<TypeValidator>());
            _baseRepository.Update(entity);
            return MapOutput<TypeOutputModel>(entity);
        }

        public void Delete(int id)
        {
            _baseRepository.Delete(id);
        }
    }
}
