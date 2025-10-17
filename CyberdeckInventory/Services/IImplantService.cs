using CyberdeckInventory.Dto;
using CyberdeckInventory.Models;
using System.Collections.Concurrent;

namespace CyberdeckInventory.Services
{
    public interface IImplantService
    {
        Implant GetById(Guid id);
        IEnumerable<Implant> GetAvailableImplants(string? key);
        IEnumerable<Implant> GetSortedBy(string type, bool isAsc);
        bool BuyImplant(Guid id);
        Implant AddImplant(Implant dto);
    }
}
