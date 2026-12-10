using System.Collections.Concurrent;
using Sige.EspaciosComunes.Models;

namespace Sige.EspaciosComunes.Repositories;

public class InMemoryEspacioComunRepository : IEspacioComunRepository
{
    private readonly ConcurrentDictionary<int, EspacioComun> _store = new();
    private int _nextId = 0;

    public InMemoryEspacioComunRepository()
    {
        // Datos semilla para probar directo en Swagger
        CreateAsync(new EspacioComun { Nombre = "Quincho Azotea", Descripcion = "Parrilla y terraza", AforoMaximo = 20, CostoReserva = 15000 }).Wait();
        CreateAsync(new EspacioComun { Nombre = "Sala de Eventos", Descripcion = "Salón primer piso", AforoMaximo = 40, CostoReserva = 25000 }).Wait();
    }

    public Task<IEnumerable<EspacioComun>> GetAllAsync() =>
        Task.FromResult<IEnumerable<EspacioComun>>(_store.Values.ToList());

    public Task<EspacioComun?> GetByIdAsync(int id) =>
        Task.FromResult(_store.TryGetValue(id, out var item) ? item : null);

    public Task<EspacioComun> CreateAsync(EspacioComun entity)
    {
        entity.Id = Interlocked.Increment(ref _nextId);
        _store[entity.Id] = entity;
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(EspacioComun entity)
    {
        if (!_store.ContainsKey(entity.Id)) return Task.FromResult(false);
        _store[entity.Id] = entity;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id) =>
        Task.FromResult(_store.TryRemove(id, out _));
}