using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TallerMecanicoWeb.Models
{
    [Table("vehiculos")]
    public class Vehiculo
    {
        [Key]
        [Column("numero_serie")]
        public string NumeroSerie { get; set; }

        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("placas")]
        public string Placas { get; set; }

        [Column("marca")]
        public string Marca { get; set; }

        [Column("modelo")]
        public string Modelo { get; set; }

        [Column("anio")]
        public int Anio { get; set; }

        [Column("color")]
        public string Color { get; set; }

        [Column("kilometraje")]
        public int Kilometraje { get; set; }

        [Column("tipo")]
        public string Tipo { get; set; }
    }
}
