using System.ComponentModel.DataAnnotations;

namespace AlertasConvenios.Models;

public class Convenio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [Display(Name = "Nombre del convenio")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El responsable es obligatorio")]
    public string Responsable { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [Display(Name = "Correo de notificación")]
    public string CorreoNotificacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria")]
    [Display(Name = "Fecha de vencimiento")]
    [DataType(DataType.Date)]
    public DateTime FechaVencimiento { get; set; }

    [Display(Name = "¿Alerta enviada?")]
    public bool AlertaUnMesEnviada { get; set; }

    [Display(Name = "¿Alerta roja enviada?")]
    public bool AlertaVeinteDiasEnviada { get; set; }

    public EstadoSemaforo ObtenerEstado(DateTime fechaActual)
    {
        var diasRestantes = (FechaVencimiento.Date - fechaActual.Date).TotalDays;

        if (diasRestantes <= 20)
        {
            return EstadoSemaforo.Rojo;
        }

        if (diasRestantes <= 30)
        {
            return EstadoSemaforo.Naranja;
        }

        return EstadoSemaforo.Verde;
    }
}
