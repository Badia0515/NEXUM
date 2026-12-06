using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuentasPorPagar.Data.Models
{
    public class Incidencia
    {
        [Key]
        public int IncidenciaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar el usuario que reporta")]
        public int UsuarioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe asignar un empleado responsable")]
        public int EmpleadoAsignadoId { get; set; }

        public int? FacturasId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de incidencia")]
        [StringLength(60, ErrorMessage = "El tipo de incidencia no puede exceder los 60 caracteres")]
        public string TipoIncidencia { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la descripción de la incidencia")]
        [StringLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la fecha de registro")]
        public DateOnly FechaRegistro { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Required(ErrorMessage = "Debe ingresar las observaciones")]
        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder los 500 caracteres")]
        public string Observaciones { get; set; } = string.Empty;

        [StringLength(500)]
        public string? RespuestaEmpleado { get; set; }

        public DateOnly? FechaRespuesta { get; set; }

        [StringLength(30)]
        public string EstadoRevision { get; set; } = "Pendiente";

        [ForeignKey("UsuarioId")]
        public virtual Usuarios? Usuario { get; set; }

        [ForeignKey("EmpleadoAsignadoId")]
        public virtual Usuarios? EmpleadoAsignado { get; set; }

        [ForeignKey("FacturasId")]
        public virtual Facturas? Factura { get; set; }
    }
}
