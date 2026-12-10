using System.Collections.Concurrent;
using Sige.GastosComunes.Models;

namespace Sige.GastosComunes.Repositories;

public class InMemoryGastoComunRepository : IGastoComunRepository
{
    private readonly ConcurrentDictionary<int, GastoComun> _store = new();
    private int _nextId = 0;

    public InMemoryGastoComunRepository()
    {
        // Datos semilla: Depto 101 al día, Depto 102 moroso
        CreateAsync(new GastoComun { DepartamentoId = 101, Periodo = "2026-11", PorcentajeProrrateo = 50m, MontoAsignado = 100000m, Estado = "Pagado", FechaVencimiento = new DateTime(2026, 11, 10) }).Wait();
        CreateAsync(new GastoComun { DepartamentoId = 102, Periodo = "2026-11", PorcentajeProrrateo = 50m, MontoAsignado = 100000m, Estado = "Moroso", FechaVencimiento = new DateTime(2026, 11, 10) }).Wait();
    }

    public Task<IEnumerable<GastoComun>> GetAllAsync() =>
        Task.FromResult<IEnumerable<GastoComun>>(_store.Values.ToList());

    public Task<GastoComun?> GetByIdAsync(int id) =>
        Task.FromResult(_store.TryGetValue(id, out var item) ? item : null);

    public Task<IEnumerable<GastoComun>> GetByDepartamentoAsync(int departamentoId) =>
        Task.FromResult<IEnumerable<GastoComun>>(_store.Values.Where(g => g.DepartamentoId == departamentoId).ToList());

    public Task<GastoComun> CreateAsync(GastoComun entity)
    {
        entity.Id = Interlocked.Increment(ref _nextId);
        _store[entity.Id] = entity;
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(GastoComun entity)
    {
        if (!_store.ContainsKey(entity.Id)) return Task.FromResult(false);
        _store[entity.Id] = entity;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id) =>
        Task.FromResult(_store.TryRemove(id, out _));
}