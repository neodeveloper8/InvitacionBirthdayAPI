using System.ComponentModel.DataAnnotations;

namespace InvitacionBirthdayAPI.Models
{
    public class InvitacionRSVP
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Respuesta { get; set; } = string.Empty; // "SI" o "NO"

        public DateTime FechaRespuesta { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? IP { get; set; }
    }
}

