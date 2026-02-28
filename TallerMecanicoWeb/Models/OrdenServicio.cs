using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TallerMecanicoWeb.Models
{
    [Table("ordenes_servicio")]
    public class OrdenServicio
    {
        [Key]
        [Column("folio")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // 👉 SQL genera el folio automáticamente
        public int Folio { get; set; }

        [Column("numero_serie")]
        [Required]
        public string NumeroSerie { get; set; }

        [Column("fecha_ingreso")]
        public DateTime? FechaIngreso { get; set; }

        [Column("fecha_estimada")]
        public DateTime? FechaEstimada { get; set; }

        [Column("fecha_real")]
        public DateTime? FechaReal { get; set; }

        [Column("estado")]
        [StringLength(20)]
        public string Estado { get; set; }

        [Column("costo_total", TypeName = "decimal(10,2)")]
        public decimal? CostoTotal { get; set; }

        [ForeignKey("NumeroSerie")]
        public Vehiculo Vehiculo { get; set; }
    }
}
