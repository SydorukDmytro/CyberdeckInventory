using System.Text.Json.Serialization;

namespace CyberdeckInventory.Dto
{
    public class CreateImplantDto
    {
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Slot { get; set; } = string.Empty;
        public decimal Price { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Rarity Rarity { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsPremium { get; set; }
    }

}
