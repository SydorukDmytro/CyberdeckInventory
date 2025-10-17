namespace CyberdeckInventory.Dto
{
    public class ImplantDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public string Slot { get; set; }
        public decimal Price { get; set; }
        public string Rarity { get; set; }
        public string Description { get; set; }
        public bool IsPremium { get; set; }
    }
}
