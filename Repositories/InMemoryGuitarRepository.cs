using System.Collections.Concurrent;
using GuitarShopApi.Models;

namespace GuitarShopApi.Repositories;

public class InMemoryGuitarRepository : IGuitarRepository
{
    private readonly ConcurrentDictionary<Guid, Guitar> _store = new();

    public InMemoryGuitarRepository()
    {
        // Seed a few records for easy testing
        Add(new Guitar { Brand = "Fender", Model = "Stratocaster", Type = "Electric", Year = 2019, Price = 1299.99m, SerialNumber = "FEN-STRAT-001" });
        Add(new Guitar { Brand = "Gibson", Model = "Les Paul Standard", Type = "Electric", Year = 2021, Price = 2799.00m, SerialNumber = "GIB-LP-123" });
        Add(new Guitar { Brand = "Martin", Model = "D-28", Type = "Acoustic", Year = 2018, Price = 3199.00m, SerialNumber = "MAR-D28-777" });
    }

    public IEnumerable<Guitar> GetAll(string? brand = null, string? type = null)
    {
        var guitars = _store.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(brand))
            guitars = guitars.Where(g => g.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(type))
            guitars = guitars.Where(g => g.Type.Equals(type, StringComparison.OrdinalIgnoreCase));

        return guitars.OrderBy(g => g.Brand).ThenBy(g => g.Model);
    }

    public Guitar? GetById(Guid id) => _store.TryGetValue(id, out var guitar) ? guitar : null;

    public Guitar Add(Guitar guitar)
    {
        _store[guitar.Id] = guitar;
        return guitar;
    }

    public bool Update(Guitar guitar)
    {
        if (!_store.ContainsKey(guitar.Id)) return false;
        _store[guitar.Id] = guitar;
        return true;
    }

    public bool Delete(Guid id) => _store.TryRemove(id, out _);
}
