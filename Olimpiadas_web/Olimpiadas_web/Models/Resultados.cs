namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Resultados
    {
        [Key]
        public int id_resultado { get; set; }

        public int id_evento { get; set; }

        public int id_facultad { get; set; }

        public int? puntaje_obtenido { get; set; }

        public int? posicion { get; set; }

        public virtual Eventos_Deportivos Eventos_Deportivos { get; set; }

        public virtual Facultades Facultades { get; set; }
    }
}
