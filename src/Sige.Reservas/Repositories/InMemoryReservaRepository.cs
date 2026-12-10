using System.Collections.Concurrent;
using Sige.Reservas.Models;

namespace Sige.Reservas.Repositories;

public class InMemoryReservaRepository : IReservaRepository
{
    private readonly ConcurrentDictionary<int, Reserva> _store = new();
    private int _nextId = 0;

    public InMemoryReservaRepository()
    {
        // Dato semilla: Quincho (ID 1) reservado por Depto 101
        CreateAsync(new Reserva
        {
            EspacioComunId = 1,
            DepartamentoId = 101,
            FechaInicio = new DateTime(2026, 12, 18, 20, 0, 0),
            FechaFin = new DateTime(2026, 12, 18, 23, 0, 0),
            Estado = "Confirmada"
        }).Wait();
    }

    public Task<IEnumerable<Reserva>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Reserva>>(_store.Values.ToList());

    public Task<Reserva?> GetByIdAsync(int id) =>
        Task.FromResult(_store.TryGetValue(id, out var item) ? item : null);

    public Task<IEnumerable<Reserva>> GetByDepartamentoAsync(int departamentoId) =>
        Task.FromResult<IEnumerable<Reserva>>(_store.Values.Where(r => r.DepartamentoId == departamentoId).ToList());

    public Task<bool> ExisteConflictoHorarioAsync(int espacioComunId, DateTime fechaInicio, DateTime fechaFin)
    {
        var existe = _store.Values.Any(r =>
            r.EspacioComunId == espacioComunId &&
            r.Estado.Equals("Confirmada", StringComparison.OrdinalIgnoreCase) &&
            r.FechaInicio < fechaFin &&
            r.FechaFin > fechaInicio);

        return Task.FromResult(existe);
    }

    public Task<Reserva> CreateAsync(Reserva entity)
    {
        entity.Id = Interlocked.Increment(ref _nextId);
        _store[entity.Id] = entity;
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(Reserva entity)
    {
        if (!_store.ContainsKey(entity.Id)) return Task.FromResult(false);
        _store[entity.Id] = entity;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id) =>
        Task.FromResult(_store.TryRemove(id, out _));
}