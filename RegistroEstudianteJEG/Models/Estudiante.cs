using System.ComponentModel.DataAnnotations;

namespace RegistroEstudianteJEG.Models
{
    public class Estudiante
    {
        [Key]
        public int EstudianteId { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La edad es obligatoria")]
        public int Edad { get; set; }


    }
}
