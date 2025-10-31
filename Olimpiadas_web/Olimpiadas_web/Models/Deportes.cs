namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Deportes
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Deportes()
        {
            Delegados = new HashSet<Delegados>();
            Deportistas = new HashSet<Deportistas>();
            Equipos = new HashSet<Equipos>();
            Eventos_Deportivos = new HashSet<Eventos_Deportivos>();
        }

        [Key]
        public int id_deporte { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre_deporte { get; set; }

        [StringLength(20)]
        public string tipo { get; set; }

        [StringLength(10)]
        public string genero { get; set; }

        [Column(TypeName = "text")]
        public string descripcion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Delegados> Delegados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Deportistas> Deportistas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Equipos> Equipos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Eventos_Deportivos> Eventos_Deportivos { get; set; }
    }
}
