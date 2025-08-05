using System.ComponentModel.DataAnnotations;

namespace InvitacionBirthdayAPI.Models
{
    public class RSVPRequest
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La respuesta es requerida")]
        [RegularExpression("^(SI|NO)$", ErrorMessage = "La respuesta debe ser 'SI' o 'NO'")]
        public string Respuesta { get; set; } = string.Empty;
    }
}
