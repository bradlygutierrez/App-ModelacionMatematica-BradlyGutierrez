using System.ComponentModel.DataAnnotations;

namespace Aplicacion.DTOs.Catalogos
{
    public class ExpedienteDto
    {
        [Required]
        [StringLength(14)]
        public string IdExpediente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de expediente es obligatorio.")]
        [StringLength(8)]
        public string NoExpediente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de la contratación es obligatorio.")]
        [StringLength(150)]
        public string NombreContratacion { get; set; } = string.Empty;

        [Range(0, 9999999999999999.99)]
        public decimal MontoAdjudicado { get; set; }

        [Range(1, int.MaxValue)]
        public int IdModalidaProc { get; set; }

        public string? NombreModalidad { get; set; }

        [Range(1, int.MaxValue)]
        public int CodFuente { get; set; }

        public string? NombreFuente { get; set; }

        public bool Estado { get; set; } = true;
    }

}
