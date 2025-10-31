namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Equipo_Detalle
    {
        [Key]
        public int id_equipo_detalle { get; set; }

        public int id_equipo { get; set; }

        public int id_deportista { get; set; }

        [StringLength(50)]
        public string posicion { get; set; }

        public virtual Deportistas Deportistas { get; set; }

        public virtual Equipos Equipos { get; set; }
    }
}
