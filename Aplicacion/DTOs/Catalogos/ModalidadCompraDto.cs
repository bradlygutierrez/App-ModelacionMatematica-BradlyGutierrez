using System.ComponentModel.DataAnnotations;

namespace Aplicacion.DTOs.Catalogos
{
    public class ModalidadCompraDto
    {
        public int CodModalidad { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(100)]
        public string NombreModalidad { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;

    }
}
