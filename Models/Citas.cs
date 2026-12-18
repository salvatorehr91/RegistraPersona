using System.ComponentModel.DataAnnotations;

namespace RegistraPersona.Models
{
    public class Citas
    {
        [Key] public int CitaId { get; set; }
        public int PacienteId { get; set; }
        public int DentistaId { get; set; }
        public DateTime FechaHora { get; set; }
        public int DuracionMinutos { get; set; } = 30;
        [Required, MaxLength(20)] public string Estado { get; set; } = "Programada";
        [MaxLength(250)] public string? Motivo { get; set; }
        [MaxLength(500)] public string? Notas { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }


}   
