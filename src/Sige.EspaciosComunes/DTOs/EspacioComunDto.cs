namespace Sige.EspaciosComunes.DTOs;

public record EspacioComunRequest(
    string Nombre,
    string Descripcion,
    int AforoMaximo,
    decimal CostoReserva,
    bool Activo = true
);