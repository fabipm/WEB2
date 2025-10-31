namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Sanciones
    {
        [Key]
        public int id_sancion { get; set; }

        public int id_facultad { get; set; }

        public int? id_deportista { get; set; }

        [Column(TypeName = "text")]
        [Required]
        public string descripcion { get; set; }

        public int? penalizacion_puntos { get; set; }

        [Column(TypeName = "date")]
        public DateTime? fecha { get; set; }

        public virtual Deportistas Deportistas { get; set; }

        public virtual Facultades Facultades { get; set; }
    }
}
