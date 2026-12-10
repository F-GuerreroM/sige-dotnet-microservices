namespace Sige.Reservas.DTOs;

public record ReservaRequest(
    int EspacioComunId,
    int DepartamentoId,
    DateTime FechaInicio,
    DateTime FechaFin
);

public record ActualizarEstadoReservaRequest(
    string Estado
);