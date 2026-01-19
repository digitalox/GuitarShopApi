namespace GuitarShopApi.Models;

public class Guitar
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string Type { get; set; } = "";      // e.g., Electric, Acoustic
    public int Year { get; set; }
    public decimal Price { get; set; }
    public string? SerialNumber { get; set; }
}
