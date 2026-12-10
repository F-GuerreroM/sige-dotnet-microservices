namespace Sige.EspaciosComunes.Models;

public class EspacioComun
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int AforoMaximo { get; set; }
    public decimal CostoReserva { get; set; }
    public bool Activo { get; set; } = true;
}