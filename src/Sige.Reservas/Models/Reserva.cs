namespace Sige.Reservas.Models;

public class Reserva
{
    public int Id { get; set; }
    public int EspacioComunId { get; set; }
    public int DepartamentoId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public string Estado { get; set; } = "Confirmada"; // Confirmada, Cancelada
}