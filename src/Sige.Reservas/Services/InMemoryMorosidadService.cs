namespace Sige.Reservas.Services;

public class InMemoryMorosidadService : IMorosidadService
{
    private static readonly HashSet<int> DepartamentosMorosos = new() { 102 };

    public Task<bool> EsMorosoAsync(int departamentoId) =>
        Task.FromResult(DepartamentosMorosos.Contains(departamentoId));
}