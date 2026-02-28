using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TallerMecanicoWeb.Models
{
    [Table("clientes")]
    public class Cliente
    {
        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("rfc")]
        public string RFC { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; }

        [Column("apellido_paterno")]
        public string ApellidoPaterno { get; set; }

        [Column("apellido_materno")]
        public string ApellidoMaterno { get; set; }

        [Column("calle")]
        public string Calle { get; set; }

        [Column("numero")]
        public string Numero { get; set; }

        [Column("colonia")]
        public string Colonia { get; set; }

        [Column("codigo_postal")]
        public string CodigoPostal { get; set; }

        [Column("ciudad")]
        public string Ciudad { get; set; }

        [Column("correo")]
        public string Correo { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }
    }
}
