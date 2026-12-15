namespace PizzeriaApi.Models.DTOs
{
    public class UpdatePizzaDto
    {
        public string Name { get; set; } = null!;
        public int Price { get; set; }
        public int SizeCm { get; set; }
        public int PrepMinutes { get; set; }
        public Guid CategoryId { get; set; }
    }
}

