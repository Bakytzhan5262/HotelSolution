using Hotel.Core.DTOs;
using Hotel.Core.Entities;

namespace Hotel.Core.Mapping;

public static class SimpleMapper
{
    public static Product ToEntity(this ProductDto dto) =>
        new() { Name = dto.Name, Price = dto.Price, Description = dto.Description };

    public static void MapTo(this ProductDto dto, Product entity)
    {
        entity.Name = dto.Name;
        entity.Price = dto.Price;
        entity.Description = dto.Description;
    }
}
