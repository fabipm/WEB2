namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Carreras
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Carreras()
        {
            Usuarios = new HashSet<Usuarios>();
        }

        [Key]
        public int id_carrera { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre_carrera { get; set; }

        [Column(TypeName = "text")]
        public string descripcion { get; set; }

        public int id_facultad { get; set; }

        public virtual Facultades Facultades { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Usuarios> Usuarios { get; set; }
    }
}
