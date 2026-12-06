using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuentasPorPagar.Data.Models
{
    public class CierrePeriodo
    {
        [Key]
        public int CierrePeriodoId { get; set; }

        [Required(ErrorMessage = "Debe ingresar el número de cierre")]
        [StringLength(30, ErrorMessage = "El número de cierre no puede exceder los 30 caracteres")]
        public string NumeroCierre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar el período (mes/año)")]
        [StringLength(20, ErrorMessage = "El período no puede exceder los 20 caracteres")]
        public string Periodo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la fecha de cierre")]
        public DateOnly FechaCierre { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un usuario responsable")]
        public int UsuarioId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad de facturas procesadas no puede ser negativa")]
        public int CantidadFacturasProcesadas { get; set; }

        [Required(ErrorMessage = "Debe ingresar las observaciones del cierre")]
        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder los 500 caracteres")]
        public string Observaciones { get; set; } = string.Empty;

        [ForeignKey("UsuarioId")]
        public virtual Usuarios? Usuario { get; set; }
    }
}
