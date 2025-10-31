namespace Olimpiadas_web.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Usuarios
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Usuarios()
        {
            Delegados = new HashSet<Delegados>();
            Deportistas = new HashSet<Deportistas>();
        }

        [Key]
        public int id_usuario { get; set; }

        [Required]
        [StringLength(20)]
        public string codigo { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre { get; set; }

        [Required]
        [StringLength(100)]
        public string apellido { get; set; }

        [Required]
        [StringLength(8)]
        public string dni { get; set; }

        [Required]
        [StringLength(120)]
        public string correo { get; set; }

        [StringLength(20)]
        public string telefono { get; set; }

        public int id_rol { get; set; }

        public int? id_facultad { get; set; }

        public bool? activo { get; set; }

        public int? id_carrera { get; set; }

        [StringLength(255)]
        public string contrasena { get; set; }

        public virtual Carreras Carreras { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Delegados> Delegados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Deportistas> Deportistas { get; set; }

        public virtual Facultades Facultades { get; set; }

        public virtual Roles Roles { get; set; }
    }
}
