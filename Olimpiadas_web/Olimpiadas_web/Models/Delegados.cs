namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Delegados
    {
        [Key]
        public int id_delegado { get; set; }

        public int id_usuario { get; set; }

        public int id_facultad { get; set; }

        public int id_deporte { get; set; }

        public virtual Deportes Deportes { get; set; }

        public virtual Facultades Facultades { get; set; }

        public virtual Usuarios Usuarios { get; set; }
    }
}
