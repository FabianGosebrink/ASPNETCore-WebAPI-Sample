using Mapster;
using SampleWebApiAspNetCore.Entities;

namespace SampleWebApiAspNetCore.Helpers;

/// <summary>
/// Mappings that are not name-for-name. Everything else is mapped by Mapster's conventions.
/// </summary>
public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // v2 renamed "created" to "createdAt"
        config.NewConfig<FoodEntity, Dtos.V2.FoodDto>()
            .Map(dto => dto.CreatedAt, entity => entity.Created);
    }
}
