namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Deportistas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Deportistas()
        {
            Equipo_Detalle = new HashSet<Equipo_Detalle>();
            Sanciones = new HashSet<Sanciones>();
        }

        [Key]
        public int id_deportista { get; set; }

        public int id_usuario { get; set; }

        public int id_deporte { get; set; }

        [StringLength(10)]
        public string categoria { get; set; }

        [Required]
        [StringLength(20)]
        public string codigo_estudiante { get; set; }

        [StringLength(20)]
        public string seguro { get; set; }

        [StringLength(15)]
        public string estado { get; set; }

        public virtual Deportes Deportes { get; set; }

        public virtual Usuarios Usuarios { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Equipo_Detalle> Equipo_Detalle { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Sanciones> Sanciones { get; set; }
    }
}
