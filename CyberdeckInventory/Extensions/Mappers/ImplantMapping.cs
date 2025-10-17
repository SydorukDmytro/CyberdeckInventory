using CyberdeckInventory.Dto;
using CyberdeckInventory.Models;

namespace CyberdeckInventory.Extensions.Mappers
{
    public static class ImplantMapping
    {
        public static ImplantDto ToDto(this Implant implant) => new()
        {
            Id = implant.Id,
            Name = implant.Name,
            Manufacturer = implant.Manufacturer,
            Slot = implant.Slot,
            Price = implant.Price,
            Rarity = implant.Rarity.ToString(),
            Description = implant.Description,
            IsPremium = implant.IsPremium,
        };

        public static Implant ToEntity(this CreateImplantDto dto) => new()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Manufacturer = dto.Manufacturer,
            Slot = dto.Slot,
            Price = dto.Price,
            Rarity = dto.Rarity,
            Description = dto.Description,
            IsPremium = dto.IsPremium
        };
    }
}
