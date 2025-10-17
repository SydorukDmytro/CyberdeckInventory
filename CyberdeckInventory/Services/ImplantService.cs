using CyberdeckInventory.Configuration;
using CyberdeckInventory.Dto;
using CyberdeckInventory.Extensions.Mappers;
using CyberdeckInventory.Models;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace CyberdeckInventory.Services
{
    public class ImplantService : IImplantService
    {
        private readonly ConcurrentDictionary<Guid, Implant> _implants = new();
        public IEnumerable<Implant> Implants => _implants.Values.ToList();
        private readonly string _premiumKey;

        public ImplantService(IOptions<PremiumSettings> options)
        {
            _premiumKey = options.Value.PremiumKey;
            SeedData();
        }

        public Implant? GetById(Guid id)
        {
            _implants.TryGetValue(id, out var implant);
            return implant;
        }

        public Implant AddImplant(Implant implant)
        {
            if(implant == null)
            {
                throw new ArgumentNullException(nameof(implant));
            }

            var name = implant.Name?.Trim();
            var manuf = implant.Manufacturer?.Trim();
            var slot = implant.Slot?.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(manuf) || string.IsNullOrWhiteSpace(slot))
                throw new ArgumentException("Name, Manufacturer and Slot are required.");

            bool alreadyExists = _implants.Values.Any(i =>
                i.Name.Equals(implant.Name, StringComparison.OrdinalIgnoreCase) &&
                i.Manufacturer.Equals(implant.Manufacturer, StringComparison.OrdinalIgnoreCase));
            if (alreadyExists)
            {
                throw new InvalidOperationException("Implant already exists (same name + manufacturer).");
            }

            if(!_implants.TryAdd(implant.Id, implant))
            {
                throw new InvalidOperationException("Failed to add implant.");
            }
            return implant;
        }

        public bool BuyImplant(Guid id)
        {
            return _implants.TryRemove(id, out _);
        }

        public IEnumerable<Implant> GetAvailableImplants(string? key)
        {
            bool hasAccess = string.Equals(key, _premiumKey, StringComparison.OrdinalIgnoreCase);
            return hasAccess
                ? _implants.Values.ToList()
                : _implants.Values.Where(i => !i.IsPremium).ToList();
        }

        public IEnumerable<Implant> GetSortedBy(string type, bool isAsc)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Sort type cannot be empty.", nameof(type));
            var implants = _implants.Values;
            var key = type.Trim().ToLowerInvariant();
            var sorted = key switch
            {
                "manufacturer" => isAsc
                    ? implants.OrderBy(i => i.Manufacturer, StringComparer.OrdinalIgnoreCase)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                    : implants.OrderByDescending(i => i.Manufacturer, StringComparer.OrdinalIgnoreCase)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase),

                "slot" => isAsc
                    ? implants.OrderBy(i => i.Slot, StringComparer.OrdinalIgnoreCase)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                    : implants.OrderByDescending(i => i.Slot, StringComparer.OrdinalIgnoreCase)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase),

                "price" => isAsc
                    ? implants.OrderBy(i => i.Price)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                    : implants.OrderByDescending(i => i.Price)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase),

                "rarity" => isAsc
                    ? implants.OrderBy(i => i.Rarity)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                    : implants.OrderByDescending(i => i.Rarity)
                              .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase),

                _ => throw new ArgumentException("Invalid sort type. Use 'manufacturer', 'slot', 'price' or 'rarity'.")
            };
            return sorted.ToList();
        }

        private void SeedData()
        {
            var implants = new List<Implant>
            {
                new Implant
                {
                    Name = "Kiroshi 'The Oracle' Optics",
                    Manufacturer = "Kiroshi",
                    Slot = "Eyes",
                    Price = 14500,
                    Rarity = Rarity.Legendary,
                    Description = "Advanced optical implant capable of highlighting enemies, cameras, and turrets through walls within scanning range. Provides enhanced threat detection and zoom capabilities.",
                    IsPremium = true
                },
                new Implant
                {
                    Name = "Gorilla Arms",
                    Manufacturer = "Arasaka",
                    Slot = "Arms",
                    Price = 8200,
                    Rarity = Rarity.Epic,
                    Description = "Massively increases melee damage and carrying capacity. Allows forced opening of doors.",
                    IsPremium = false
                },
                new Implant
                {
                    Name = "Sandevistan Mk. IV",
                    Manufacturer = "Militech",
                    Slot = "Nervous System",
                    Price = 18700,
                    Rarity = Rarity.Iconic,
                    Description = "Temporarily slows down time during combat, improving reflexes and precision.",
                    IsPremium = true
                },
                new Implant
                {
                    Name = "Reinforced Tendons",
                    Manufacturer = "Biotechnica",
                    Slot = "Legs",
                    Price = 6400,
                    Rarity = Rarity.Rare,
                    Description = "Allows double jumps and improved mobility.",
                    IsPremium = false
                },
                new Implant
                {
                    Name = "Subdermal Armor",
                    Manufacturer = "Arasaka",
                    Slot = "Skin",
                    Price = 5200,
                    Rarity = Rarity.Uncommon,
                    Description = "Increases overall damage resistance and mitigates physical trauma.",
                    IsPremium = false
                },
                new Implant
                {
                    Name = "Microgenerator",
                    Manufacturer = "Militech",
                    Slot = "Circulatory System",
                    Price = 3100,
                    Rarity = Rarity.Common,
                    Description = "Releases an electric shock when health drops below 15%.",
                    IsPremium = false
                },
                new Implant
                {
                    Name = "Pain Editor",
                    Manufacturer = "Arasaka",
                    Slot = "Immune System",
                    Price = 9800,
                    Rarity = Rarity.Epic,
                    Description = "Reduces damage taken and dulls pain response for prolonged combat endurance.",
                    IsPremium = false
                }
            };

            foreach (var implant in implants)
                _implants.TryAdd(implant.Id, implant);
        }
    }
}
