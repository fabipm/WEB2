namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Equipos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Equipos()
        {
            Equipo_Detalle = new HashSet<Equipo_Detalle>();
        }

        [Key]
        public int id_equipo { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre_equipo { get; set; }

        public int id_facultad { get; set; }

        public int id_deporte { get; set; }

        [StringLength(10)]
        public string genero { get; set; }

        public virtual Deportes Deportes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Equipo_Detalle> Equipo_Detalle { get; set; }

        public virtual Facultades Facultades { get; set; }
    }
}
