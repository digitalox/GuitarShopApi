using GuitarShopApi.Models;

namespace GuitarShopApi.Repositories;

public interface IGuitarRepository
{
    IEnumerable<Guitar> GetAll(string? brand = null, string? type = null);
    Guitar? GetById(Guid id);
    Guitar Add(Guitar guitar);
    bool Update(Guitar guitar);
    bool Delete(Guid id);
}
