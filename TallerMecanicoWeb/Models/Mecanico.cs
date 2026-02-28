using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TallerMecanicoWeb.Models
{
    [Table("mecanicos")]
    public class Mecanico
    {
        [Key]
        [Column("num_empleado")]
        public int NumEmpleado { get; set; }

        [Column("rfc")]
        public string RFC { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; }

        [Column("apellido_paterno")]
        public string ApellidoPaterno { get; set; }

        [Column("apellido_materno")]
        public string ApellidoMaterno { get; set; }

        [Column("telefono")]
        public string Telefono { get; set; }

        [Column("salario")]
        public decimal Salario { get; set; }

        [Column("anios_experiencia")]
        public int AniosExperiencia { get; set; }
    }
}
