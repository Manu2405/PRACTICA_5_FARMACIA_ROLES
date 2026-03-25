using System.ComponentModel.DataAnnotations;

namespace Farmacia.Models
{
    public class Estante
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; }  // Ej: A1, B2, Refrigerados

        [Required(ErrorMessage = "La ubicación es obligatoria")]
        [StringLength(200)]
        public string Ubicacion { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        // Relación: Un estante tiene muchos medicamentos
        public ICollection<Medicamento> Medicamentos { get; set; }
    }
}