using System.Collections.Concurrent;
using Sige.Pagos.Models;

namespace Sige.Pagos.Repositories;

public class InMemoryPagoRepository : IPagoRepository
{
    private readonly ConcurrentDictionary<int, Pago> _store = new();
    private int _nextId = 0;

    public InMemoryPagoRepository()
    {
        // Dato semilla: pago confirmado del Depto 101
        CreateAsync(new Pago
        {
            GastoComunId = 1,
            DepartamentoId = 101,
            Monto = 100000m,
            MetodoPago = "Transferencia",
            NumeroComprobante = "TRF-202611-101",
            FechaPago = new DateTime(2026, 11, 5),
            Estado = "Confirmado"
        }).Wait();
    }

    public Task<IEnumerable<Pago>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Pago>>(_store.Values.ToList());

    public Task<Pago?> GetByIdAsync(int id) =>
        Task.FromResult(_store.TryGetValue(id, out var item) ? item : null);

    public Task<IEnumerable<Pago>> GetByDepartamentoAsync(int departamentoId) =>
        Task.FromResult<IEnumerable<Pago>>(_store.Values.Where(p => p.DepartamentoId == departamentoId).ToList());

    public Task<Pago?> GetByComprobanteAsync(string numeroComprobante) =>
        Task.FromResult(_store.Values.FirstOrDefault(p =>
            p.NumeroComprobante.Equals(numeroComprobante, StringComparison.OrdinalIgnoreCase)));

    public Task<bool> ExistePagoConfirmadoPorGastoAsync(int gastoComunId) =>
        Task.FromResult(_store.Values.Any(p =>
            p.GastoComunId == gastoComunId &&
            p.Estado.Equals("Confirmado", StringComparison.OrdinalIgnoreCase)));

    public Task<Pago> CreateAsync(Pago entity)
    {
        entity.Id = Interlocked.Increment(ref _nextId);
        _store[entity.Id] = entity;
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(Pago entity)
    {
        if (!_store.ContainsKey(entity.Id)) return Task.FromResult(false);
        _store[entity.Id] = entity;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id) =>
        Task.FromResult(_store.TryRemove(id, out _));
}